
using System.Collections.Generic;
using Tools.Core;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    //攻击意图
    [CreateAssetMenu(fileName = "Attack", menuName = "Behaviors/Attack")]
    public class AttackSO : BehaviorSO
    {
        public SparseGridIntMapRef Map;
        public int targetCount = 1; //攻击目标数量
        public bool checkcamp = true; //是否检查阵营 (false不分敌我
        public bool focusTarget = true; //是否专注目标
        public override BehaviorBase createBehavior()
        {
            return new Attack(this);
        }
    }

    public class Attack : BehaviorBase
    {
        public UnitController targetUnit; //攻击目标
        public Attack(BehaviorSO So):base(So)
        {
            targetUnit = null;
            
        }

        public override bool check(UnitController unit)
        {
            var So = (AttackSO)so;
            
            //判断当前目标是否存在且合法
            if (So.focusTarget&&targetUnit != null && targetUnit.stats.Camp != unit.stats.Camp)
            {
                return true;
            }
            
            //获取map
            var map = ((AttackSO)so).Map;
            //通过map获取攻击范围
             var attackRange = Services.Get<TilemapWorld>().GetGridsInMap(unit.CurrentGrid, map);
             //如果攻击范围内没有敌人，返回false
            
            //获取邻居格子
            var neighbors = unit.CurrentGrid.Neighbors;
            //可选的目标列表
            var targetlist = new List<UnitController>();
            //遍历邻居格子
            foreach (var neighbor in attackRange)
            {
                foreach (var neighborEntity in neighbor.Entities)
                {
                    //检查邻居格子的实体是否是敌人
                    if (neighborEntity is UnitController)
                    {
                        UnitController neighborUnit = (UnitController)neighborEntity;
                        if (!So.checkcamp||neighborUnit.stats.Camp != unit.stats.Camp)
                        {
                            targetlist.Add(neighborUnit);
                        }

                    }
                }
            }

            if (targetlist.Count > 0)
            {
                if (So.targetCount ==1)
                {
                    //随机选取一个
                                    var c = targetlist[Random.Range(0, targetlist.Count)];
                                    //找到敌人，设置攻击目标
                                    targetUnit = c;
                                    skillContext = new SkillContext(unit.combat);
                                    skillContext.TargetUnit = c;
                                    return true;
                }
                else
                {
                    //如果有多个目标，随机选取指定数量的目标
                    var selectedTargets = new List<UnitController>();
                    for (int i = 0; i < So.targetCount && targetlist.Count > 0; i++)
                    {
                        int index = Random.Range(0, targetlist.Count);
                        selectedTargets.Add(targetlist[index]);
                        targetlist.RemoveAt(index); //移除已选取的目标，避免重复选择
                    }
                    //设置攻击目标列表
                    //这里暂时只处理一个目标，如果需要处理多个目标，可以在SkillContext中添加一个List<UnitController>来存储多个目标
                    
                    skillContext = new SkillContext(unit.combat);
                    skillContext.TargetUnits = selectedTargets;
                    return true;
                }
                
            }
            else
            {
                targetUnit = null;
                return false;
            }
            return false;
        }

        public override void execute(UnitController unit)
        {
            //执行攻击
            
            unit.combat.Attack.CurrentValue?.Invoke(skillContext);
            //unit.combat.TryCastSkill()
        }
    }

}