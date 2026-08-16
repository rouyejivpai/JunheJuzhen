using Tools.Runtime.Gameplay;
using tools.runtime.gameplay.Buff;
using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
     [CreateAssetMenu(fileName = "DamageReduceBuff", menuName = "Gameplay/Buff/DamageReduce")]
        public sealed class DamageReduceBuffSO : BuffSO
        {
            [Header("Reduce Damage")]
            [Range(0f, 1f)]
            public float ratio = 0.2f;
    
            [Min(0)]
            public int flat = 0;
    
            public override object CreateRuntime(object source = null)
            {
                var stats = RequireSource<UnitStats>(source);
    
                var buff = new DamageReduceBuff(
                    id: GetRuntimeId(),
                    ratio: ratio,
                    flat: flat,
                    order: Order);
    
                return BuildRuntime(buff, stats);
            }
        }
    /// <summary>
    /// 减伤 Buff：对“受到伤害事件（UnitStats.onDamaged）”做修饰。
    /// 
    /// 使用方式：
    /// - 目标：UnitStats.onDamaged（Buffable&lt;Action&lt;Demage&gt;&gt;）
    /// - 效果：在真正扣血前，把伤害 amount 按比例/固定值降低，然后再调用原来的 onDamaged 链。
    /// 
    /// 说明：
    /// - 通过包装 Action&lt;Demage&gt; 来实现，不需要改 UnitStats.TakeDamage。
    /// - 这是一个纯运行时 Buff 类；如果你需要可配置版本，再做一个 DamageReduceBuffSO。
    /// </summary>
    public sealed class DamageReduceBuff : Buff<System.Action<Demage>>
    {
        private readonly float _ratio;
        private readonly int _flat;

        /// <param name="id">运行时唯一 id</param>
        /// <param name="ratio">按比例减伤：0.2 = 减少 20%（最终伤害 = amount * (1-ratio)）</param>
        /// <param name="flat">固定减伤：最终伤害 = 最终伤害 - flat</param>
        /// <param name="order">Buff 结算顺序（越小越先执行）</param>
        public DamageReduceBuff(string id, float ratio = 0f, int flat = 0, int order = 0) : base(id)
        {
            _ratio = Mathf.Clamp01(ratio);
            _flat = Mathf.Max(0, flat);
            Order = order;
        }

        public override System.Action<Demage> Modify(System.Action<Demage> onDamaged)
        {
            return dmg =>
            {
                if (dmg == null)
                {
                    onDamaged?.Invoke(null);
                    return;
                }

                var amount = dmg.amount;

                // 先按比例减伤
                if (_ratio > 0f)
                    amount = Mathf.CeilToInt(amount * (1f - _ratio));

                // 再固定减伤
                if (_flat > 0)
                    amount -= _flat;

                // 最终伤害下限为 0
                if (amount < 0) amount = 0;

                dmg.amount = amount;
                onDamaged?.Invoke(dmg);
            };
        }
    }

   
}
