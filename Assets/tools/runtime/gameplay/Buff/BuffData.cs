namespace tools.runtime.gameplay.Buff
{
    public enum BuffType
    {
        StatModifier,
        StatusEffect
    }

    /// <summary>
    /// 一个尽量通用的 Buff 数据载体（既可当定义也可当实例使用）。
    /// 说明：如果你希望“配置”和“运行时实例”严格分离，可以后续再拆成 BuffDefinition/BuffInstance。
    /// </summary>
    public class BuffData
    {
        /// <summary>Buff 唯一标识（例如 "Haste" / "Poison"）。</summary>
        public string Id;

        /// <summary>
        /// Buff 来源（施法者/技能/道具等）。用于去重/刷新。
        /// 建议游戏侧传稳定的引用对象（同一个施加者实例）。
        /// </summary>
        public object Source;

        public BuffType Type;

        /// <summary>持续时间，<=0 表示永久。</summary>
        public float Duration;

        /// <summary>
        /// 数值型 Buff：加法项（最终值 += Value）。
        /// 例如 MoveSpeed +1。
        /// </summary>
        public float Value;

        /// <summary>
        /// 数值型 Buff：乘法项（最终值 *= (1 + Multiplier)）。
        /// 例如 MoveSpeed *1.2 => Multiplier = 0.2。
        /// </summary>
        public float Multiplier;

        /// <summary>
        /// 是否唯一（同一目标上只允许一个）。
        /// 唯一维度由 BuffManager 的 UniquePolicy 决定。
        /// </summary>
        public bool IsUnique;

        /// <summary>
        /// 作用的属性 key（Type = StatModifier 时使用），例如 "MoveSpeed"/"AttackDamage"。
        /// </summary>
        public string StatId;

        /// <summary>
        /// 作用的状态 key（Type = StatusEffect 时使用），例如 "Stun"/"Silence"。
        /// </summary>
        public string StatusId;

        /// <summary>
        /// 是否可叠加（同 key 重复添加时）。默认 false：重复添加会刷新/忽略，具体由 BuffManager 处理。
        /// </summary>
        public bool Stackable;

        /// <summary>
        /// 当 Stackable=true 时的最大层数。0 或负数表示不限制。
        /// </summary>
        public int MaxStacks;

        /// <summary>
        /// 当前层数（运行时）。若不使用层数系统可忽略。
        /// </summary>
        public int Stacks = 1;
    }
}