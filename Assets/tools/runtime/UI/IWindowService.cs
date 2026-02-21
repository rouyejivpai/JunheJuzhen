using System;

namespace Tools.Runtime.UI
{
    /// <summary>
    /// 窗口服务接口。
    /// 
    /// 作用：
    /// - 提供“打开/关闭/返回栈”的统一 API。
    /// - 让业务层不必关心窗口的实例化与层级管理。
    /// </summary>
    public interface IWindowService
    {
        /// <summary>
        /// 当前栈顶窗口（可能为 null）。
        /// </summary>
        WindowBase Top { get; }

        /// <summary>
        /// 打开一个窗口（将其推入栈）。
        /// 
        /// 参数：
        /// - prefab：窗口预制体。
        /// - args：打开参数（可为 null）。
        /// </summary>
        WindowBase Open(WindowBase prefab, WindowArgs args = null);

        /// <summary>
        /// 关闭栈顶窗口（如果存在）。
        /// </summary>
        void CloseTop();

        /// <summary>
        /// 关闭指定窗口（如果它仍在栈中）。
        /// </summary>
        void Close(WindowBase window);

        /// <summary>
        /// 当窗口打开时触发。
        /// </summary>
        event Action<WindowBase> WindowOpened;

        /// <summary>
        /// 当窗口关闭时触发。
        /// </summary>
        event Action<WindowBase> WindowClosed;
    }
}

