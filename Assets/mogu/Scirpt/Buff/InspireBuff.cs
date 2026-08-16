using System;
using Tools.Runtime.Gameplay;
using tools.runtime.gameplay.Buff;
using UnityEngine;

namespace tools.runtime.gameplay.mogu.Scirpt.Buff
{
    /// <summary>
    /// 鼓舞：每 intervalSeconds 秒增加 addAmount 资源。
    /// 
    /// 技术实现：
    /// - 作用于 UnitCombat.Mine（可 buff 的采集能力）
    /// - 包裹 Mine 的调用链，在回调里累计时间并定时加资源
    /// 
    /// 注意：
    /// - 该 Buff 不依赖 BuffManager 的 Tick；只要 Mine 每帧被调用即可生效。
    /// </summary>
    public sealed class InspireBuff : Buff<Action<float>>
    {
        private readonly UnitCombat _combat;
        private readonly float _intervalSeconds;
        private readonly float _addAmount;

        private float _timer;

        public InspireBuff(string id, UnitCombat combat, float intervalSeconds = 2f, float addAmount = 2f, int order = 0)
            : base(id)
        {
            _combat = combat;
            _intervalSeconds = Mathf.Max(0.01f, intervalSeconds);
            _addAmount = addAmount;
            Order = order;

            // 光环类 Buff 通常由外部管理启停，这里不主动设置 DurationSeconds。
        }

        public override Action<float> Modify(Action<float> mine)
        {
            return dt =>
            {
                _timer += dt;
                while (_timer >= _intervalSeconds)
                {
                    _timer -= _intervalSeconds;

                    if (_combat != null && _combat.Stats != null && _combat.Stats.currentStore != null)
                    {
                        _combat.Stats.currentStore.Value += _addAmount;
                    }
                }

                mine?.Invoke(dt);
            };
        }
    }
}
