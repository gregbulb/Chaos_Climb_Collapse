using UnityEngine;
using UnityEngine.Events;

namespace _GameAssets.Scripts.NetCode.EventManager.RemoteEffects
{
    public class RemoteEventController : IChaosEffect, ITickable, IExpirable
    {
        private float _t = 0f;
        public string Id { get; }
        public float Duration { get; }
        public bool IsRunning { get; }
        public UnityEvent EffectEvent { get; set; }

        public RemoteEventController(float durationSec = 10f)
        {
            Duration = Mathf.Max(0f, durationSec);
        }

        public void Apply()
        {
            EffectEvent.Invoke();
        }

        public void Revert()
        {
            Expired = true;
        }

        public void Tick(float dt)
        {
            _t += dt;
            if (_t > Duration)
            {
                Expired = true;
            }
        }

        public bool Expired { get; private set; }
    }
}