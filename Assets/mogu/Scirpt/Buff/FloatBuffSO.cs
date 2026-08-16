using System;
using tools.runtime.gameplay.Buff;
using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    /// <summary>
    /// 通用 Float Buff 配置（SO）：配置“加多少/乘多少/持续/叠层”等通用项，并通过 target 选择要作用的 Buffable<float>。
    /// 
    /// 说明：
    /// - SO 只保存“目标是什么”的选择；真正的目标查找在运行时通过 resolver 完成（IL2CPP 友好，不用反射）。
    /// - CreateRuntime 只负责创建运行时 FloatBuff（修改逻辑），不做自动 Add。
    /// </summary>
    [CreateAssetMenu(fileName = "FloatBuff", menuName = "Gameplay/Buff/FloatBuff")]
    public sealed class FloatBuffSO : BuffSO
    {
        public FloatBuffTarget target = FloatBuffTarget.None;

        public FloatBuffOp op = FloatBuffOp.Add;

        public float amount = 0f;

        public override IRuntimeBuff CreateRuntime(object source = null)
        {
            // 运行时 buff 只负责 Modify 数值；目标由外部（或后续扩展的 binder）通过 resolver 得到。
            var buff = new FloatBuff(GetRuntimeId(), value: amount, order: Order);

            // 乘法等其它操作：这里用 RuntimeBuff<float> 复用，避免写一堆运行时类。
            if (op == FloatBuffOp.Mul)
            {
                var mul = new RuntimeBuff<float>(GetRuntimeId(), (v, stacks) => v * Mathf.Pow(amount, Mathf.Max(1, stacks)));
                return BuildRuntime(mul, source);
            }

            // 默认加法：沿用你现有 FloatBuff
            return BuildRuntime(buff, source);
        }
    }

    public enum FloatBuffOp
    {
        Add = 0,
        Mul = 1,
    }

    /// <summary>
    /// Float Buff 可选目标。
    /// 这里先覆盖仓库中已存在的、明确的 Buffable<float>：
    /// - RuntimeData.MaxStore（最大库存）
    /// - GridCell.Output（格子产出）
    /// 
    /// 你后续要支持“攻击/冷却”等，只需在 resolver 的 switch 里新增分支和枚举值即可。
    /// </summary>
    public enum FloatBuffTarget
    {
        None = 0,

        RuntimeDataMaxStore = 10,

        CurrentGridOutput = 20,
    }

    /// <summary>
    /// 目标解析器（resolver）：把 FloatBuffTarget 映射成实际的 Buffable<float>。 
    /// </summary>
    public static class FloatBuffTargetResolver
    {
        /// <summary>
        /// 从上下文中解析出目标 Buffable<float>。
        /// ctx 可以是：
        /// - Tools.Runtime.Gameplay.UnitCombat
        /// - Tools.Runtime.Gameplay.RuntimeData
        /// - Tools.Runtime.Gameplay.Tilemap.GridCell
        /// 也可以扩展支持其他类型。
        /// </summary>
        public static Buffable<float> Resolve(object ctx, FloatBuffTarget target)
        {
            if (ctx == null) return null;

            switch (target)
            {
                case FloatBuffTarget.RuntimeDataMaxStore:
                    // ctx 允许直接传 RuntimeData，也允许传任意对象并从 Services 获取
                    if (ctx is Tools.Runtime.Gameplay.RuntimeData rd)
                        return rd.MaxStore;
                    return Tools.Core.Services.Get<Tools.Runtime.Gameplay.RuntimeData>()?.MaxStore;

                case FloatBuffTarget.CurrentGridOutput:
                    // 从 UnitCombat 找当前格子，再取 GridCell.Output
                    if (ctx is Tools.Runtime.Gameplay.UnitCombat combat)
                    {
                        if (combat.Controller == null) return null;
                        if (combat.Controller.CurrentGrid is not Tools.Runtime.Gameplay.GridCell cell) return null;
                        return cell.Output;
                    }
                    // 也允许直接传 GridCell
                    if (ctx is Tools.Runtime.Gameplay.GridCell directCell)
                        return directCell.Output;
                    return null;

                case FloatBuffTarget.None:
                default:
                    return null;
            }
        }
    }
}
