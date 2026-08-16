using UnityEngine;
using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using tools.runtime.gameplay.mogu.Scirpt.Buff;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "TransSkill", menuName = "Skills/TransSkill")]
    public sealed class TransSkillSO : SkillSO
    {

        public float time;
        public string targetID;
        TransSkillSO()
        {
            Id = "trans";
            Name = "变形";
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new TransSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class TransSkill : SkillBase
        {
            public float time;
            public string targetID;
            public TransSkill(SkillSO so) : base(so)
            {
                var transSkill = so as TransSkillSO;
                this.time = transSkill.time;
                this.targetID = transSkill.targetID;
            }

            public override void Execute(SkillContext ctx)
            {
                if (this.time < this.durationSeconds)
                {
                    //获取变形目标SO
                    var targetSO = Services.Get<UnitService>().GetMushroom(targetID);
                    //执行变形
                    ctx.Caster.Init(targetSO);
                    
                }
            }

        }
    }
}

