
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    //攻击意图
    [CreateAssetMenu(fileName = "Attack", menuName = "Behaviors/Attack")]
    public class AttackSO : BehaviorSO
    {
        public override BehaviorBase createBehavior()
        {
            return new Attack();
        }
    }

    public class Attack : BehaviorBase
    {
        public UnitController targetUnit; //攻击目标

        public override bool check(UnitController unit)
        {
            //检查是否有敌人
            //获取邻居格子
            var neighbors = unit.CurrentGrid.Neighbors;
            //遍历邻居格子
            foreach (var neighbor in neighbors)
            {
                foreach (var neighborEntity in neighbor.Entities)
                {
                    //检查邻居格子的实体是否是敌人
                    if (neighborEntity is UnitController)
                    {
                        UnitController neighborUnit = (UnitController)neighborEntity;
                        if (neighborUnit.stats.Camp != unit.stats.Camp)
                        {
                            //找到敌人，设置攻击目标
                            targetUnit = neighborUnit;
                            return true;
                        }

                    }
                }
            }

            return false;
        }

        public override void execute(UnitController unit)
        {
            //执行攻击
            unit.combat.Attack(targetUnit);
        }
    }

}