using System;
using System.Collections.Generic;
using Tools.Core;
using Tools.Eventing;
using UnityEngine;

namespace Tools.Runtime.UI
{
    /// <summary>
    /// 窗口服务：管理一个“窗口栈”。
    /// 
    /// 功能：
    /// - Open：实例化 prefab 并入栈。
    /// - CloseTop：关闭栈顶。
    /// - Close(window)：关闭指定窗口（存在则移除）。
    /// 
    /// 设计取舍（GameJam 友好）：
    /// - 不引入 Addressables/复杂配置；先用“直接传 prefab”方式最省脑。
    /// - 通过 <see cref="UIRoot"/> 统一管理层级。
    /// - 通过 EventBus 广播 WindowOpened/WindowClosed（可选），方便音效/暂停逻辑解耦。
    /// </summary>
    public sealed class WindowService : IWindowService
    {
        /// <summary>
        /// UI 根节点。
        /// </summary>
        private readonly UIRoot _uiRoot;

        /// <summary>
        /// 窗口栈。
        /// </summary>
        private readonly List<WindowBase> _stack = new List<WindowBase>(8);

        /// <summary>
        /// 可选：事件总线。
        /// 
        /// 含义：
        /// - 如果项目里注册了 EventBus，则广播窗口开关事件。
        /// - 没注册也不影响 WindowService 本身工作。
        /// </summary>
        private readonly EventBus _bus;

        public event Action<WindowBase> WindowOpened;
        public event Action<WindowBase> WindowClosed;

        public WindowBase Top => _stack.Count > 0 ? _stack[_stack.Count - 1] : null;

        /// <summary>
        /// 构造函数。
        /// 
        /// 参数：
        /// - uiRoot：场景中的 UIRoot。
        /// </summary>
        public WindowService(UIRoot uiRoot)
        {
            _uiRoot = uiRoot != null ? uiRoot : throw new ArgumentNullException(nameof(uiRoot));

            // 关键步骤：EventBus 是可选依赖；拿不到也没关系。
            try { _bus = Services.Get<EventBus>(); }
            catch { _bus = null; }
        }

        public WindowBase Open(WindowBase prefab, WindowArgs args = null)
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));

            // 关键步骤 1：实例化。
            var instance = UnityEngine.Object.Instantiate(prefab, _uiRoot.WindowsRoot);

            // 关键步骤 2：入栈。
            _stack.Add(instance);

            // 关键步骤 3：通知窗口。
            instance.OnOpen(args);

            // 关键步骤 4：事件回调。
            WindowOpened?.Invoke(instance);
            _bus?.Publish(new WindowOpenedEvent(instance));

            return instance;
        }

        public void CloseTop()
        {
            var top = Top;
            if (top == null) return;
            Close(top);
        }

        public void Close(WindowBase window)
        {
            if (window == null) return;

            // 关键步骤 1：如果不在栈中，则直接忽略。
            var index = _stack.LastIndexOf(window);
            if (index < 0) return;

            // 关键步骤 2：从栈中移除。
            _stack.RemoveAt(index);

            // 关键步骤 3：通知窗口并销毁实例。
            window.OnClose();
            UnityEngine.Object.Destroy(window.gameObject);

            // 关键步骤 4：事件回调。
            WindowClosed?.Invoke(window);
            _bus?.Publish(new WindowClosedEvent(window));
        }

        /// <summary>
        /// 窗口打开事件（EventBus 用）。
        /// </summary>
        public readonly struct WindowOpenedEvent
        {
            /// <summary>
            /// 被打开的窗口实例。
            /// </summary>
            public readonly WindowBase Window;

            public WindowOpenedEvent(WindowBase window) => Window = window;
        }

        /// <summary>
        /// 窗口关闭事件（EventBus 用）。
        /// </summary>
        public readonly struct WindowClosedEvent
        {
            /// <summary>
            /// 被关闭的窗口实例。
            /// </summary>
            public readonly WindowBase Window;

            public WindowClosedEvent(WindowBase window) => Window = window;
        }
    }
}

