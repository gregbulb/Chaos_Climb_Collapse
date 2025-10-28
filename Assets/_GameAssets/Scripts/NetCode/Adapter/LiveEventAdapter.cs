using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using _GameAssets.Scripts.NetCode.EventManager;
using _GameAssets.Scripts.NetCode.EventManager.RemoteEffects;
using NativeWebSocket;
using UnityEngine;

// Package: https://github.com/endel/NativeWebSocket

namespace _GameAssets.Scripts.NetCode.Adapter
{
    [Serializable]
    public class UserDTO
    {
        public string id;
        public string name;
    }

    [Serializable]
    public class PaymentDTO
    {
        public string type;
        public float amount;
        public string currency;
    }

    [Serializable]
    public class EffectDTO
    {
        public string type;
        public EffectParamsDTO @params;
    }

    [Serializable]
    public class EffectParamsDTO
    {
        public float duration;
        public int count;
        public float strength;
    }

    [Serializable]
    public class IncomingEvent
    {
        public string type; // "like" | "gift" | "interact" | (null for legacy)
        public string streamId; // e.g., "chaos-001"
        public string viewerId; // uuid from the website
        public string source; // "web" | "twitch" | ...

        public WebPayloadDTO payload; // { amount?: int, variant?: string }

        public string idempotencyKey;

        public string ts;

        // --- LEGACY (Twitch compatibility) ---
        public int v;
        public string id;
        public string platform;
        public UserDTO user;
        public PaymentDTO payment;
        public EffectDTO effect;
        public string sig;
    }

    [Serializable]
    public class WebPayloadDTO
    {
        // like/gift use amount; interact can use variant "A"/"B"/...
        public int amount; // 0 if not sent
        public string variant; // null/empty if not sent
    }

    public static class IncomingEventExtensions
    {
        public static bool IsLike(this IncomingEvent e) =>
            string.Equals(e?.type, "like", StringComparison.OrdinalIgnoreCase);

        public static bool IsGift(this IncomingEvent e) =>
            string.Equals(e?.type, "gift", StringComparison.OrdinalIgnoreCase);

        public static bool IsInteract(this IncomingEvent e) =>
            string.Equals(e?.type, "interact", StringComparison.OrdinalIgnoreCase);

        public static int Amount(this IncomingEvent e) => e?.payload != null ? e.payload.amount : 0;
        public static string Variant(this IncomingEvent e) => e?.payload != null ? e.payload.variant : null;
    }

    public class LiveEventAdapter : MonoBehaviour
    {
        [Header("Server")] [Tooltip("Ej: ws://127.0.0.1:8080/ws/events o wss://tu-dominio/ws/events")]
        public string serverUrl = "ws://127.0.0.1:8080/ws/events";

        [Header("Behavior")] public bool autoConnectOnStart = false;
        public bool autoReconnect = true;
        public float reconnectDelaySeconds = 2.0f;
        public float pingIntervalSeconds = 25f;

        [Header("Game")] public EffectManager effectManager;

        private WebSocket _ws;
        private float _lastPing;
        private readonly HashSet<string> _seenIdempotency = new();

        private readonly Queue<Action> _mainThreadQueue = new();

        private void Awake()
        {
            Application.runInBackground = true;
        }

        private async void Start()
        {
            if (autoConnectOnStart)
            {
                await Connect();
            }
        }

        private void Update()
        {
            // NativeWebSocket requires to call a DispatchMessageQueue in no-WebGL platforms
#if !UNITY_WEBGL || UNITY_EDITOR
            _ws?.DispatchMessageQueue();
#endif
            // Ping (keeps connection alive)
            if (_ws != null && _ws.State == WebSocketState.Open)
            {
                _lastPing += Time.deltaTime;
                if (_lastPing >= pingIntervalSeconds)
                {
                    _lastPing = 0f;
                    _ = SafeSendPing();
                }
            }

            lock (_mainThreadQueue)
            {
                while (_mainThreadQueue.Count > 0)
                    _mainThreadQueue.Dequeue()?.Invoke();
            }
        }

        private void OnApplicationQuit()
        {
            _ = Close();
        }

        [ContextMenu("Connect")]
        public async Task Connect()
        {
            await Close();

            _ws = new WebSocket(serverUrl);

            _ws.OnOpen += () =>
            {
                Debug.Log("[LiveEventAdapter] WS connected");
                _lastPing = 0f;
            };

            _ws.OnError += (e) => { Debug.LogWarning($"[LiveEventAdapter] WS error: {e}"); };

            _ws.OnClose += (code) =>
            {
                Debug.LogWarning($"[LiveEventAdapter] WS closed: {code}");
                if (autoReconnect && isActiveAndEnabled)
                {
                    _ = Reconnect();
                }
            };

            _ws.OnMessage += (bytes) =>
            {
                var json = Encoding.UTF8.GetString(bytes);
                Debug.Log($"[LiveEventAdapter] RX: {json}");
                try
                {
                    var e = JsonUtility.FromJson<IncomingEvent>(json);
                    if (e == null || e.effect == null) return;

                    // this might be disabled as the server is handling it
                    if (!string.IsNullOrEmpty(e.idempotencyKey))
                    {
                        lock (_seenIdempotency)
                        {
                            if (_seenIdempotency.Contains(e.idempotencyKey))
                                return;
                            _seenIdempotency.Add(e.idempotencyKey);
                        }
                    }

                    EnqueueOnMainThread(() => ApplyEffect(e));
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[LiveEventAdapter] Parse error: {ex.Message}");
                }
            };

            try
            {
                await _ws.Connect();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[LiveEventAdapter] Connect failed: {ex.Message}");
                if (autoReconnect)
                    _ = Reconnect();
            }
        }

        private async Task Reconnect()
        {
            await Task.Delay(TimeSpan.FromSeconds(reconnectDelaySeconds));
            if (this != null && isActiveAndEnabled)
                await Connect();
        }

        private async Task SafeSendPing()
        {
            try
            {
                if (_ws != null && _ws.State == WebSocketState.Open)
                    await _ws.SendText("{\"type\":\"ping\"}");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[LiveEventAdapter] Ping failed: {ex.Message}");
            }
        }

        [ContextMenu("Close")]
        public async Task Close()
        {
            if (_ws != null)
            {
                try
                {
                    if (_ws.State == WebSocketState.Open)
                        await _ws.Close();
                }
                catch
                {
                    /* ignore */
                }

                _ws = null;
            }
        }

        private void EnqueueOnMainThread(Action a)
        {
            lock (_mainThreadQueue) _mainThreadQueue.Enqueue(a);
        }

        private void ApplyEffect(IncomingEvent e)
        {
            if (effectManager == null)
            {
                Debug.LogWarning("[LiveEventAdapter] EffectManager not assigned");
                return;
            }

            var t = e.effect.type ?? e.type;
            Debug.Log("[LiveEventAdapter] MESSAGE RECEIVED!" + t);

            var dur = e.effect.@params != null ? e.effect.@params.duration : 10f;
            effectManager.Enqueue(new RemoteEventController(dur), t);
        }
    }
}