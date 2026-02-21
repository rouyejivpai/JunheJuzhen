using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Tools.Runtime.SceneFlow
{
    /// <summary>
    /// 场景加载服务（极简版，支持同步/异步 + 进度回调）。
    /// 
    /// 设计点：
    /// - 本类是“纯 C# 服务类”，但内部需要跑协程；因此会创建一个隐藏的 Runner 物体来承载协程。
    /// - Runner 是 DontDestroyOnLoad，保证跨场景也能继续加载流程。
    /// 
    /// 常见用法：
    /// var loader = Services.Get&lt;SceneLoader&gt;();
    /// loader.LoadAsync("Game", p =&gt; ui.SetProgress(p), () =&gt; ui.Hide());
    /// </summary>
    public sealed class SceneLoader
    {
        /// <summary>
        /// 协程宿主。
        /// 
        /// 含义：
        /// - SceneLoader 本身不是 MonoBehaviour，不能直接 StartCoroutine。
        /// - 通过一个隐藏 MonoBehaviour（Runner）来执行协程。
        /// </summary>
        private readonly Runner _runner;

        /// <summary>
        /// 构造函数。
        /// 
        /// 功能：
        /// - 创建隐藏 Runner GameObject，并设置为 DontDestroyOnLoad。
        /// - 以后所有异步加载都通过 Runner 来跑协程。
        /// </summary>
        public SceneLoader()
        {
            // 关键步骤 1：创建隐藏的宿主物体。
            var go = new GameObject("[Tools.SceneLoader]");

            // 关键步骤 2：跨场景常驻，避免加载过程中切场景导致协程中断。
            UnityEngine.Object.DontDestroyOnLoad(go);

            // 关键步骤 3：隐藏（Hierarchy 不显示；并且不保存到场景）。
            go.hideFlags = HideFlags.HideAndDontSave;

            // 关键步骤 4：挂载 Runner 组件，保存引用。
            _runner = go.AddComponent<Runner>();
        }

        /// <summary>
        /// 同步加载场景。
        /// 
        /// 参数：
        /// - sceneName：要加载的场景名（需已加入 Build Settings）。
        /// </summary>
        public void Load(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        /// <summary>
        /// 重新加载当前激活场景。
        /// 
        /// 常见用途：
        /// - 死亡重开、失败重试、快速重置关卡。
        /// </summary>
        public void ReloadCurrent()
        {
            var scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.name);
        }

        /// <summary>
        /// 异步加载场景，并提供进度/完成回调。
        /// 
        /// 参数：
        /// - sceneName：要加载的场景名（需已加入 Build Settings）。
        /// - onProgress：进度回调，范围 0~1（可为 null）。
        /// - onDone：完成回调（可为 null）。
        /// </summary>
        public void LoadAsync(string sceneName, Action<float> onProgress = null, Action onDone = null)
        {
            // 关键步骤：通过 Runner 执行协程。
            _runner.StartCoroutine(CoLoad(sceneName, onProgress, onDone));
        }

        /// <summary>
        /// 实际异步加载逻辑（协程）。
        /// 
        /// 参数：
        /// - sceneName：场景名。
        /// - onProgress：进度回调。
        /// - onDone：完成回调。
        /// </summary>
        private static IEnumerator CoLoad(string sceneName, Action<float> onProgress, Action onDone)
        {
            // 关键步骤 1：发起异步加载。
            var op = SceneManager.LoadSceneAsync(sceneName);
            if (op == null) yield break;

            // 关键步骤 2：轮询加载进度。
            // Unity 的 op.progress 在“允许激活场景”之前通常只到 0.9。
            while (!op.isDone)
            {
                var p = Mathf.Clamp01(op.progress / 0.9f);
                onProgress?.Invoke(p);
                yield return null;
            }

            // 关键步骤 3：确保最终回调 100%。
            onProgress?.Invoke(1f);
            onDone?.Invoke();
        }

        /// <summary>
        /// 隐藏的协程宿主组件。
        /// 
        /// 说明：
        /// - 不包含任何逻辑，只用于提供 StartCoroutine 能力。
        /// </summary>
        private sealed class Runner : MonoBehaviour { }
    }
}
