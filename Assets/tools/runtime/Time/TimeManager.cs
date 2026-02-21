using UnityEngine;
using System;
using Tools.Core;


namespace Tools.Runtime.Time
{
    public class TimeManager : MonoBehaviour
    {
        public float GameTime { get; private set; } = 0f;
        public float TimeScale { get; set; } = 1f;
        public float FixedTimeStep { get; set; } = 0.02f; // Default fixed time step (50 updates per second)

        public event Action<float> OnTick;

        private float _accumulator = 0f;

        private void Update()
        {
            if (TimeScale > 0)
            {
                _accumulator += UnityEngine.Time.deltaTime * TimeScale;

                while (_accumulator >= FixedTimeStep)
                {
                    GameTime += FixedTimeStep;
                    OnTick?.Invoke(FixedTimeStep);
                    _accumulator -= FixedTimeStep;
                }
            }
        }

        private void OnEnable()
        {
            Services.Register(this);
        }

        private void OnDisable()
        {
           // Services.ResetForTestsOnly(); // Unregister all services for cleanup
        }
    }
}
