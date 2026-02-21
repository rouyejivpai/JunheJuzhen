using System;
using Tools.Core;
using Tools.Runtime.UI;
using Tools.Runtime.UI.ReactUI;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
namespace Tools.Runtime.Gameplay
{
    public enum camp
    {
        player,
        enemy
    }
    public class UnitStats : MonoBehaviour
    {
        private UnitController controller; 
        private MushroomSO data;
        public int currentHealth;//当前生命值
        public camp Camp = camp.player;
        
        [Header("UI绑定")]
        public HealthSlider healthSlider;
        [BindUI("Health")]
        public float healthui
        {
            get
            {
                if (data == null) return 0f;
                return (float)currentHealth / data.maxHealth;
            }
        }
        private void Awake()
        {
            controller = GetComponent<UnitController>();
            //UI绑定
            if (healthSlider == null)
            {
                healthSlider = Services.Get<UIManager>().CreateUI<HealthSlider>("HealthSlider");
                healthSlider.unitStats = this; //赋值数据源
                healthSlider.follow = this.gameObject; //赋值跟随对象
            }
        }

        public void Initialize(MushroomSO unitData)
        {
            data = unitData;
            currentHealth = data.maxHealth;
        }

        //受伤
        public void TakeDamage(int amount)
        {
            currentHealth -= amount;
            if (currentHealth <= 0)
            {
                Die();
            }
        }

        //死亡
        private void Die()
        {
            controller.OnDeath?.Invoke(); // 通知监听者
            controller.animator.SetTrigger("die");
            
        }
        //死亡调用外部
        public void Death()
        {
            Services.Get<TilemapWorld>().Despawn(controller);
        }
    }

}