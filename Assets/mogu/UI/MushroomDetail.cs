using System.Collections;
using System.Collections.Generic;
using TMPro;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using Tools.Runtime.UI.ReactUI;
using Tools.tools.Runtime.Input;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Tools.Runtime.Gameplay
{
    
    //蘑菇详情界面
    public class MushroomDetail : BindableUIController
    {
        public MushroomSO so;
        [Source]public UnitController controller;
        [Source]public UnitStats unitStats;
        //UI绑定
        [Header("UI绑定")] public GameObject SkillRoot;
        public GameObject BuffRoot;
        public GameObject SkillPrefab;
        public GameObject BuffIconPrefab;
        [UIBind("Name")]public TextMeshProUGUI NameText;
        public TextMeshProUGUI AkaText;
        [UIBind("Type")]public TextMeshProUGUI TypeText;
        public TextMeshProUGUI IdText;
        public Image Icon;
        // public TextMeshProUGUI DesText;
        public TextMeshProUGUI healthText;
        public TextMeshProUGUI storeText;
        [UIBind("Health")]public Slider HealthsSlider;
        [UIBind("Store")] public Slider StoreSlider;
        public TextMeshProUGUI costText;
        public TextMeshProUGUI desText;
        //数据源获取


        // 统一管理所有订阅：切换目标/隐藏界面时 Clear，销毁时 Dispose
        private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

        protected override void Awake()
        {
           // DontDestroyOnLoad(gameObject.transform.root.gameObject);
        }

        //静态数据显示
        public void SetSO(MushroomSO mushroomSO)
        {
            // 切换目标前先清理旧订阅，防止重复回调/泄漏
            _subscriptions.Clear();
            so = mushroomSO;
            
            IdText.text = so.id;
            
            Icon.sprite = so.Sprite;
           
            desText.text = so.description;

            NameText.text = so.unitName;
                        
            AkaText.text = so.Aka;
            healthText.text =so.maxHealth+"/"+so.maxHealth;
            
            storeText.text = so.maxStore+"/"+so.maxStore;

            HealthsSlider.value = 1;
            StoreSlider.value = 1;
            TypeText.text =UnitTypeService.UnitType2String(so.type) ;
            LoadSkillsSO();
        }
        public void SetController(UnitController newController)
        {
            // 切换目标前先清理旧订阅，防止重复回调/泄漏
            _subscriptions.Clear();

            controller = newController;
            unitStats = controller != null ? controller.stats : null;
            
            var data = controller.data;
            
            IdText.text = data.id;
            
            Icon.sprite = data.Sprite;
           
            desText.text = data.description;

            NameText.text = data.unitName;
                        
            AkaText.text = data.Aka;
            
           
            
            TypeText.text =UnitTypeService.UnitType2String(data.type) ;

            if (unitStats != null)
            {
                
                
                // 血量：监听 currentHealth + maxHealth，任意变化都刷新
                if (unitStats.currentHealth != null && unitStats.maxHealth != null)
                {
                    unitStats.currentHealth
                        .CombineLatest(unitStats.maxHealth, (hp, maxHp) => new { hp, maxHp })
                        // 订阅后先推一次当前值，保证 UI 立即刷新
                        .StartWith(new { hp = unitStats.currentHealth.Value, maxHp = unitStats.maxHealth.Value })
                        .Subscribe(x => UpdateHealthUI(x.hp, x.maxHp))
                        .AddTo(_subscriptions);
                }
                else if (unitStats.currentHealth != null)
                {
                    // 兜底：只有 currentHealth 时
                    unitStats.currentHealth
                        .StartWith(unitStats.currentHealth.Value)
                        .Subscribe(hp => UpdateHealthUI(hp, unitStats.maxHealth != null ? unitStats.maxHealth.Value : 0))
                        .AddTo(_subscriptions);
                }

                // 存储：监听 currentStore + maxStore，任意变化都刷新
                if (unitStats.currentStore != null && unitStats.maxStore != null)
                {
                    unitStats.currentStore
                        .CombineLatest(unitStats.maxStore, (store, maxStore) => new { store, maxStore })
                        .StartWith(new { store = unitStats.currentStore.Value, maxStore = unitStats.maxStore.Value })
                        .Subscribe(x => UpdateStoreUI(x.store, x.maxStore))
                        .AddTo(_subscriptions);
                }
                else if (unitStats.currentStore != null)
                {
                    unitStats.currentStore
                        .StartWith(unitStats.currentStore.Value)
                        .Subscribe(store => UpdateStoreUI(store, unitStats.maxStore != null ? unitStats.maxStore.Value : 0f))
                        .AddTo(_subscriptions);
                }
            }
            else
            {
                // 没有数据源时，清空显示
                UpdateHealthUI(0, 0);
                UpdateStoreUI(0f, 0f);
            }

            LoadSkills();
           LoadBuffs();
        }
        //加载buff栏
        public void LoadBuffs()
        {
            // 清理原有buff图标
            foreach (Transform child in BuffRoot.transform)
            {
                Destroy(child.gameObject);
            }

            if (controller != null && controller.BuffManager != null && BuffIconPrefab != null)
            {
                foreach (var rb in controller.BuffManager.GetRuntimeBuffs())
                {
                    if (rb == null) continue;
                    // 如果可见性为false则不显示
                    if (!rb.IsVisible) continue;
                    
                    var go = Instantiate(BuffIconPrefab, BuffRoot.transform);

                    // 优先用 BuffIcon 组件渲染
                    var buffIcon = go.GetComponent<BuffIcon>();
                    if (buffIcon != null)
                    {
                        buffIcon.Bind(rb);
                    }
                }
            }
        }
        //加载技能栏
        public void LoadSkills()
        {
            // 先清空原有技能显示
            foreach (Transform child in SkillRoot.transform)
            {
                Destroy(child.gameObject);
            }

            // 根据 controller 的技能列表创建新的技能显示
            if (controller != null && controller.combat.skills != null)
            {
                foreach (var skill in controller.combat.skills)
                {
                    var skillOb=Instantiate(SkillPrefab, SkillRoot.transform);
                    skillOb.GetComponent<SkillUI>().setdata(skill);
                }
            }
        }
        //加载技能栏(静态
        public void LoadSkillsSO()
        {
            // 先清空原有技能显示
            foreach (Transform child in SkillRoot.transform)
            {
                Destroy(child.gameObject);
            }

            
                foreach (var skill in so.Skills)
                {
                   var skillSo =skill as SkillSO;
                    var skillOb=Instantiate(SkillPrefab, SkillRoot.transform);
                    skillOb.GetComponent<SkillUI>().setdata(skillSo);
                }
        }
        private void UpdateHealthUI(int hp, int maxHp)
        {
            if (hp<0)
            {
                hp = 0;
            }
            if (healthText != null)
                healthText.text = hp + "/" + maxHp;

            if (HealthsSlider != null)
                HealthsSlider.value = maxHp > 0 ? (float)hp / maxHp : 0f;
        }

        private void UpdateStoreUI(float store, float maxStore)
        {
            if (storeText != null)
                storeText.text = (int)store + "/" + maxStore;

            if (StoreSlider != null)
                StoreSlider.value = maxStore > 0f ? store / maxStore : 0f;
        }

        private void OnDisable()
        {
            // 界面隐藏后不应继续接收回调
            _subscriptions.Clear();
        }

        private void OnDestroy()
        {
            // 彻底释放托管对象
            _subscriptions.Dispose();
        }
    }
}