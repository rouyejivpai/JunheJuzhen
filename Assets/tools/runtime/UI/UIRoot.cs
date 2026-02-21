using UnityEngine;

namespace Tools.Runtime.UI
{
    /// <summary>
    /// UI 根节点（建议常驻）。
    /// 
    /// 作用：
    /// - 作为所有窗口/弹窗的父物体，统一管理层级与屏幕适配。
    /// - 通常会挂一个 Canvas（Screen Space - Overlay）和一个 CanvasScaler。
    /// 
    /// 用法：
    /// - 建议把 UIRoot 做成 prefab，然后在 ToolsRoot 里引用并实例化。
    /// - 或者在场景里手动放一个 UIRoot（但多场景时要注意重复）。
    /// </summary>
    public sealed class UIRoot : MonoBehaviour
    {
        /// <summary>
        /// UI 窗口的容器（一般是一个空的 RectTransform）。
        /// 
        /// 含义：
        /// - WindowService 打开的所有窗口都会成为该节点的子物体。
        /// - 这样你可以在这里统一控制排序层、缩放、全局偏移等。
        /// </summary>
        [SerializeField]
        private Transform windowsRoot;

        /// <summary>
        /// 对外提供窗口根节点。
        /// </summary>
        public Transform WindowsRoot => windowsRoot != null ? windowsRoot : transform;

        private void Awake()
        {
            // 关键步骤：常驻（可选）。
            // 如果你希望 UI 跨场景存在，把它打开；单场景也没副作用。
            DontDestroyOnLoad(gameObject);
        }
    }
}

