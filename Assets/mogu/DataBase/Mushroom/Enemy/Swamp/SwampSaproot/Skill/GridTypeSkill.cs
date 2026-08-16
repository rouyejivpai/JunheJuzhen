using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "GridTypeSkill", menuName = "/GridTypeSkill")]
    public sealed class GridTypeSkillSO : SkillSO
    {
        GridTypeSkillSO()
        {
            Id = "GridType";
            Name = "改造地形";
            cost = 0;

        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new GridType(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class GridType : SkillBase
        {


            public GridType(SkillSO so) : base(so)
            {
                
            }

            public override void Execute(SkillContext ctx)
            {
               
                var grid =  ctx.Owner.Controller.CurrentGrid as GridCell;
                
                grid.type = TypeEnum.swamp;
                
                ctx.Owner.Controller.stats.TakeDamage(new Demage(999));
            }

        }
    }
}