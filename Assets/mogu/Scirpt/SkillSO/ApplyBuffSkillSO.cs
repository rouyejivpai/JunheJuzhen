using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Buff;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "ApplyBuffSkill", menuName = "Skills/ApplyBuffSkill")]
    public sealed class ApplyBuffSkillSO : SkillSO
    {
        public BuffId buffId;
        ApplyBuffSkillSO()
        {
            Id = "attack";
            Name = "攻击";
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new ApplyBuffSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class ApplyBuffSkill : SkillBase
        {
            public BuffId buffId;

            public ApplyBuffSkill(SkillSO so) : base(so)
            {
                var applyBuffSkillSO = so as ApplyBuffSkillSO;
                buffId = applyBuffSkillSO.buffId;
            }

            public override void Execute(SkillContext ctx)
            {
                switch (this.buffId)
                {
                    case BuffId.Spread:
                    {
                        var buff = (SpreadBuff) Services.Get<BuffService>().CreateRuntime(BuffId.Spread,ctx.Caster.stats);
                        ctx.TargetUnit.BuffManager.Add(buff,ctx.Caster);
                        break;
                    }
                    case BuffId.Cry:
                    {
                        var buff = (CrystallizationBuff) Services.Get<BuffService>().CreateRuntime(BuffId.Cry,ctx.Caster.stats);
                        ctx.TargetUnit.BuffManager.Add(buff,ctx.Caster);
                        break;
                    }
                        
                }
                
            }

        }
    }
}

