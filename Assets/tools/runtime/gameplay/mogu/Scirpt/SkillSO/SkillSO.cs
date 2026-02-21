using Tools.Core;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    //抽象能力配置类
    [CreateAssetMenu(fileName = "BehaviorConfig", menuName = "Behaviors/BehaviorConfig")]
    public abstract class SkillSO : ScriptableObject
    {
        /// <summary>
        /// 创建运行时技能实例。
        /// owner 用于给技能提供施法者上下文（动画、属性、召唤等能力）。
        /// </summary>
        public abstract SkillBase CreateSkill(UnitCombat owner);
    }

    //能力接口
    public abstract class SkillBase
    {
        /// <summary>技能宿主（通常是施法单位的 UnitCombat）。</summary>
        public UnitCombat Owner { get; private set; }

        /// <summary>由 SkillSO.CreateSkill(owner) 注入宿主。</summary>
        public void BindOwner(UnitCombat owner)
        {
            Owner = owner;
        }

        /// <summary>
        /// 统一的技能执行入口（推荐使用）。
        /// 默认实现会根据 ctx 内的目标，回落到旧的 Execute 重载，方便渐进迁移。
        /// </summary>
        public virtual void Execute(SkillContext ctx)
        {
            if (ctx == null)
            {
                Execute();
                return;
            }

            if (ctx.TargetUnit != null)
            {
                Execute(ctx.TargetUnit);
                return;
            }

            if (ctx.TargetGrid != null)
            {
                Execute(ctx.TargetGrid);
                return;
            }

            Execute();
        }

        // --- 旧 API：保留，便于你现有技能类不改也能继续跑 ---
        public virtual void Execute()
        {
        }

        public virtual void Execute(UnitController target)
        {
        }

        public virtual void Execute(Grid target)
        {
        }
    }

}