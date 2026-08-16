using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// 挂载在单位(GameObject)上的 Buff 管理器。
    /// 负责：
    /// - 统一增删 Buff
    /// - 按来源(Source)批量移除
    /// - 统一触发/请求重算（对 Buffable&lt;T&gt;）
    /// 
    /// 说明：
    /// - 本类不依赖具体游戏逻辑；不会修改 Buffable&lt;T&gt; / Buff&lt;T&gt;。
    /// - Buff 仍然作用于具体的 Buffable&lt;T&gt; 属性；BuffManager 作为调度与生命周期管理入口。
    /// </summary>
    public sealed class BuffManager : MonoBehaviour
    {
        /// <summary>
        /// 从宿主 GameObject/Component 上获取 BuffManager；若没有则自动添加一个。
        /// </summary>
        public static BuffManager Ensure(GameObject host)
        {
            if (host == null) return null;
            if (!host.TryGetComponent<BuffManager>(out var mgr))
                mgr = host.AddComponent<BuffManager>();
            return mgr;
        }

        /// <summary>
        /// 从宿主 Component 上获取 BuffManager；若没有则自动添加一个。
        /// </summary>
        public static BuffManager Ensure(Component host)
        {
            if (host == null) return null;
            return Ensure(host.gameObject);
        }

        // BuffId -> BuffRecord 映射，记录 Buff 作用的目标、来源等信息，便于管理和移除。
        // 以 buffId 为 key，便于快速移除；同一 id 只允许存在一个（与 Buffable<T> 当前逻辑一致）
        private readonly Dictionary<string, BuffRecord> _buffs = new();

        // BuffId -> 移除方法 映射，确保每个 buffId 都有一个对应的移除方法（由添加时的 target 提供），避免使用 dynamic/反射调用移除逻辑。
        // 每个 buffId 都知道如何从其 target 上正确移除（避免使用 dynamic / 反射）
        private readonly Dictionary<string, Action> _removeActions = new();

        //Buff 叠层/刷新映射：StackKey -> BuffId，便于根据 StackKey 快速找到正在生效的 Buff 实例进行叠层/刷新处理。
        // 叠层/刷新以 StackKey 为 key；一个 StackKey 对应一个“生效中的 Buff 实例”（其 Stacks/RemainingSeconds 会变动）
        private readonly Dictionary<string, string> _stackKeyToBuffId = new();

        /// <summary>
        /// 当本 Manager 中的 Buff 发生变化（添加/移除/清理）时触发。
        /// 可用于 UI 刷新、调试显示等。
        /// </summary>
        public event Action Changed;

        private readonly struct BuffRecord
        {
            public readonly object Target; // Buffable<T> 实例（用 object 存以支持泛型）
            public readonly object Buff;   // Buff<T> 实例
            public readonly object Source;
            public readonly Action Recalculate;

            public BuffRecord(object target, object buff, object source, Action recalculate)
            {
                Target = target;
                Buff = buff;
                Source = source;
                Recalculate = recalculate;
            }
        }

        /// <summary>
        /// 添加一个 Buff 到指定的 Buffable 属性。
        /// 支持：
        /// - 可选持续时间（DurationSeconds > 0 自动倒计时移除）
        /// - 可配置叠层（同 StackKey 的 Buff 按 StackMode 叠层/刷新/替换）
        /// </summary>
        public bool Add<T>(Buffable<T> target, Buff<T> buff, object sourceOverride = null)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (buff == null) throw new ArgumentNullException(nameof(buff));

            if (sourceOverride != null)
                buff.Source = sourceOverride;

            var id = buff.Id;
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("Buff.Id 不能为空", nameof(buff));

            // 初始化运行态参数
            if (buff.Stacks <= 0) buff.Stacks = 1;
            if (buff.HasDuration)
                buff.RemainingSeconds = buff.DurationSeconds;

            // 叠层/刷新：同 StackKey 命中则根据模式处理（基于 IRuntimeBuff，避免泛型不一致）
            var stackKey = string.IsNullOrEmpty(buff.StackKey) ? id : buff.StackKey;
            if (!string.IsNullOrEmpty(stackKey) && _stackKeyToBuffId.TryGetValue(stackKey, out var existingBuffId))
            {
                if (_buffs.TryGetValue(existingBuffId, out var existingRecord) && existingRecord.Buff is IRuntimeBuff existingRuntime)
                {
                    switch (buff.StackMode)
                    {
                        case BuffStackMode.RefreshDuration:
                            if (existingRuntime.HasDuration)
                                existingRuntime.RemainingSeconds = existingRuntime.DurationSeconds;
                            // 刷新一般不需要重算数值（除非 Modify 依赖 RemainingSeconds），这里保持简单不重算
                            Changed?.Invoke();
                            return true;

                        case BuffStackMode.Stack:
                            {
                                var max = Mathf.Max(1, existingRuntime.MaxStacks);
                                existingRuntime.Stacks = Mathf.Clamp(existingRuntime.Stacks + 1, 1, max);
                                if (existingRuntime.HasDuration)
                                    existingRuntime.RemainingSeconds = existingRuntime.DurationSeconds;

                                existingRecord.Recalculate?.Invoke();
                                Changed?.Invoke();
                                return true;
                            }

                        case BuffStackMode.NoStack:
                        default:
                            // 替换：移除旧的再加新的
                            Remove(existingBuffId);
                            break;
                    }
                }
                else
                {
                    // stackKey 命中但类型不匹配或记录缺失：清理映射，走普通添加
                    _stackKeyToBuffId.Remove(stackKey);
                }
            }

            // 兼容旧行为：同 id 存在时先移除旧的
            if (_buffs.TryGetValue(id, out var existing))
            {
                InternalRemoveById(id, existing);
                _buffs.Remove(id);
                _removeActions.Remove(id);
            }

            target.AddBuff(buff);

            _buffs[id] = new BuffRecord(target, buff, buff.Source, target.Recalculate);
            _removeActions[id] = () => target.RemoveBuff(id);

            if (!string.IsNullOrEmpty(stackKey))
                _stackKeyToBuffId[stackKey] = id;

            Changed?.Invoke();
            return true;
        }


        //一个无需手动指定Buffable<T> 的 Add 重载，自动从宿主身上找到对应Buffable<T> 来添加 Buff（适用于单一 Buffable<T> 场景，或通过 StackKey 进行区分的多 Buffable<T> 场景）。
        public bool Add<T>(Buff<T> buff, object sourceOverride = null)
        {
            var t = buff.FindTarget(gameObject);
            if (t == null)
            {
                Debug.LogError($"buff的指定对象方法不合法");
                return false;
            }
           return Add(t, buff, sourceOverride);
        }
        /// <summary>
        /// 按 BuffId 移除 Buff。
        /// </summary>
        public bool Remove(string buffId)
        {
            if (string.IsNullOrEmpty(buffId)) return false;
            if (!_buffs.TryGetValue(buffId, out var record)) return false;

            // 反查并删除 stackKey 映射
            string toRemoveKey = null;
            foreach (var kv in _stackKeyToBuffId)
            {
                if (kv.Value == buffId) { toRemoveKey = kv.Key; break; }
            }
            if (toRemoveKey != null) _stackKeyToBuffId.Remove(toRemoveKey);

            InternalRemoveById(buffId, record);
            _buffs.Remove(buffId);
            _removeActions.Remove(buffId);

            Changed?.Invoke();
            return true;
        }

        /// <summary>
        /// 移除指定来源(Source)施加的所有 Buff。
        /// </summary>
        public int RemoveBySource(object source)
        {
            if (source == null) return 0;

            List<string> toRemove = null;
            foreach (var kv in _buffs)
            {
                if (ReferenceEquals(kv.Value.Source, source))
                {
                    toRemove ??= new List<string>();
                    toRemove.Add(kv.Key);
                }
            }

            if (toRemove == null) return 0;

            foreach (var id in toRemove)
                Remove(id);

            return toRemove.Count;
        }

        /// <summary>
        /// 清空所有 Buff。
        /// </summary>
        public void ClearAll()
        {
            if (_buffs.Count == 0) return;

            // 用副本键列表避免遍历中修改
            var keys = new List<string>(_buffs.Keys);
            foreach (var id in keys)
                Remove(id);
        }

        /// <summary>
        /// 查询某个 Buff 是否存在。
        /// </summary>
        public bool Has(string buffId) => !string.IsNullOrEmpty(buffId) && _buffs.ContainsKey(buffId);

        /// <summary>
        /// 统计当前 Buff 数量。
        /// </summary>
        public int Count => _buffs.Count;

        /// <summary>
        /// 获取当前所有运行态 Buff（只读视图）。
        /// 用途：UI 展示、调试。
        /// </summary>
        public IEnumerable<IRuntimeBuff> GetRuntimeBuffs()
        {
            foreach (var kv in _buffs)
            {
                if (kv.Value.Buff is IRuntimeBuff rb)
                    yield return rb;
            }
        }

        /// <summary>
        /// 尝试按 id 获取运行态 Buff。
        /// </summary>
        public bool TryGetRuntimeBuff(string buffId, out IRuntimeBuff runtime)
        {
            runtime = null;
            if (string.IsNullOrEmpty(buffId)) return false;
            if (!_buffs.TryGetValue(buffId, out var record)) return false;
            runtime = record.Buff as IRuntimeBuff;
            return runtime != null;
        }

        private void InternalRemoveById(string id, BuffRecord record)
        {
            // 先用记录在案的 removeAction，确保类型正确
            if (_removeActions.TryGetValue(id, out var remove))
            {
                remove.Invoke();
                return;
            }

            // 兜底：理论上不会走到这里
            // 但为了安全，仍尝试用 buffId 在目标上移除
            //（因为这里无法知道 target 的泛型参数，所以只能放弃兜底调用）
            Debug.LogWarning($"[BuffManager] Missing remove action for buff '{id}'. Target type: {record.Target?.GetType().Name}");
        }

        private void OnDestroy()
        {
            ClearAll();
        }

        private void Update()
        {
            if (_buffs.Count == 0) return;

            var dt = Time.deltaTime;
            if (dt <= 0f) return;

            List<string> expired = null;

            foreach (var kv in _buffs)
            {
                
                if (kv.Value.Buff is not IRuntimeBuff rb) continue;
                if (rb.Stacks <= 0)
                {
                    expired ??= new List<string>();
                    expired.Add(kv.Key);
                    continue;
                }
                if (!rb.HasDuration) continue;

                rb.RemainingSeconds -= dt;
                if (rb.RemainingSeconds <= 0f)
                {
                    expired ??= new List<string>();
                    expired.Add(kv.Key);
                }

               
            }

            if (expired == null) return;
            for (int i = 0; i < expired.Count; i++)
                Remove(expired[i]);
        }
    }
}
