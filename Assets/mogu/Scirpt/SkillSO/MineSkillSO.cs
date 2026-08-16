using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "MineSkill", menuName = "Skills/MineSkill")]
    public sealed class MineSkillSO : SkillSO
    {
        public int output;
        MineSkillSO()
        {
            
            
            Id = "mine";
            Name = "开采";
            cost = 1;
            Type = SkillType.Mine;
            auto = true;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new MineSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class MineSkill : SkillBase
        {
            public int output;

            public MineSkill(SkillSO so) : base(so)
            {
                    var mineSo = (MineSkillSO)so;
                output=mineSo.output;
            }

            public override void Execute(SkillContext ctx)
            {
                
                Services.Get<RuntimeData>().AddStore(output,ctx.Caster.transform);
            }

        }
    }
}

