using System;
using System.Collections.Generic;

namespace Tools.Eventing
{
    /// <summary>
    /// 进程内强类型事件总线（Event Bus）。
    /// 
    /// 你可以把它理解为：
    /// - 一种“解耦”的消息传递方式：发布者不需要知道谁在监听；监听者也不需要持有发布者引用。
    /// 
    /// 特点：
    /// - 事件类型强约束：用泛型 <typeparamref name="T"/> 区分不同事件。
    /// - 订阅返回 <see cref="IDisposable"/>：便于在 OnDisable/OnDestroy 里一键取消订阅，避免内存/回调泄漏。
    /// 
    /// 常见用法：
    /// - 订阅：_sub = Services.Get&lt;EventBus&gt;().Subscribe&lt;PlayerDied&gt;(OnPlayerDied);
    /// - 取消：_sub?.Dispose();
    /// - 发布：Services.Get&lt;EventBus&gt;().Publish(new PlayerDied { ... });
    /// </summary>
    public sealed class EventBus
    {
        /// <summary>
        /// 事件处理器表。
        /// 
        /// 含义：
        /// - Key：事件类型（typeof(T)）。
        /// - Value：该事件类型对应的回调列表。
        /// </summary>
        private readonly Dictionary<Type, List<Delegate>> _handlers = new Dictionary<Type, List<Delegate>>();

        /// <summary>
        /// 订阅某个事件类型。
        /// 
        /// 参数：
        /// - handler：事件回调（不能为 null）。
        /// 
        /// 返回：
        /// - 一个可释放对象；调用 Dispose() 即可取消本次订阅。
        /// 
        /// 异常：
        /// - <see cref="ArgumentNullException"/>：handler 为 null。
        /// </summary>
        public IDisposable Subscribe<T>(Action<T> handler)
        {
            // 关键步骤 1：参数检查。
            if (handler == null) throw new ArgumentNullException(nameof(handler));

            // 关键步骤 2：获取事件类型并找到对应列表。
            var type = typeof(T);

            if (!_handlers.TryGetValue(type, out var list))
            {
                // 关键步骤 3：首次订阅该事件类型时创建列表。
                list = new List<Delegate>(8);
                _handlers[type] = list;
            }

            // 关键步骤 4：加入回调列表。
            list.Add(handler);

            // 关键步骤 5：返回可释放订阅对象，便于调用方在合适时机取消订阅。
            return new Subscription(() => Unsubscribe(handler));
        }

        /// <summary>
        /// 取消订阅某个事件类型的回调。
        /// 
        /// 参数：
        /// - handler：要取消的回调（为 null 时直接返回）。
        /// </summary>
        public void Unsubscribe<T>(Action<T> handler)
        {
            // 关键步骤 1：空检查。
            if (handler == null) return;

            // 关键步骤 2：找到该事件类型的回调列表。
            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var list)) return;

            // 关键步骤 3：反向遍历安全移除（避免 RemoveAt 影响后续索引）。
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == (Delegate)handler)
                    list.RemoveAt(i);
            }

            // 关键步骤 4：如果该事件类型没有任何订阅者了，清理 Key。
            if (list.Count == 0)
                _handlers.Remove(type);
        }

        /// <summary>
        /// 发布一个事件。
        /// 
        /// 参数：
        /// - evt：事件实例（可以是 struct 或 class；也可以用 record/普通类）。
        /// </summary>
        public void Publish<T>(T evt)
        {
            // 关键步骤 1：找到该事件类型的订阅列表。
            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var list)) return;

            // 关键步骤 2：按索引遍历，允许回调内部取消订阅（不会因为 foreach 枚举器失效而报错）。
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is Action<T> cb)
                    cb(evt);
            }
        }

        /// <summary>
        /// 订阅句柄。
        /// 
        /// 用法：
        /// - 调用 Dispose() 触发取消订阅逻辑。
        /// </summary>
        private sealed class Subscription : IDisposable
        {
            /// <summary>
            /// 实际的释放逻辑（通常是一个 Unsubscribe 调用）。
            /// </summary>
            private Action _dispose;

            /// <summary>
            /// 构造函数。
            /// 
            /// 参数：
            /// - dispose：释放行为。
            /// </summary>
            public Subscription(Action dispose) => _dispose = dispose;

            /// <summary>
            /// 取消订阅。
            /// 
            /// 注意：
            /// - Dispose 是幂等的：调用多次也只会生效一次。
            /// </summary>
            public void Dispose()
            {
                // 关键步骤：执行一次后置空，避免重复调用。
                _dispose?.Invoke();
                _dispose = null;
            }
        }
    }
}
