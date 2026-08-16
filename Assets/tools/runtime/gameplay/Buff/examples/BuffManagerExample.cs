using UnityEngine;

namespace tools.runtime.gameplay.Buff.Examples
{
    // 简单示例：把 BuffManager 挂到同一个 GameObject 上
    // 你可以把这个脚本删掉，它只是用于演示/自测。
    public sealed class BuffManagerExample : MonoBehaviour
    {
        public Buff.BuffManager Manager;

        // 例如某个单位的属性
        public Buff.Buffable<int> Attack = new(10);

        private void Awake()
        {
            if (Manager == null)
                Manager = GetComponent<Buff.BuffManager>();

            if (Manager == null)
                Manager = gameObject.AddComponent<Buff.BuffManager>();

            Attack.BuffChanged += v => Debug.Log($"Attack changed => {v}");

            // 添加一个 +5 的 Buff
            Manager.Add(Attack, new AddIntBuff("atk+5", 5), sourceOverride: this);

            // 示例：按来源移除
            // Manager.RemoveBySource(this);
        }

        private sealed class AddIntBuff : Buff.Buff<int>
        {
            private readonly int _delta;
            public AddIntBuff(string id, int delta) : base(id) => _delta = delta;
            public override int Modify(int value) => value + _delta;
        }
    }
}

