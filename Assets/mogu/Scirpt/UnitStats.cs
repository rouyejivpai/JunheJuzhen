using System;
using DG.Tweening;
using Tools.Core;
using Tools.Runtime.UI;
using Tools.Runtime.UI.ReactUI;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using tools.runtime.gameplay.Buff;
using UniRx;
using Unity.VisualScripting;
using EventBus = Tools.Runtime.Gameplay.Manager.EventBus;

namespace Tools.Runtime.Gameplay
{
    public class Demage
    {
        public int amount;
        public UnitController source;

        public Demage(int amout,UnitController source=null)
        {
            this.amount = amout;
            this.source = source;
        }

    }
    public enum camp
    {
        player,
        enemy,
        neutral
    }
    public class UnitStats : MonoBehaviour
    {
        public UnitController controller;
        private MushroomSO data;
        public ReactiveProperty<int> maxHealth;//最大生命值
        public ReactiveProperty<int> currentHealth;//当前生命值
       public ReactiveProperty<float> maxStore;//最大储存量
        public ReactiveProperty<float> currentStore;//当前储存量
        private bool isdie;
        
        public Buffable<Action<Demage>> onDamaged = new Buffable<Action<Demage>>(null); // 受伤事件，允许外部添加Buff修改
        
        public camp Camp = camp.player;

        public UnitController killer;
        //public Buffable<Action> onDeath = new Buffable<Action>(null); // 死亡事件，允许外部添加Buff修改


        [Header("UI绑定")]
        public HealthSlider healthSlider;
        public StoreSlider storeSlider;
        
        private void Awake()
        {
            controller = GetComponent<UnitController>();
            onDamaged.SetBaseValue(TakeDamage);
        }

        public void Initialize(MushroomSO unitData)
        {
            data = unitData;
            currentHealth = new ReactiveProperty<int>(data.maxHealth);
            maxHealth = new ReactiveProperty<int>(data.maxHealth);
            maxStore = new ReactiveProperty<float>(data.maxStore);
            currentStore = new ReactiveProperty<float>(0);
            Camp = data.camp;
        }

        //受伤
        public void TakeDamage(Demage demage)
        {
            
            if (isdie)return;
            currentHealth.Value -=demage.amount;
            if(controller.animator.runtimeAnimatorController!=null)
            {
                controller.animator.Play("Behit");
            }
            
            killer = demage.source;
            if (currentHealth.Value <= 0)
            {
                Debug.Log("执行死亡");
                Die();
            }
        }

        //增加资源
        public void AddStore(float amount)
        {
            currentStore.Value += amount;
            if (currentStore.Value > maxStore.Value)
            {
                currentStore.Value = maxStore.Value;
            }
        }
        //死亡
        public void Die()
        {
            isdie = true;
            //逻辑离场
            Services.Get<TilemapWorld>().Despawn(controller);
            Services.Get<EventBus>().OnUnitDied?.Invoke(this);
            controller.OnDeath?.Invoke(this); // 通知监听者
            controller.OnDeathWord.CurrentValue.Invoke(this);
            
            //在此处清理单位的AI,Combat
                controller.ai.enabled = false;
                controller.combat.enabled = false;
               
            //有动画则播动画
            controller.animator.Play("die");

            //如果没有动画直接销毁
            if (controller.animator.enabled==false||controller.animator.runtimeAnimatorController==null)
            {
                transform.DOKill();
                Destroy(gameObject);
            }
            //Destroy(gameObject);
        }
        //死亡调用外部
        public void Death()
        {
            Services.Get<TilemapWorld>().Despawn(controller);
        }
    }

}