using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "CounterSkill", menuName = "Skills/CounterSkill")]
    public sealed class CounterSkillSO : AttackSkillSO
    {
        CounterSkillSO()
        {
            Id = "counter";
            Name = "反击";
            cost = 50;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new CounterSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class CounterSkill : AttackSkillSO.AttackSkill
        {


            public CounterSkill(SkillSO so) : base(so)
            {

            }

            public override void Init(UnitCombat combat)
            {
                base.Init(combat);
                //监听受伤事件尝试调用自身
                void TryTriggerOnDamage(Demage demage)
                {
                    var ctx = new SkillContext(combat);
                    ctx.TargetUnit = demage.source;
                    combat.TryCastSkill(this, ctx);
                }
            
                combat.Stats.onDamaged.BaseValue += TryTriggerOnDamage;
            }

            public override void Execute(SkillContext ctx)
            {
                base.Execute(ctx);
            }

        }
    }
}

