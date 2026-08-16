using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Buff.swamp;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "ReverseSkill", menuName = "Skills/ReverseSkill")]
    public sealed class ReverseSkillSO : SkillSO
    {
        ReverseSkillSO()
        {
            Id = "Reverse";
            Name = "反转采集";
            cost = 0;
            Type = SkillType.Area;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new ReverseSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class ReverseSkill : SkillBase
        {


            public ReverseSkill(SkillSO so) : base(so)
            {
                Type = SkillType.Area;
            }

            public override void Execute(SkillContext ctx)
            {
                var mine = ctx.Caster.combat.Mine;
                //对自身施加反转buff
                ctx.Caster.BuffManager.Add(mine,new ReverseBuff("reversebuff"+ctx.Caster.UnitId,ctx.Caster.combat),ctx.Caster);
                Debug.Log("已经施加了反转buff");
            }

        }
    }
}

