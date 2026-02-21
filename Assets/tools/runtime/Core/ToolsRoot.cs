using UnityEngine;

namespace Tools.Core
{
    /// <summary>
    /// 工具包的启动入口（Bootstrap）。
    /// 
    /// 它做的事情很少，但很关键：
    /// 1) 确保工具包只初始化一次（防止重复创建全局服务）。
    /// 2) 自身常驻（DontDestroyOnLoad），让工具包跨场景存在。
    /// 3) 调用 <see cref="Services.Initialize"/> 初始化并注册全局服务（事件总线、场景切换等）。
    /// 4) （可选）实例化一个常驻 UI 根节点预制体（后续 UI 模块会用到）。
    /// 
    /// ✅用法（推荐）：
    /// - 在你的第一个场景（Boot/MainMenu）里创建一个空物体，挂上本组件。
    /// - 把该场景放到 Build Settings 的第一个。
    /// 
    /// 注意：
    /// - 这个类应尽量保持“薄”，只负责启动/装配，不承载业务逻辑。
    /// - 业务逻辑应写在各个 Service（尽量是纯 C# 类）里，便于复用与测试。
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class ToolsRoot : MonoBehaviour
    {
        [Header("可选：指定一个 UI 根节点预制体（如果你希望 UI 跨场景常驻）")]
        [SerializeField]
        private GameObject uiRootPrefab;

        /// <summary>
        /// 工具包是否已经完成启动。
        /// 
        /// 含义：
        /// - Unity 切场景时会重新创建场景内物体；如果多个场景都放了 ToolsRoot，就可能出现多个实例。
        /// - 用静态标记可以保证进程生命周期内只启动一次。
        /// </summary>
        private static bool s_booted;

        /// <summary>
        /// Unity 生命周期：对象加载时调用。
        /// 
        /// 功能：
        /// - 去重：如果已经启动过，则销毁重复的 ToolsRoot。
        /// - 常驻：将本物体设置为 DontDestroyOnLoad。
        /// - 启动：调用 <see cref="Bootstrap"/> 进行工具包初始化。
        /// </summary>
        private void Awake()
        {
            // 关键步骤 1：防止重复 ToolsRoot 导致重复初始化。
            if (s_booted)
            {
                Destroy(gameObject);
                return;
            }

            s_booted = true;

            // 关键步骤 2：让工具包跨场景常驻。
            DontDestroyOnLoad(gameObject);

            // 关键步骤 3：执行初始化。
            Bootstrap();
        }

        /// <summary>
        /// 执行工具包启动逻辑。
        /// 
        /// 设计原则：
        /// - 这里只做“装配/注册/创建根节点”这类基础工作。
        /// - 不在这里写业务功能，避免 ToolsRoot 变成巨型 Manager。
        /// </summary>
        private void Bootstrap()
        {
            // 关键步骤 1：初始化服务容器，并注册工具包内置服务。
            Services.Initialize();

            // 关键步骤 2（可选）：创建 UI 根节点。
            // 如果你的 UI Root 需要跨场景常驻，请在该预制体自身 Awake 里调用 DontDestroyOnLoad，
            // 或者在这里对实例调用 DontDestroyOnLoad（看你的 UI 模块架构再决定）。
            if (uiRootPrefab != null)
            {
                Instantiate(uiRootPrefab);
            }
        }
    }
}
