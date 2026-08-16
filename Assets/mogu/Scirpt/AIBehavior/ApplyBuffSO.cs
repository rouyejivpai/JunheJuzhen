using System.Collections.Generic;
using Tools.Core;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

namespace Tools.Runtime.Gameplay
{
    //召唤意图
    [CreateAssetMenu(fileName = "ApplyBuff", menuName = "Behaviors/ApplyBuff")]
    public class ApplyBuffSO : BehaviorSO
    {

        public override BehaviorBase createBehavior()
        {
            return new ApplyBuff(this);
        }
    }

    public class ApplyBuff : BehaviorBase
    {
        private GameObject prefab;

        public ApplyBuff(BehaviorSO So) : base(So)
        {
            this.prefab = prefab;
            this.targetTime = targetTime;
        }

        public override bool check(UnitController unit)
        {

        }

        public override void execute(UnitController unit)
        {

        }
    }
}