using UnityEngine;

namespace tools.runtime.gameplay.Buff.Examples
{
    /// <summary>
    /// 演示：
    /// 1) 持续时间 Buff 自动到期移除
    /// 2) 叠层 Buff（同 StackKey）重复施加会叠层并重算
    /// </summary>
    public sealed class TimedAndStackBuffExample : MonoBehaviour
    {
        public Buff.BuffManager Manager;

        public Buff.Buffable<int> Attack = new(10);

        private void Awake()
        {
            if (Manager == null)
                Manager = gameObject.GetComponent<Buff.BuffManager>();
            if (Manager == null)
                Manager = gameObject.AddComponent<Buff.BuffManager>();

            Attack.BuffChanged += v => Debug.Log($"[Example] Attack => {v}");

            // 1) 一个 2 秒的 +5（到期自动移除）
            var timed = new AddIntBuff("atk.timed+5", 5)
            {
                DurationSeconds = 2f,
                StackMode = Buff.BuffStackMode.NoStack
            };
            Manager.Add(Attack, timed, sourceOverride: this);

            // 2) 一个可叠层的 +2，最多 3 层，同类用同 StackKey
            var stack1 = new AddIntBuff("atk.stack+2#1", 2)
            {
                StackMode = Buff.BuffStackMode.Stack,
                MaxStacks = 3,
                DurationSeconds = 5f
            };

            var stack2 = new AddIntBuff("atk.stack+2#2", 2)
            {
                StackMode = Buff.BuffStackMode.Stack,
                MaxStacks = 3,
                DurationSeconds = 5f
            };

            // 关键：让它们叠到同一组（否则 id 不同不会命中同组）
            stack1.StackKeyOverride = "atk.stack+2";
            stack2.StackKeyOverride = "atk.stack+2";

            Manager.Add(Attack, stack1, sourceOverride: this);
            Manager.Add(Attack, stack2, sourceOverride: this); // 叠到 2 层
        }

        private sealed class AddIntBuff : Buff.Buff<int>
        {
            private readonly int _delta;
            public string StackKeyOverride;

            public AddIntBuff(string id, int delta) : base(id) => _delta = delta;

            public override string StackKey => string.IsNullOrEmpty(StackKeyOverride) ? base.StackKey : StackKeyOverride;

            public override int Modify(int value)
            {
                // 用 Stacks 体现叠层效果
                return value + _delta * Stacks;
            }
        }
    }
}

