
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
namespace Tools.Runtime.Gameplay
{
    //召唤意图
    [CreateAssetMenu(fileName = "Summon", menuName = "Behaviors/Summon")]
    public class SummonSO : BehaviorSO
    {
        public GameObject prefab; //召唤物预制体
        public float targetTime = 4;
        public override BehaviorBase createBehavior()
        {
            return new Summon(prefab, targetTime);
        }
    }

    public class Summon : BehaviorBase
    {
        private GameObject prefab;
       
        public Summon(GameObject prefab, float targetTime = 4) 
        {
            this.prefab = prefab;
            this.targetTime = targetTime;
        }

        public override bool check(UnitController unit)
        {
            //检查是否有空格子
            var neighbors = unit.CurrentGrid.Neighbors;
            foreach (var neighbor in neighbors)
            {
                if (neighbor.Entities.Count == 0)
                {
                    return true;
                }
            }

            return false;
        }

        public override void execute(UnitController unit)
        {
            //执行召唤
            var neighbors = unit.CurrentGrid.Neighbors;
            foreach (var neighbor in neighbors)
            {
                if (neighbor.Entities.Count == 0)
                {
                    //在第一个空格子召唤
                    unit.combat.Summon(prefab, neighbor);
                    break;
                }
            }
        }
    }
}