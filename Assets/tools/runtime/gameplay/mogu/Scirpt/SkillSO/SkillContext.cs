using System.Collections.Generic;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 技能执行的通用上下文：把“施法者/目标/额外参数”统一起来，避免 Execute 重载爆炸。
    /// </summary>
    public sealed class SkillContext
    {
        /// <summary>技能宿主（通常是施法单位的 UnitCombat）。</summary>
        public UnitCombat Owner { get; }

        /// <summary>施法者控制器（便于播放动画/取阵营等）。</summary>
        public UnitController Caster => Owner != null ? Owner.Controller : null;

        /// <summary>施法者属性（便于读取攻击力等）。</summary>
        public UnitStats CasterStats => Owner != null ? Owner.Stats : null;

        /// <summary>目标单位（可空）。</summary>
        public UnitController TargetUnit { get; set; }

        /// <summary>目标格子（可空）。</summary>
        public Grid TargetGrid { get; set; }

        /// <summary>
        /// 额外参数（可选）。
        /// 例如：技能等级、倍率、召唤物 prefab 覆盖等。
        /// </summary>
        public IDictionary<string, object> Args { get; }

        public SkillContext(UnitCombat owner, IDictionary<string, object> args = null)
        {
            Owner = owner;
            Args = args ?? new Dictionary<string, object>();
        }

        public T GetArg<T>(string key, T defaultValue = default)
        {
            if (Args != null && Args.TryGetValue(key, out var value) && value is T t)
                return t;
            return defaultValue;
        }
    }
}

