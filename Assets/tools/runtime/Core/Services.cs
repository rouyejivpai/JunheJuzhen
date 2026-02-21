using System;
using System.Collections.Generic;

namespace Tools.Core
{
    /// <summary>
    /// 全局服务注册表（Service Locator，极简版）。
    /// 
    /// 设计目标：
    /// - GameJam 友好：不引入复杂依赖注入框架，避免配置成本。
    /// - 统一入口：所有“全局/跨场景”功能都可以在这里注册并获取（事件总线、场景切换、存档、音频、UI...）。
    /// - 可复制：把 Assets/tools 整个拷贝到新项目，只要在首场景放一个 ToolsRoot，就能跑起来。
    /// 
    /// 它解决的问题：
    /// 1) 你不需要在 Inspector 里到处拖引用（UI 引用 Audio、Gameplay 引用 UI...），减少耦合。
    /// 2) 你不需要在每个场景都放一堆 Manager 物体，也不需要担心初始化顺序。
    /// 
    /// 使用方式：
    /// - 初始化：由 <see cref="ToolsRoot"/> 在 Awake 中调用 <see cref="Initialize"/>。
    /// - 注册：Services.Register(new XxxService());
    /// - 获取：var bus = Services.Get&lt;EventBus&gt;();
    /// - 可选获取：Services.TryGet&lt;DebugService&gt;(out var dbg);
    /// 
    /// 注意事项：
    /// - 这是“全局单例容器”，不要把关卡内/临时对象也塞进来，否则会让生命周期混乱。
    /// - Register 同类型会覆盖旧实例：这在 GameJam 调试时很方便，但正式使用要谨慎。
    /// - 服务建议写成“纯 C# 类”，减少对 Unity 生命周期的依赖；
    ///   如果确实需要协程/Update，可以像 SceneLoader 那样内部创建一个隐藏 Runner。
    /// </summary>
    public static class Services
    {
        /// <summary>
        /// 服务实例表。
        /// 
        /// 含义：
        /// - Key：服务类型（typeof(T)）。
        /// - Value：服务实例（object 形式存储，取出时再转回具体类型）。
        /// </summary>
        private static readonly Dictionary<Type, object> Map = new Dictionary<Type, object>();

        /// <summary>
        /// 是否已执行过 <see cref="Initialize"/>。
        /// 
        /// 含义：
        /// - 防止重复注册导致的状态覆盖/重复创建（例如 SceneLoader 会创建隐藏 Runner）。
        /// </summary>
        private static bool s_initialized;

        /// <summary>
        /// 扩展点：当 <see cref="Initialize"/> 完成内置服务注册后触发。
        /// 
        /// 目的：
        /// - 让你的游戏侧代码（或可选模块）在“不修改 Services.cs 源码”的前提下，也能追加注册自己的服务。
        /// 
        /// 用法示例：
        /// - 在你的 Boot 脚本里：Services.AfterInitialize += () => Services.Register(new AudioService(...));
        /// 
        /// 注意：
        /// - 该回调只会在第一次 Initialize 时触发一次。
        /// - 这里不要写重逻辑；建议只做 Register/注册工厂。
        /// </summary>
        public static event Action AfterInitialize;

        /// <summary>
        /// 可选：服务工厂表（用于 Lazy 初始化）。
        /// 
        /// 含义：
        /// - Key：服务类型。
        /// - Value：创建该服务的方法。
        /// 
        /// 为什么需要它：
        /// - 不是所有服务都能 new()；很多服务需要配置/资源引用/依赖别的服务。
        /// - 工厂注册能把“怎么创建”集中化，避免散落在业务代码里。
        /// </summary>
        private static readonly Dictionary<Type, Func<object>> Factories = new Dictionary<Type, Func<object>>();

        /// <summary>
        /// 初始化并注册工具包内置服务。
        /// 
        /// 功能：
        /// - 只执行一次（重复调用会直接返回）。
        /// - 将工具包“默认就需要”的服务注册进容器。
        /// 
        /// 何时调用：
        /// - 默认由 ToolsRoot.Awake() 调用。
        /// 
        /// 扩展方式：
        /// - 方式 A：在此处追加 Register(new YourService())，让它成为内置服务。
        /// - 方式 B：在游戏启动后（比如某个 Boot 脚本）手动 Register 你自己的服务。
        /// </summary>
        public static void Initialize()
        {
            // 关键步骤 1：避免重复初始化。
            if (s_initialized) return;
            s_initialized = true;

            // 关键步骤 2：注册内置服务（当前 MVP：事件总线 + 场景切换）。
            Register(new Tools.Eventing.EventBus());
            Register(new Tools.Runtime.SceneFlow.SceneLoader());

            // 关键步骤 3：触发扩展注册点（外部可在这里追加注册自己的服务）。
            AfterInitialize?.Invoke();
        }

