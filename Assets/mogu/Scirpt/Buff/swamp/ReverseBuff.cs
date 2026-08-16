using System;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.Tilemap;
using tools.runtime.gameplay.Buff;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff.swamp
{
    /// <summary>
    /// 示例：对采集行为(Action&lt;float&gt;)进行“包装”的 Buff。
    /// 
    /// 关键点：
    /// - Buff 本身不可能凭空拿到 controller/stats 等上下文；
    ///   需要在构造时把上下文（owner）注入进来，然后用闭包捕获。
    /// - Modify 的参数 value 就是“原来的方法/上一个 buff 结算后的方法”，
    ///   你可以选择调用它（推荐）以保留原行为。
    /// </summary>
    public sealed class ReverseBuff : Buff<Action<float>>
    {
        private readonly UnitCombat _owner;

        public ReverseBuff(string id, UnitCombat owner) : base(id)
        {
            _owner = owner;
        }

        public override Action<float> Modify(Action<float> value)
        {
            return deltaTime =>
            {
                
                // 再叠加/替换你的 buff 效果（此处示例：再额外采集一次）
                if (_owner == null) return;

                var controller = _owner.Controller;
                var stats = _owner.Stats;
                if (controller == null || stats == null) return;

                if (controller.CurrentGrid is not GridCell currentGrid) return;

                var output = currentGrid.output;
                if (stats.currentStore.Value < stats.maxStore.Value)
                {
                    stats.currentStore.Value -= output * deltaTime;
                }
            };
        }
    }
}