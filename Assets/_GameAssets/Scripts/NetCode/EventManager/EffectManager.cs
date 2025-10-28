using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace _GameAssets.Scripts.NetCode.EventManager
{
    public interface IChaosEffect
    {
        string Id { get; }
        float Duration { get; } // 0 if instant
        UnityEvent EffectEvent { get; set; }
        bool IsRunning { get; }
        void Apply();
        void Revert();
    }

    public interface ITickable
    {
        void Tick(float dt);
    }

    public interface IExpirable
    {
        bool Expired { get; }
    }


    public class EffectManager : MonoBehaviour
    {
        [Header("Control")] public int maxSimultaneous = 4;

        public StringUnityEventDictionary gameEvents;

        private readonly Queue<IChaosEffect> _pending = new();
        private readonly List<IChaosEffect> _running = new();

        public void Enqueue(IChaosEffect effect, string type)
        {
            Debug.Log("MESSAGE RECEIVED: " + type);
            List<string> availableInteractions = new List<string>() { "gift", "interact" };
            if (availableInteractions.Contains(type))
            {
                var keyList = new List<string>(gameEvents.Keys);
                type = keyList[Random.Range(0, keyList.Count)];
            }
            else if (!gameEvents.ContainsKey(type))
            {
                Debug.Log($"[LiveEventAdapter] efecto desconocido: {type}");
                return;
            }

            effect.EffectEvent = gameEvents[type].myEvent;
            _pending.Enqueue(effect);
        }

        private void Start()
        {
            string keyslist = "";
            foreach (var keys in gameEvents)
            {
                keyslist += "," + keys.Key;
            }

            Debug.Log("KEYS: " + keyslist);
        }

        private void Update()
        {
            // advance active effects
            for (int i = _running.Count - 1; i >= 0; i--)
            {
                var e = _running[i];
                if (e is ITickable t) t.Tick(Time.deltaTime);

                if (e is IExpirable ex && ex.Expired)
                {
                    e.Revert();
                    _running.RemoveAt(i);
                }
            }

            // consume queue element if possible
            while (_pending.Count > 0 && _running.Count < maxSimultaneous)
            {
                var e = _pending.Dequeue();
                e.Apply();
                _running.Add(e);

                // // if instantaneous (Duration=0 and doesn't implement IExpirable)
                // if (e.Duration <= 0f && e is not IExpirable)
                // {
                //     e.Revert(Context);
                //     _running.Remove(e);
                // }
            }
        }

        [ContextMenu("Clear All Effects")]
        public void ClearAll()
        {
            foreach (var e in _running) e.Revert();
            _running.Clear();
            _pending.Clear();
        }
    }
}