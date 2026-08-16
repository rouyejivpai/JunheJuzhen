using System;
using System.Collections.Generic;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.Time;
using Tools.Runtime.UI;
using Tools.Runtime.UI.ReactUI;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Tools.Runtime.UI;
using UniRx;

namespace Tools.Runtime.Gameplay
{
    public class UnitAI : MonoBehaviour
    {
       

        private UnitCombat combat;
        private UnitStats stats;
        private MushroomSO data;
        private UnitController controller;
        public bool mode2;
        [Header("意图")]
        public ReactiveProperty<float> accruetime = new ReactiveProperty<float>(0f);//意图积攒时间
        
        public Buffable<bool> canAction=new Buffable<bool>(true);//是否可以行动
        [BindUI("Behavior")]
        public float accruetimeui
        {
            get
            {
                if (CurrentBehaviorBase == null) return 0f;
                if (Mathf.Approximately(CurrentBehaviorBase.targetTime, 0f)) return 0f;
                return accruetime.Value / CurrentBehaviorBase.targetTime;
            }
        }

        public ReactiveProperty<float> targetTime = new ReactiveProperty<float>(1f);//意图目标时间
        public BehaviorBase CurrentBehaviorBase;//当前意图
        private List<BehaviorBase> behaviors = new List<BehaviorBase>();//意图列表

        private void Start()
        {
            //监听时间
            Services.Get<TimeManager>().OnTick += Ontick;
        }

        public void Init()
        {
            //获取引用
            combat = GetComponent<UnitCombat>();
            stats = GetComponent<UnitStats>();
            data = GetComponent<UnitController>().data;
            controller = GetComponent<UnitController>();
            behaviors.Clear();
            //根据数据添加行为
            foreach (BehaviorSO behavior in data.behaviors)
            {
                behaviors.Add(behavior.createBehavior());
            }

           
        }

        

        void Ontick(float deltaTime)
        {
            //是否可以行动
            if (!canAction)
            {
                //Debug.Log("无法行动");
                return;
            }
           // Debug.Log("执行行动");
            //执行采集
          
            combat.Mine.CurrentValue?.Invoke(deltaTime);
            combat.UseSecondarySkills(deltaTime);
            if (mode2)
            {
                //如果没有意图就跳过
                if (behaviors.Count ==0)
                {
                    return;
                }
                
                if (CurrentBehaviorBase == null)
                {
                    //如果当前意图为空随机抽取一个意图进行初始化
                    var randomBehavior = behaviors[UnityEngine.Random.Range(0, behaviors.Count)];
                    CurrentBehaviorBase = randomBehavior;
                    targetTime.Value = CurrentBehaviorBase.targetTime;
                }
                else
                {
                    //如果当前意图不为空，积攒时间并尝试释放
                    accruetime.Value += deltaTime;
                    if (accruetime.Value >= CurrentBehaviorBase.targetTime)
                    {
                        //合法性检查
                        if (CurrentBehaviorBase.check(controller))
                        {
                             //执行意图并重置当前意图和积攒时间
                             CurrentBehaviorBase.execute(controller);
                        }
                       
                        CurrentBehaviorBase = null;
                        accruetime.Value = 0f;
                    }
                    
                }
                return;
            }
            //执行自动技能
          
            //遍历每个意图
            foreach (var behavior in behaviors)
            {
                //判断意图是否应该进入准备
                if (behavior.check(controller))
                {
                    //如果当前意图是这个意图，继续积攒时间
                    if (CurrentBehaviorBase == behavior)
                    {
                        accruetime.Value += deltaTime;
                    }
                    else
                    {
                        //如果当前意图不是这个意图，切换到这个意图并重置积攒时间
                        CurrentBehaviorBase = behavior;
                        accruetime.Value = 0f;
                    }
                }
                
                
            }
            //尝试释放当前意图
            //如果 当前意图不为空 且 积攒时间达到目标时间
                if (CurrentBehaviorBase != null && accruetime.Value >= CurrentBehaviorBase.targetTime)
                {
                    //执行意图并重置当前意图和积攒时间
                    CurrentBehaviorBase.execute(controller);
                    CurrentBehaviorBase = null;
                    accruetime.Value = 0f;
                }
        }

        private void OnDestroy()
        {
            Services.Get<TimeManager>().OnTick -= Ontick;
        }
    }

}