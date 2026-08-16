using System.Collections.Generic;
using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using Tools.Runtime.Gameplay.Manager;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.Gameplay.Tilemap;
using Grid = UnityEngine.Grid;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "BadflowerSommonSkill", menuName = "Skills/BadflowerSommonSkill")]
    public sealed class BadflowerSommonSkillSO : SkillSO
    {
        public SparseGridIntMapRef map;

        BadflowerSommonSkillSO()
        {
            Id = "BadflowerSommon";
            Name = "特殊召唤";
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new BadflowerSommonSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class BadflowerSommonSkill : SkillBase
        {
            public SparseGridIntMapRef map;

            public BadflowerSommonSkill(SkillSO so) : base(so)
            {
                var so1 = so as BadflowerSommonSkillSO;
                this.map = so1.map;
            }

            public override void Execute(SkillContext ctx)
            {
                var g = ctx.TargetGrid;
                var tw = Services.Get<TilemapWorld>();
                var list = tw.GetGridsInMap(g, map);
                var unitService = Services.Get<UnitService>();
                var c = 2;
                foreach (var grid in list)
                {
                    if (g.Entities.Count > 0)
                    {
                        continue;
                    }

                    var unit = unitService.CreateUnit("E006", grid.Pos);
                    c -= 1;
                    if (c == 0)
                    {
                        break;
                    }
                }

            }
        }
    }

}