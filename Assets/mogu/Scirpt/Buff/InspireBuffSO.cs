using System;
using Tools.Runtime.Gameplay;
using tools.runtime.gameplay.Buff;
using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    /// <summary>
    /// 鼓舞 Buff 的静态配置（SO）。
    /// 
    /// 用法：在项目里创建该资产，然后在施加 Buff 时调用
    /// <code>var runtime = (InspireBuff)inspireBuffSo.CreateRuntime(combat);</code>
    /// 或者将返回值作为 Buff&lt;Action&lt;float&gt;&gt; 传给 BuffManager.Add。
    /// </summary>
    [CreateAssetMenu(fileName = "InspireBuff", menuName = "Gameplay/Buff/Inspire")]
    public sealed class InspireBuffSO : BuffSO
    {
        [Header("Inspire Parameters")]
        [Min(0.01f)]
        public float intervalSeconds = 2f;

        public float addAmount = 2f;

        /// <summary>
        /// source 约定传 UnitCombat（鼓舞需要写入其 Stats.currentStore）。
        /// </summary>
        public override IRuntimeBuff CreateRuntime(object source = null)
        {
            var combat = RequireSource<UnitCombat>(source);

            var buff = new InspireBuff(
                id: GetRuntimeId(),
                combat: combat,
                intervalSeconds: intervalSeconds,
                addAmount: addAmount);

            return BuildRuntime(buff, source);
        }
    }
}
