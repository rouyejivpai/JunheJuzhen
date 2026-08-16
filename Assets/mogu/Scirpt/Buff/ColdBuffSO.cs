using System;
using Tools.Runtime.Gameplay;
using tools.runtime.gameplay.Buff;

using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    [CreateAssetMenu(fileName = "ColdBuff", menuName = "Gameplay/Buff/ColdBuff")]
    public sealed class ColdBuffSO : BuffSO
    {
        public float Probability = 0.5f; // 触发冰冻效果的概率

        public override IRuntimeBuff CreateRuntime(object source = null)
        {
            var stats = RequireSource<UnitStats>(source);

            var buff = new ColdBuff(
                id: GetRuntimeId(),
                    probability: Probability,
                order: Order);

            return BuildRuntime(buff, stats);
        }
    }



    public sealed class ColdBuff : Buff<Action<SkillContext>>
    {
        private float Probability ; // 触发冰冻效果的概率

        public ColdBuff(string id, float probability , int order = 0) : base(id)
        {
            Probability = probability;
            Order = order;
        }

        public override Action<SkillContext> Modify(Action<SkillContext> onAttack)
        {
            return ctx =>
            {
                this.Stacks -= 1;
                    return;
                
                onAttack?.Invoke(ctx);
            };
        }

        public override Buffable<Action<SkillContext>> FindTarget(GameObject context)
        {
            var uc = context.GetComponent<UnitController>();
            var damegeable = uc.combat.Attack;
            return damegeable;
        }
    }
}