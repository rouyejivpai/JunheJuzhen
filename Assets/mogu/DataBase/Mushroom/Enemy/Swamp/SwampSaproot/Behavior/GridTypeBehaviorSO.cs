using System.Collections.Generic;
using Tools.Core;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

namespace Tools.Runtime.Gameplay
{
    //召唤意图
    [CreateAssetMenu(fileName = "GridTypeBehavior", menuName = "Behaviors/GridTypeBehavior")]
    public class GridTypeBehaviorSO : BehaviorSO
    {

        public override BehaviorBase createBehavior()
        {
            return new GridTypeBehavior(this);
        }
    }

    public class GridTypeBehavior : BehaviorBase
    {
        private GameObject prefab;

        public GridTypeBehavior(BehaviorSO So) : base(So)
        {
          
        }

        public override bool check(UnitController unit)
        {
            base.check(unit);
            return true;
        }

        public override void execute(UnitController unit)
        {
                unit.combat.TryCastSkill("GridType", skillContext);
        }
    }
}