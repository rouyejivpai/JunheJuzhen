using Tools.Runtime.Gameplay.Tilemap;
using BehaviorBase = Tools.Runtime.Gameplay.Tilemap.BehaviorBase;
using BehaviorSO = Tools.Runtime.Gameplay.Tilemap.BehaviorSO;


using System.Collections.Generic;
using Tools.Core;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;


namespace Tools.Runtime.Gameplay
{
    //召唤意图
    [CreateAssetMenu(fileName = "BadflowerSommon", menuName = "Behaviors/BadflowerSommon")]
    public class BadflowerSommonSO : BehaviorSO
    {

        public override BehaviorBase createBehavior()
        {
            return new BadflowerSommon(this);
        }
    }

    public class BadflowerSommon : BehaviorBase
    {
        private GameObject prefab;

        public BadflowerSommon(BehaviorSO So) : base(So)
        {
            this.prefab = prefab;
            this.targetTime = targetTime;
        }

        public override bool check(UnitController unit)
        {
            base.check(unit);
            bool find(Grid g)
            {
                if (g.Entities.Count<=0)
                {
                    return false;
                }
                var u = (UnitController)g.Entities[0];
                if (u.data.id == "E007")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            var list= Services.Get<TilemapWorld>().GetGridBy(find);
            //如果list不为空则抽取一个
            if (list.Count > 0)
            {
                var grid = list[Random.Range(0, list.Count)];
                skillContext.TargetGrid = grid;
                return true;
            }
            else
            {
                return false;
            }
        }

        public override void execute(UnitController unit)
        {
            unit.combat.TryCastSkill("BadflowerSommon",skillContext);
        }
    }
}