using System;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.Time;
using Tools.Runtime.UI;
using Tools.Runtime.UI.ReactUI;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Tools.Runtime.UI;
namespace Tools.Runtime.Gameplay
{
    public class UnitAI : MonoBehaviour
    {
       

        private UnitCombat combat;
        private UnitStats stats;
        private MushroomSO data;
        private UnitController controller;

        [Header("意图")]
        public float accruetime;//意图积攒时间

        [BindUI("Behavior")]
        public float accruetimeui
        {
            get
            {
                if (CurrentBehaviorBase == null) return 0f;
                if (Mathf.Approximately(CurrentBehaviorBase.targetTime, 0f)) return 0f;
                return accruetime / CurrentBehaviorBase.targetTime;
            }
        }

        public BehaviorBase CurrentBehaviorBase;//当前意图
        private List<BehaviorBase> behaviors = new List<BehaviorBase>();//意图列表

        [FormerlySerializedAs("behaviorSlider")] [Header("UI")]
        public BehaviorSlider behaviorBehaviorSlider=null;

        void Awake()
        {
            //获取引用
            combat = GetComponent<UnitCombat>();
            stats = GetComponent<UnitStats>();
            data = GetComponent<UnitController>().data;
            controller = GetComponent<UnitController>();
            //根据数据添加行为
            foreach (BehaviorSO behavior in data.behaviors)
            {
                behaviors.Add(behavior.createBehavior());
            }
            //UI绑定
            if (behaviorBehaviorSlider == null)
            {
                behaviorBehaviorSlider = Services.Get<UIManager>().CreateUI<BehaviorSlider>("BehaviorSlider");
                behaviorBehaviorSlider.unitAI = this;//赋值数据源
                behaviorBehaviorSlider.follow = this.gameObject;//赋值跟随对象
            }
            //监听时间
            Services.Get<TimeManager>().OnTick += Ontick;
        }

        void Ontick(float deltaTime )
        {
            foreach (var behavior in behaviors)
            {
                //判断是否需要结束
                if (behavior.Execute(controller, deltaTime))
                {
                    break;
                }
            }
            //根据意图时间是否为0决定进度条UI是否显示
            
        }

        private void OnDestroy()
        {
            Services.Get<TimeManager>().OnTick -= Ontick;
        }
    }

}