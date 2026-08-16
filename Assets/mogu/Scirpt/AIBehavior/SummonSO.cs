
using System.Collections.Generic;
using Tools.Core;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

namespace Tools.Runtime.Gameplay
{
    //召唤意图
    [CreateAssetMenu(fileName = "Summon", menuName = "Behaviors/Summon")]
    public class SummonSO : BehaviorSO
    {
        public SparseGridIntMapRef map;
        public GameObject prefab; //召唤物预制体
       
        [Header("是否控制召唤数量")]
        public bool SummonControl; 
        public int MaxSummonCount; //最大召唤数量
        public override BehaviorBase createBehavior()
        {
            return new Summon(this,prefab, targetTime);
        }
    }

    public class Summon : BehaviorBase
    {
        private GameObject prefab;
       
        public Summon(BehaviorSO So,GameObject prefab, float targetTime = 4) : base(So)
        {
            this.prefab = prefab;
            this.targetTime = targetTime;
        }

        public override bool check(UnitController unit)
        {
            var SummonSkill =(SummonSkillSO.SummonSkill) unit.combat.GetSkill("summon");
           var dis =  SummonSkill.distance;
          // Debug.Log(dis);
            var So = so as SummonSO;
            var map=  Services.Get<TilemapWorld>().GetGridsInRange(unit.CurrentGrid, dis);
            
            //检查是否有空格子

            var summonCount = 0; //当前召唤物数量
            var emptyGrids = new List<Grid>();
            foreach (var neighbor in map)
            {
                if (neighbor.Entities.Count == 0)
                {
                    //找到一个空格子，设置为目标格子
                    emptyGrids.Add(neighbor);
                }
                else
                {
                    summonCount+=1;
                }
            }

            if (So.SummonControl&&summonCount>So.MaxSummonCount)
            {
                return false;
            }

            if (emptyGrids.Count==0)
            {
                return false;
            }
            skillContext.TargetGrid= emptyGrids[Random.Range(0, emptyGrids.Count)]; //随机选择一个空格子作为目标格子
            return true;
        }

        public override void execute(UnitController unit)
        {
            //尝试执行技能
            unit.combat.TryCastSkill("summon", skillContext);
        }
    }
}