using System;
using System.Collections.Generic;
using TMPro;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using Tools.Runtime.Gameplay.Common;
using Tools.Runtime.Gameplay.Manager;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.UI.ReactUI;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
//using Unity.VisualScripting;
using  Tools.Runtime.Gameplay.Manager;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

namespace Tools.Runtime.Gameplay
{
    public class GridCell : Tilemap.Grid, IBuffTarget
    {
        static List<GridTipUI> gridTips = new List<GridTipUI>();
        [Header("标识")]

        [SerializeField] private string id;

        
        /// <summary>
        /// 带前缀的唯一字符串 id（自动赋值），例如：Unit_1。
        /// </summary>
        public string Id => id;

        public BuffManager BuffManager { get; private set; }

        [Header("地块产出")]
        public Buffable<float> output = new Buffable<float>(0); // 基础输出为0

        public float preOffset = 0;
        public float OutputUI => output.CurrentValue+preOffset;
        [Header("实际可积累产出")]//也就是光环消耗后的产出
        
        public Buffable<float> Output = new Buffable<float>(0);
        
         [Header("地块类型")] public GridTypeSO gridType;

        //地块类型枚举
        [SerializeField]  private TypeEnum _type;
        [SerializeField] public TypeEnum type
        {
            set
            {
                var newType = Services.Get<GridManager>().GetGridTypeSO(value);
                if (newType != null)
                {                    
                    SetGridType(newType);
                }   
                _type = value;
            }
            get
            {
                return _type;
            }
        }

        //本地单位事件订阅
        public Action<UnitStats> LocalUnitDamaged;
        public Action<UnitStats> LocalUnitDead = stats =>
        {
            Debug.Log("单位死亡，触发格子事件"+stats.currentHealth.Value);
        } ;
        [Header("UI绑定")]
        [UIBind("output")] public TextMeshProUGUI text;

        [BindUI("output")]
        public float outputui => output.CurrentValue; // 绑定输出值到UI
        public GridTipUI tipUI; // 绑定提示UI
        public static Action<bool> ShowGridTipAction;
        private void Awake()
        {
            if (string.IsNullOrEmpty(id))
                id = IdGenerator.GetUniqueId("Unit");
            // 确保格子具备 BuffManager，便于光环/技能统一管理
            BuffManager = BuffManager.Ensure(this);
            // 订阅格子进入和离开事件
            OnEntityInto += OnInto;
            OnEntityOutto+= OnOutto;
            //构建两重输出的连接
            Output.SetBaseValue(output);
            PropertyBinder.Bind(this);
            //output.AddBuff(new GridoutputBuff("test"));
            tipUI.cell = this;
            gridTips.Add(tipUI);
            type = type;
            ShowGridTipAction+= ShowGridTip;
        }


        // 显示格子提示
        public void ShowGridTip(bool show)
        {
            tipUI.gameObject.SetActive(show&&!this.isAir);
        }
        //设置格子提示颜色
   public void SetColorTip(Color color = default)
        {
            if (color == default)
                color = Color.white;
        
            var renderer = GetComponent<SpriteRenderer>();
            if (renderer != null)
                renderer.color = color;
        }
        //设置格子类型
        public void SetGridType(GridTypeSO type)
        {
            // 先触发旧类型的 OnExit
            gridType?.OnExit(this);
            // 切换类型
            gridType = type;
            // 再触发新类型的 OnEnter
            gridType?.OnEnter(this);
        }

        public override void OnInto(GridEntity gridEntity)
        {
            
            var c = gridEntity as UnitController;
            if (c != null)
            {
                c.OnDeath+= OnLocalUnitDead;
                
            }
           Services.Get<EventBus>().OnAuraTick.Invoke();
        }

        public override void OnOutto(GridEntity gridEntity)
        {
            var c = gridEntity as UnitController;
            if (c != null)
            {
                c.OnDeath-=OnLocalUnitDead;
                
            }
            Services.Get<EventBus>().OnAuraTick.Invoke();
        }

        void OnLocalUnitDead(UnitStats unitStats)
        {
            LocalUnitDead?.Invoke(unitStats);
        }

        private void OnDestroy()
        {
            ShowGridTipAction-= ShowGridTip;
        }
    }
}