        /// <summary>
        /// 注册一个服务实例。
        /// 
        /// 功能：
        /// - 将 instance 绑定到类型 T。
        /// - 如果同类型已存在，会被覆盖。
        /// 
        /// 参数：
        /// - instance：要注册的服务实例（不能为 null）。
        /// 
        /// 异常：
        /// - <see cref="ArgumentNullException"/>：instance 为 null。
        /// </summary>
        public static void Register<T>(T instance) where T : class
        {
            // 关键步骤：以 typeof(T) 为 Key 存入字典。
            Map[typeof(T)] = instance ?? throw new ArgumentNullException(nameof(instance));
        }

        /// <summary>
        /// 注册一个服务的“创建方式”（工厂）。
        /// 
        /// 功能：
        /// - 用于后续调用 <see cref="GetOrCreate{T}"/> 时，如果服务尚未注册，则按该工厂创建并自动注册。
        /// 
        /// 参数：
        /// - factory：创建 T 的方法；不能为 null。
        /// </summary>
        public static void RegisterFactory<T>(Func<T> factory) where T : class
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));
            Factories[typeof(T)] = () => factory();
        }

        /// <summary>
        /// 获取服务实例（若不存在则抛异常）。
        /// 
        /// 适用场景：
        /// - 这是“必须存在”的服务（例如 EventBus / Save / Audio）。
        /// - 让问题尽早暴露：如果忘了注册，直接 Fail Fast。
        /// </summary>
        public static T Get<T>() where T : class
        {
            // 关键步骤：尝试从字典中取出并转型。
            if (Map.TryGetValue(typeof(T), out var obj))
            {
                return (T)obj;
            }

            throw new InvalidOperationException(
                $"服务未注册: {typeof(T).FullName}. " +
                $"Make sure ToolsRoot exists in the first scene and Services.Initialize() has been called, " +
                $"or register it via Services.Register()/RegisterFactory(), or use Services.GetOrCreate*().");
        }

        /// <summary>
        /// 获取服务；若不存在则尝试“按工厂创建并自动注册”。
        /// 
        /// 创建规则：
        /// 1) 已注册：直接返回。
        /// 2) 注册了工厂：调用工厂创建，Register 后返回。
        /// 3) 都没有：抛异常。
        /// </summary>
        public static T GetOrCreate<T>() where T : class
        {
            //如果已有则直接返回
            if (Map.TryGetValue(typeof(T), out var existing))
            {
                return (T)existing;
            }
            //否则检查有无可用工厂方法创建并注册
            if (Factories.TryGetValue(typeof(T), out var factory))
            {
                var created = (T)factory();
                Register(created);
                return created;
            }

            throw new InvalidOperationException(
                $"服务未注册且没有工厂方法: {typeof(T).FullName}. " +
                $"Call Services.RegisterFactory<T>(() => ...) first, or register an instance via Services.Register().");
        }

        /// <summary>
        /// 获取服务；若不存在则通过 new() 自动创建并注册，然后返回。
        /// 
        /// 约束：
        /// - 仅适用于有 public 无参构造函数的纯 C# 服务。
        /// </summary>
        public static T GetOrCreateNew<T>() where T : class, new()
        {
            if (Map.TryGetValue(typeof(T), out var existing))
            {
                return (T)existing;
            }

            var created = new T();
            Register(created);
            return created;
        }

        /// <summary>
        /// 查询某个服务是否已注册。
        /// 
        /// 用法：
        /// - if (Services.IsRegistered&lt;EventBus&gt;()) { ... }
        /// </summary>
        public static bool IsRegistered<T>() where T : class
        {
            return Map.ContainsKey(typeof(T));
        }

        /// <summary>
        /// 尝试获取服务。
        /// 
        /// 返回：
        /// - true：获取成功。
        /// - false：未注册。
        /// 
        /// 参数：
        /// - service：输出的服务实例；失败时为 null。
        /// </summary>
        public static bool TryGet<T>(out T service) where T : class
        {
            if (Map.TryGetValue(typeof(T), out var obj))
            {
                service = (T)obj;
                return true;
            }

            service = null;
            return false;
        }

        /// <summary>
        /// 仅用于测试或 PlayMode 试验：清空所有已注册服务。
        /// 
        /// 功能：
        /// - 清空服务表，并允许下次重新 Initialize。
        /// 
        /// 注意：
        /// - 不建议在正式游戏逻辑中调用，否则会让全局状态瞬间失效。
        /// </summary>
        public static void ResetForTestsOnly()
        {
            // 关键步骤：还原到“未初始化”的干净状态。
            Map.Clear();
            Factories.Clear();
            AfterInitialize = null;
            s_initialized = false;
        }
    }
}