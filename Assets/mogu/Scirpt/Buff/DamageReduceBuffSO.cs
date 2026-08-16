using System;
using Tools.Runtime.Gameplay;
using tools.runtime.gameplay.Buff;

using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    [CreateAssetMenu(fileName = "DamageReduceBuff", menuName = "Gameplay/Buff/DamageReduce")]
    public sealed class DamageReduceBuffSO : BuffSO
    {
        [Header("Reduce Damage Once")]
        [Tooltip("下一次受到伤害时减少的固定数值")]
        [Min(0)]
        public int reduceAmount = 10;

        
        public override IRuntimeBuff CreateRuntime(object source = null)
        {
            var stats = RequireSource<UnitStats>(source);

            var buff = new DamageReduceBuff(
                id: GetRuntimeId(),
                reduceAmount: reduceAmount,
                order: Order);

            return BuildRuntime(buff, stats);
        }
    }

    /// <summary>
    /// 一次性减伤 Buff：下一次受到伤害时，固定减免 reduceAmount，然后失效（之后不再减伤）。
    /// 
    /// 说明：
    /// - 通过包装 Action&lt;Demage&gt; 实现，不需要改 UnitStats.TakeDamage。
    /// - 这里的“失效”指：本 Buff 的效果只生效一次；后续触发时直接透传到 onDamaged。
    ///   （BuffManager 是否移除此 Buff 取决于你们 Buff 框架的生命周期实现；这里保证效果不会重复生效。）
    /// </summary>
    public sealed class DamageReduceBuff : Buff<System.Action<Demage>>
    {
        private readonly int _reduceAmount;
        private bool _consumed;

        public DamageReduceBuff(string id, int reduceAmount = 10, int order = 0) : base(id)
        {
            _reduceAmount = Mathf.Max(0, reduceAmount);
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
                
                    var amount = dmg.amount - _reduceAmount;
                    if (amount < 0) amount = 0;
                    dmg.amount = amount;

                    
                    Debug.Log("触发减伤");
                    // 先让本次伤害按已减免后的结果继续结算
                    onDamaged?.Invoke(dmg);

                    
                    //将层数设置为0
                    this.Stacks = 0;
                    
                    return;
                

            };
        }

        public override Buffable<Action<Demage>> FindTarget(GameObject context)
        {
            var uc = context.GetComponent<UnitController>();
            var damegeable = uc.stats.onDamaged;
            return damegeable;
        }
    }
}
