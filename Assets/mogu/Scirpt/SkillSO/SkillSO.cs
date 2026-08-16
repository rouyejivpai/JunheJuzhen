using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using tools.runtime.gameplay.mogu.Scirpt.Vfx;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.Time;
using UnityEngine;

namespace Tools.Runtime.Gameplay
{
    //抽象能力配置类
    [CreateAssetMenu(fileName = "BehaviorConfig", menuName = "Behaviors/BehaviorConfig")]
    public abstract class SkillSO : ScriptableObject
    {
        
        public string Id;// 能力id，建议唯一
        public string Name;
        public SkillType Type;
        public SparseGridIntMapRef Map;
        public bool showMap;  //地图是否显示出来
        public bool auto;//是否无需意图驱动自动执行
        [TextArea(3, 10)]
        public string description;
        public int cost;// 消耗（例如：MP、能量等）
        public float cd;// 冷却时间（秒）
        public int targetCount;// 目标数量（例如：单体、范围等）
        /// <summary>
        /// 创建运行时技能实例。
        /// owner 用于给技能提供施法者上下文（动画、属性、召唤等能力）。
        /// </summary>
        public abstract SkillBase CreateSkill(UnitCombat owner);
    }

    public enum SkillType
    {
        None,
        Attack,
        Buff,
        Area,
        Mine
        // ... 其他类型
    }
    //运行态技能基类
    public abstract class SkillBase
    {
        /// <summary>技能宿主（通常是施法单位的 UnitCombat）。</summary>
        public UnitCombat Owner { get; private set; }
        public SkillType Type;
        public SkillSO SkillSo;
        public bool IsActive; // 技能是否处于激活状态
        public int cost;// 消耗（例如：MP、能量等）
        public string Id;
        public string Name;
        public string Description;
        public bool auto;//是否无需意图驱动自动执行
        public float durationSeconds;
        public float cd;// 冷却时间（秒）
        public AnimationService As;
        public SparseGridIntMapRef Map;
        public bool showMap=false; 
        public float cdAcc { get; set; } // 冷却计时器
        public bool isReady { get; set; }
        /// <summary>由 SkillSO.CreateSkill(owner) 注入宿主。</summary>
       public SkillBase(SkillSO skillSo)
        {
            this.SkillSo = skillSo;
            this.cost = skillSo.cost;
            this.cd = skillSo.cd;
            this.Type = skillSo.Type;
            this.Id = skillSo.Id;
            this.Description = skillSo.description;
            this.As = Services.Get<AnimationService>();
            this.auto = skillSo.auto;
            this.Name = skillSo.Name;
            this.Map = skillSo.Map;
            this.showMap = skillSo.showMap;
        }
        public void BindOwner(UnitCombat owner)
        {
            Owner = owner;
        }

        
        //技能初始化
        public virtual void Init(UnitCombat combat)
        {
            //监听时间时间
            Services.Get<TimeManager>().OnTick+= OnTick;
        }
        //监听时间方法
        protected virtual void OnTick(float deltaTime)
        {
            //如果技能未继续则计时
            if (!isReady)
            {
                
                cdAcc += deltaTime;
               //Debug.Log(cdAcc);
               
            }
            
            //
            if (cdAcc >= cd)
            {
              //  Debug.Log("技能"+Name+"冷却完成"+cd);
                     isReady = true;
                     cdAcc = 0;
            }
        }
        /// <summary>
        /// 统一的技能执行入口（推荐使用）。
        /// 默认实现会根据 ctx 内的目标，回落到旧的 Execute 重载，方便渐进迁移。
        /// </summary>
        public virtual void Execute(SkillContext ctx)
        {
            //重置冷却状态（如果有）
            cdAcc = 0;
            isReady = false;
            
        }

        public virtual void SetActive(bool active)
        {
            
        }
        
        //销毁生命周期
        public virtual void Destroy()
        {
            Services.Get<TimeManager>().OnTick-= OnTick;
        }
    }

}