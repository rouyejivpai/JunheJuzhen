using System;
using System.Collections.Generic;

namespace tools.runtime.gameplay.Buff
{
    public class BuffManager
    {
        public enum UniquePolicy
        {
            /// <summary>同 Id 全局唯一（忽略 Source）。</summary>
            ById,
            /// <summary>同 (Id, Source) 唯一（当前实现的行为）。</summary>
            ByIdAndSource
        }

        private readonly IBuffTarget target;
        private readonly Dictionary<(string id, object source), BuffData> activeBuffs = new();

        /// <summary>
        /// 控制 IsUnique=true 的 Buff 采用哪种唯一维度。
        /// 默认 ById（更符合“同类型只允许一个”）。
        /// </summary>
        public UniquePolicy UniqueMode { get; set; } = UniquePolicy.ById;

        public BuffManager(IBuffTarget target)
        {
            this.target = target ?? throw new ArgumentNullException(nameof(target));
        }

        public IReadOnlyCollection<BuffData> ActiveBuffs => activeBuffs.Values;

        public void AddBuff(BuffData buff)
        {
            if (buff == null) throw new ArgumentNullException(nameof(buff));
            if (string.IsNullOrEmpty(buff.Id)) throw new ArgumentException("BuffData.Id is required", nameof(buff));

            // 1) 先处理 IsUnique
            if (buff.IsUnique)
            {
                if (UniqueMode == UniquePolicy.ById)
                {
                    // 移除同 Id 的所有 buff
                    var toRemove = new List<(string, object)>();
                    foreach (var kv in activeBuffs)
                    {
                        if (kv.Value.Id == buff.Id)
                            toRemove.Add(kv.Key);
                    }
                    foreach (var k in toRemove) activeBuffs.Remove(k);
                }
                else
                {
                    // ByIdAndSource 下唯一性退化为默认 key 唯一
                }
            }

            var key = (buff.Id, buff.Source);

            // 2) 处理叠加/刷新
            if (activeBuffs.TryGetValue(key, out var existing))
            {
                if (buff.Stackable)
                {
                    var maxStacks = buff.MaxStacks;
                    if (maxStacks <= 0) maxStacks = int.MaxValue;

                    existing.Stacks = Math.Min(existing.Stacks + Math.Max(1, buff.Stacks), maxStacks);

                    // 刷新持续时间：取更大值（更符合“重新施加刷新时间”）
                    if (buff.Duration > 0)
                        existing.Duration = Math.Max(existing.Duration, buff.Duration);

                    // 注意：Value/Multiplier/StatId 等以 existing 为准（通常来自定义），这里不覆盖
                }
                else
                {
                    // 非叠加：刷新持续时间（若 buff.Duration > 0），否则保持永久
                    if (buff.Duration > 0)
                        existing.Duration = buff.Duration;
                }

                // 变更后都需要重算
                Recalculate();
                return;
            }

            // 3) 新增
            if (buff.Stackable && buff.Stacks <= 0) buff.Stacks = 1;
            activeBuffs[key] = buff;

            // 对状态类：新增时直接应用（便于即时生效）
            if (buff.Type == BuffType.StatusEffect)
                ApplyStatusDelta(buff, +1);

            Recalculate();
        }

        public void RemoveBuff(string id, object source)
        {
            var key = (id, source);
            if (activeBuffs.TryGetValue(key, out var buff))
            {
                if (buff.Type == BuffType.StatusEffect)
                    ApplyStatusDelta(buff, -1);

                activeBuffs.Remove(key);
                Recalculate();
            }
        }

        /// <summary>移除目标身上所有同 Id 的 Buff（忽略 Source）。</summary>
        public void RemoveBuffById(string id)
        {
            if (string.IsNullOrEmpty(id)) return;

            var removedAny = false;
            var keys = new List<(string, object)>();
            foreach (var kv in activeBuffs)
            {
                if (kv.Value.Id == id)
                    keys.Add(kv.Key);
            }

            foreach (var k in keys)
            {
                var buff = activeBuffs[k];
                if (buff.Type == BuffType.StatusEffect)
                    ApplyStatusDelta(buff, -1);

                activeBuffs.Remove(k);
                removedAny = true;
            }

            if (removedAny) Recalculate();
        }

        public void Update(float deltaTime)
        {
            if (deltaTime <= 0) return;

            var expired = new List<(string, object)>();
            foreach (var kv in activeBuffs)
            {
                var buff = kv.Value;
                if (buff.Duration > 0)
                {
                    buff.Duration -= deltaTime;
                    if (buff.Duration <= 0)
                        expired.Add(kv.Key);
                }
            }

            if (expired.Count == 0) return;

            foreach (var key in expired)
            {
                var buff = activeBuffs[key];
                if (buff.Type == BuffType.StatusEffect)
                    ApplyStatusDelta(buff, -1);

                activeBuffs.Remove(key);
            }

            Recalculate();
        }

        /// <summary>
        /// 对目标的数值属性做全量重算。
        /// 规则：final = base + sum(additive)；final *= Π(1 + multiplier)
        /// multiplier/additive 都按 stacks 放大。
        /// </summary>
        private void Recalculate()
        {
            var stats = target.Stats;
            if (stats == null) return;

            foreach (var statId in stats.EnumerateStatIds())
            {
                if (!stats.TryGetBaseValue(statId, out var baseValue))
                    continue;

                float add = 0f;
                float mul = 1f;

                foreach (var buff in activeBuffs.Values)
                {
                    if (buff.Type != BuffType.StatModifier) continue;
                    if (string.IsNullOrEmpty(buff.StatId)) continue;
                    if (!string.Equals(buff.StatId, statId, StringComparison.Ordinal)) continue;

                    var stacks = Math.Max(1, buff.Stacks);
                    add += buff.Value * stacks;

                    // Multiplier 以“每层增加 x%”理解
                    mul *= (float)Math.Pow(1.0 + buff.Multiplier, stacks);
                }

                stats.SetValue(statId, (baseValue + add) * mul);
            }
        }

        private void ApplyStatusDelta(BuffData buff, int sign)
        {
            var status = target.Status;
            if (status == null) return;
            if (string.IsNullOrEmpty(buff.StatusId)) return;

            // 对 status 容器来说，我们只做 add/remove。具体是否计数由游戏侧容器实现。
            if (sign > 0) status.Add(buff.StatusId);
            else status.Remove(buff.StatusId);
        }
    }
}