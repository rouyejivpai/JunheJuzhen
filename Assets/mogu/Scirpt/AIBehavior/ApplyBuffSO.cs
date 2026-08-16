using System.Collections.Generic;
using System.Linq;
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
        public int range = 3;

        public override BehaviorBase createBehavior()
        {
            return new ApplyBuff(this);
        }
    }

    public class ApplyBuff : BehaviorBase
    {
        private GameObject prefab;
        public int range = 3;
        public ApplyBuff(BehaviorSO So) : base(So)
        {
            this.prefab = prefab;
            this.targetTime = targetTime;
            this.range = ((ApplyBuffSO)So).range;
        }

        public override bool check(UnitController unit)
        {
            base.check(unit);
            //获取当前所在格子
            var gird = unit.CurrentGrid;
            //获取实体列表
            var tw = Services.Get<TilemapWorld>();
            var entitys = tw.GetEntitiesInRange(gird, range);
            //筛选所有不含友军的单位
            var validUnits = new List<UnitController>();
            foreach (var e in entitys)
            {
                if (e is UnitController uc)
                {
                    //如果是友军，跳过
                    if (uc.stats.Camp == unit.stats.Camp)
                    {
                        continue;
                    }

                    validUnits.Add(uc);
                }
            }

            if (validUnits.Count>0)
            {
                //设置技能上下文
                //随机选取一个目标
                var target = validUnits[Random.Range(0, validUnits.Count)];
                skillContext.TargetUnit = target;
                //如果有目标，返回true
                return true;
            }
            else
            {
                //如果没有目标，返回false
                return false;
            }
        }

        public override void execute(UnitController unit)
        {
            unit.combat.TryCastSkill("applybuff", skillContext);
        }
    }
}