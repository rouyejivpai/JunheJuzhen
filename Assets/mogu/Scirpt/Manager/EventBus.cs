using System;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Time;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Manager
{
    public class EventBus:MonoBehaviour
    {
        public Action<UnitController> OnUnitSpawn;// 角色生成事件,初始回调为调试方法
        public Action<SkillContext> OnSkillUsed;
        public Action<UnitStats> OnUnitDied;
        public Action<UnitStats> OnUnitDamaged;
        public Action<UnitStats> OnUnitHealed;
        public Action<UnitStats> OnUnitSpawned; 
        //教学任务所需事件
        //使用铲子
        public Action<UnitController> OnDelete;
        //种植蘑菇
        public Action<UnitController> OnPlant;
        //地块显示
        public Action OnTileShow;
        //单位信息显示
        public Action OnUnitShow;
        /// <summary>
        /// 光环更新事件：用于驱动所有光环类技能刷新目标/施加移除。
        /// </summary>
        public Action OnAuraTick= delegate { };

        // 光环全局刷新间隔（秒）。0.02s = 50 次/秒。
        [SerializeField] private float auraTickIntervalSeconds = 0.02f;
        private float _auraAcc;
        private bool _hookedToTime;

        private void Awake()
        {
            Services.Register(this);
        }

        private void OnEnable()
        {
            TryHookTimeManager();
        }

        private void Start()
        {
            // 防止 TimeManager 比 EventBus 晚注册
            TryHookTimeManager();
        }

        private void OnDisable()
        {
            UnhookTimeManager();
        }

        private void TryHookTimeManager()
        {
            if (_hookedToTime) return;
            if (!Services.IsRegistered<TimeManager>()) return;

            Services.Get<TimeManager>().OnTick += OnTimeTick;
            _hookedToTime = true;
        }

        private void UnhookTimeManager()
        {
            if (!_hookedToTime) return;
            if (Services.IsRegistered<TimeManager>())
                Services.Get<TimeManager>().OnTick -= OnTimeTick;
            _hookedToTime = false;
            _auraAcc = 0f;
        }

        private void OnTimeTick(float dt)
        {
            var interval = auraTickIntervalSeconds <= 0f ? 0.02f : auraTickIntervalSeconds;
            _auraAcc += dt;

            // 追帧：如果某帧 dt 很大，保证不会少 tick（同时设置上限避免极端卡顿时 while 转太久）
            int safety = 0;
            while (_auraAcc >= interval && safety++ < 5)
            {
                OnAuraTick?.Invoke();
                _auraAcc -= interval;
            }
        }
    }
}