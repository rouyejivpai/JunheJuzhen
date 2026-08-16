using Tools.Runtime.Gameplay.Tilemap;
using BehaviorBase = Tools.Runtime.Gameplay.Tilemap.BehaviorBase;
using BehaviorSO = Tools.Runtime.Gameplay.Tilemap.BehaviorSO;


using System.Collections.Generic;
using System.Linq;
using Tools.Core;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

namespace Tools.Runtime.Gameplay
{
    //召唤意图
    [CreateAssetMenu(fileName = "FlowerAttackBehavior", menuName = "Behaviors/FlowerAttackBehavior")]
    public class FlowerAttackBehaviorSO : BehaviorSO
    {
        
        public override BehaviorBase createBehavior()
        {
            return new FlowerAttackBehavior(this);
        }
    }

    public class FlowerAttackBehavior : BehaviorBase
    {
        // Snapshot context for the current cast to avoid sharing mutable behavior context across async callbacks.
        private SkillContext pendingContext;
        
        public FlowerAttackBehavior(BehaviorSO So) : base(So)
        {
            
            this.targetTime = targetTime;
        }

        public override bool check(UnitController unit)
        {
            var context = new SkillContext(unit.combat);
            context.Owner = unit.combat;
            //获取对应技能
            var skill = unit.combat.GetSkill("flower_attack") as FlowerAttackSkillSO.FlowerAttackSkill;
            //获取攻击范围内的格子
            var tw = Services.Get<TilemapWorld>();
            //根据当前所在格子和技能范围获取格子列表
            var grid = tw.GetGridsInRange(unit.CurrentGrid, skill.AttackRange,1);
            //获取所有不含友军的格子
            var validGrids = new List<Grid>();
            foreach (var g in grid)
            {
                if (g.Entities.Count>0)
                {
                    //如果格子上有单位，判断是否为敌军
                    if (g.Entities[0] is UnitController uc)
                    {
                        //如果是友军，跳过
                        if (uc.stats.Camp==unit.stats.Camp)
                        {
                            continue;
                        }
                    }
                    
                }
                validGrids.Add(g);
            }
            
            //如果没有有效格子，返回false
            if (validGrids.Count == 0)
            {
               //// Debug.Log("没有目标格");
                return false;
                
            }
            //如果有，随机选择一个格子作为目标
            var targetGrid = validGrids[Random.Range(0, validGrids.Count)];
            //将目标格子存储在上下文中，供执行时使用
            context.TargetGrid = targetGrid;
            context.TargetUnit = targetGrid.Entities.Count > 0 ? targetGrid.Entities[0] as UnitController : null;
            pendingContext = context;
            return true;
        }

        public override void execute(UnitController unit)
        {
            var context = pendingContext ?? new SkillContext(unit.combat) { Owner = unit.combat };
            unit.combat.TryCastSkill("flower_attack", context);
            pendingContext = null;
        }
    }
}