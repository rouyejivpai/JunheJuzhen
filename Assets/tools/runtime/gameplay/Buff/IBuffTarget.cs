using tools.runtime.gameplay.Buff;

namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// Buff 系统作用的目标抽象。游戏侧可以用任何对象来实现它（Unit/Character/Entity）。
    /// 不依赖具体引擎/实现。
    /// </summary>
    public interface IBuffTarget
    {
        /// <summary>
        /// 提供一个可选的、稳定的身份标识，方便调试/唯一性策略。
        /// 允许为 null。
        /// </summary>
        object Identity { get; }

        /// <summary>
        /// 目标的可修改“属性容器”。如果你的游戏不需要数值型 Buff，可以返回 null。
        /// </summary>
        IStatContainer Stats { get; }

        /// <summary>
        /// 目标的“状态容器”（例如眩晕、沉默、隐身等 bool/标签）。不需要可返回 null。
        /// </summary>
        IStatusContainer Status { get; }
    }
}
