using System;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
namespace Tools.Runtime.Gameplay
{


    public class UnitController : GridEntity
    {
        [Header("引用和数据")]
        public MushroomSO data; // 引用静态模板 SO
        public UnitStats stats;
        public UnitCombat combat;
        public UnitAI ai;
        //public GridEntity entity;
        public Animator animator;
        /// 事件
        public Action OnDeath; // 事件通知死亡
        
        void Awake()
        {
            // 获取组件
            stats = GetComponent<UnitStats>();
            combat = GetComponent<UnitCombat>();
            ai = GetComponent<UnitAI>();
            //entity = GetComponent<GridEntity>();
            animator = GetComponent<Animator>();
            // 用 SO 初始化运行时数据
            stats.Initialize(data);
            
        }
    }

}