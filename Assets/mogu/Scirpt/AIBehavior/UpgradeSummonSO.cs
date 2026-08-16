using System.Collections.Generic;
using Tools.Core;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

namespace Tools.Runtime.Gameplay
{
    //召唤意图
    [CreateAssetMenu(fileName = "UpgradeSummon", menuName = "Behaviors/UpgradeSummon")]
    public class UpgradeSummonSO : BehaviorSO
    {

        public override BehaviorBase createBehavior()
        {
            return new UpgradeSummon(this);
        }
    }

    public class UpgradeSummon : BehaviorBase
    {
        private GameObject prefab;

        public UpgradeSummon(BehaviorSO So) : base(So)
        {
            this.prefab = prefab;
            this.targetTime = targetTime;
        }

        public override bool check(UnitController unit)
        {
            base.check(unit);
            return true;
        }

        public override void execute(UnitController unit)
        {
            unit.combat.TryCastSkill("UpgradeSummon",skillContext);
        }
    }
}