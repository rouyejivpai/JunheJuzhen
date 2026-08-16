using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "AreaListenSkill", menuName = "Skills/AreaListenSkill")]
    public sealed class AreaListenSkillSO : SkillSO
    {
        AreaListenSkillSO()
        {
            Id = "attack";
            Name = "攻击";
            cost = 0;
            Type = SkillType.Area;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new AreaListenSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class AreaListenSkill : SkillBase
        {


            public AreaListenSkill(SkillSO so) : base(so)
            {
                Type = SkillType.Area;
            }

            public override void Execute(SkillContext ctx)
            {

            }

        }
    }
}

