using UnityEngine;

namespace Tools.Runtime.UI
{
    /// <summary>
    /// 所有窗口/面板的基类。
    /// 
    /// 设计目标：
    /// - 在 GameJam 中快速统一生命周期：打开/关闭/返回。
    /// - 让窗口本体只关心表现与交互，不关心“谁管理我”。
    /// 
    /// 用法：
    /// - 做一个 Prefab（挂 CanvasGroup/Animator 可选），根物体挂一个继承 WindowBase 的脚本。
    /// - 通过 <see cref="WindowService"/> 打开/关闭。
    /// </summary>
    public abstract class WindowBase : MonoBehaviour
    {
        /// <summary>
        /// 窗口是否阻挡输入。
        /// 
        /// 含义：
        /// - true：表示该窗口打开后，通常应该让“Gameplay 输入”失效，只保留 UI 输入。
        /// - false：用于纯提示型 UI（例如角落 HUD），不需要抢占焦点。
        /// </summary>
        [SerializeField]
        private bool blocksInput = true;

        /// <summary>
        /// 对外只读：是否阻挡输入。
        /// </summary>
        public bool BlocksInput => blocksInput;

        /// <summary>
        /// 由 WindowService 调用：窗口被打开。
        /// 
        /// 参数：
        /// - args：打开参数（可能为 null）。
        /// </summary>
        public virtual void OnOpen(WindowArgs args) { }

        /// <summary>
        /// 由 WindowService 调用：窗口即将被关闭。
        /// </summary>
        public virtual void OnClose() { }
    }
}

