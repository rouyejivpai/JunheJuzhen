using System;
using System.Collections.Generic;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using tools.runtime.gameplay.Buff;
using Tools.Runtime.Gameplay.Common;
using Tools.Runtime.UI.ReactUI;
using Unity.VisualScripting;
using DG.Tweening;

namespace Tools.Runtime.Gameplay
{


    public class UnitController : GridEntity,IBuffTarget
    {
        [Header("标识")]

        [SerializeField] private string unitId;



        /// <summary>
        /// 带前缀的唯一字符串 id（自动赋值），例如：Unit_1。
        /// </summary>
        public string UnitId => unitId;

        [BindUI("Name")] public string Name => data.unitName;
        [BindUI("Type")] public string Type => data.unitName;

        [Header("引用和数据")]
        public MushroomSO data; // 引用静态模板 SO
        public UnitStats stats;
        public UnitCombat combat;
        public UnitAI ai;
        public Animator animator;
        public camp camp => stats.Camp;
        public Buffable<Action<UnitStats>> OnDeathWord = new Buffable<Action<UnitStats>>(delegate{});//死亡事件，允许外部添加Buff修改
        /// 事件
        public Action<UnitStats> OnDeath = unitStats =>
        {
            Debug.Log("死亡事件");
        }; // 事件通知死亡
        //用于放没有对象的buff
        public Buffable<Null> NullBuff = new Buffable<Null>(null); // 
        public BuffManager BuffManager { get; private set; }

        private void Awake()
        {

            if (string.IsNullOrEmpty(unitId))
                unitId = IdGenerator.GetUniqueId("Unit");


            // 获取组件
            stats = GetComponent<UnitStats>();
            combat = GetComponent<UnitCombat>();
            ai = GetComponent<UnitAI>();
            animator = GetComponent<Animator>();
            // 用 SO 初始化运行时数据
            
            // 确保单位有 BuffManager
            BuffManager = BuffManager.Ensure(this);
        }


        private void Update()
        {
            //如果缺少动画，则执行程序化缩放
            // 移到了 Init 中通过 DOTween 实现
        }

        //统一初始化
       public void Init(MushroomSO data)
        {
            this.data = data;
            gameObject.GetComponent<SpriteRenderer>().sprite = data.Sprite;
            if (data.animator!=null)
            {
                gameObject.GetComponent<Animator>().runtimeAnimatorController = data.animator;
            }
            else
            {
                Vector3 originalScale = transform.localScale;
                transform.localScale = Vector3.zero; // 初始大小设为0
                
                // 先执行出生的弹出动画，完成后再执行呼吸缩放
                transform.DOScale(originalScale, 0.4f)
                    .SetEase(Ease.OutBack)
                    .OnComplete(() =>
                    {
                        // 添加随机延迟，防止多个单位同步呼吸
                        float randomDelay = UnityEngine.Random.Range(0f, 0.8f);
                        transform.DOScaleY(originalScale.y * 1.1f, 0.8f)
                            .SetLoops(-1, LoopType.Yoyo)
                            .SetEase(Ease.InOutSine)
                            .SetDelay(randomDelay);
                    });
            }
            
            stats.Initialize(data);
            combat.Init();
            ai.Init();
            //RecalculateCollider();
        }
       
        public void RecalculateCollider()
        {
            var sr = GetComponent<SpriteRenderer>();
            var pc = GetComponent<PolygonCollider2D>();

            if (sr.sprite == null) return;

            // 清空原有路径
            pc.pathCount = sr.sprite.GetPhysicsShapeCount();

            // 遍历所有物理形状并设置
            for (int i = 0; i < pc.pathCount; i++)
            {
                List<Vector2> points = new List<Vector2>();
                sr.sprite.GetPhysicsShape(i, points);
                pc.SetPath(i, points.ToArray());
            }
        }
    }

}