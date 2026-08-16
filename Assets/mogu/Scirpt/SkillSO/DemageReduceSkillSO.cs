using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Buff;


namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "DemageReduceSkill", menuName = "Skills/DemageReduceSkill")]
    public sealed class DemageReduceSkillSO : SkillSO
    {
        DemageReduceSkillSO()
        {
            Id = "attack";
            Name = "攻击";
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new DemageReduceSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class DemageReduceSkill : SkillBase
        {


            public DemageReduceSkill(SkillSO so) : base(so)
            {

            }

            public override void Execute(SkillContext ctx)
            {
                var buff = Services.Get<BuffService>().CreateRuntime(BuffId.DamageReduce, ctx.Caster.stats)as DamageReduceBuff;
                ctx.Caster.BuffManager.Add(ctx.Caster.stats.onDamaged, buff, this);
                Debug.Log("已施加厚重");
                Debug.Log(buff.SO.Icon);
            }

        }
    }
}

