using Tools.Runtime.Gameplay;
using tools.runtime.gameplay.Buff;
using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    [CreateAssetMenu(fileName = "SleepBuff", menuName = "Gameplay/Buff/Sleep")]
    public sealed class SleepBuffSO : BuffSO
    {
        [Header("Sleep Buff")]
        [Tooltip("Sleep state applied to action flag; false means cannot act")]
        public bool sleepValue = false;

        [Tooltip("Duration in seconds")]
        [Min(0f)]
        public float durationSeconds = 15f;

        public override IRuntimeBuff CreateRuntime(object source = null)
        {
            var buff = new SleepBuff(
                id: GetRuntimeId(),
                sleepValue: sleepValue,
                order: Order,
                durationSeconds: durationSeconds);
            buff = (SleepBuff)BuildRuntime(buff, source);
            return buff;
        }
    }

    public sealed class SleepBuff : Buff<bool>
    {
        private readonly bool _sleepValue;

        public SleepBuff(string id, bool sleepValue = false, int order = 0, float durationSeconds = 15f) : base(id)
        {
            _sleepValue = sleepValue;
            Order = order;
            DurationSeconds = durationSeconds;
        }

        public override bool Modify(bool value)
        {
            return false;
        }
    }
}