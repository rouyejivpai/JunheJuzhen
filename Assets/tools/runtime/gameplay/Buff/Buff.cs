// 补齐 using，避免在使用 UnityEngine/System 类型时依赖全限定名，同时也能让 XML 文档解析更稳定
using System;
using UnityEngine;

namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// 给 BuffManager 使用的非泛型运行时视图（避免 dynamic/反射，IL2CPP 友好）。
    /// </summary>
    public interface IRuntimeBuff
    {
        string Id { get; }
        string StackKey { get; }
        BuffStackMode StackMode { get; }
        int MaxStacks { get; }
        int Stacks { get; set; }

        float DurationSeconds { get; }
        float RemainingSeconds { get; set; }
       public  bool HasDuration { get; }

        /// <summary>
        /// 该运行态 Buff 对应的静态配置（可为 null）。
        /// </summary>
        BuffSO SO { get; }

        bool IsVisible { get; }
    }

    /// <summary>
    /// Buff 基类：用于修改某个 Buffable<T> 的数值。
    ///
    /// 扩展：
    /// - 可选持续时间（DurationSeconds > 0 时由 BuffManager 自动倒计时并移除）
    /// - 可配置叠层（Stack 相关字段由 BuffManager 维护）
    /// </summary>
    public abstract class Buff<T> : IRuntimeBuff
    {
        public string Id { get; }
        public int Order = 0; // Buff 的优先级，数值越小优先级越高
        public object Source; // Buff 的来源，可以是技能、装备等
        public Buffable<T> Target; // Buff 作用的目标
        public BuffSO SO; // 可选的静态配置引用，便于 UI 读取图标/名称/描述等
        public bool IsVisible => SO != null ? SO.IsVisible : false; // 是否可见（影响 UI 展示），默认 false
        /// <summary>
        /// 持续时间（秒）。小于等于 0 表示永久（直到手动移除）。
        /// </summary>
        public float DurationSeconds { get; set; } = 0f;

        /// <summary>
        /// 叠层策略。
        /// </summary>
        public BuffStackMode StackMode { get; set; } = BuffStackMode.NoStack;

        /// <summary>
        /// 最大层数（仅在 StackMode=Stack 时生效）。
        /// </summary>
        public int MaxStacks { get; set; } = 1;

        /// <summary>
        /// 叠层分组键：相同 StackKey 的 Buff 视为同一类叠层。
        /// 默认使用 Id（意味着“同 id 叠层/刷新”）。
        /// </summary>
        public virtual string StackKey => Id;

        /// <summary>
        /// 当前层数（由 BuffManager 管理）。
        /// </summary>
        public int Stacks { get; internal set; } = 1;

        /// <summary>
        /// 剩余时间（秒）。仅当 DurationSeconds > 0 时有意义，由 BuffManager 管理。
        /// </summary>
        public float RemainingSeconds { get; internal set; }

        /// 是否具有持续时间（由 BuffManager 管理）。
        public bool HasDuration => DurationSeconds > 0f;

        protected Buff(string id) => Id = id;

        // 每个 Buff 必须实现 Modify 方法
        public abstract T Modify(T value);
        //从宿主身上主动找到对应buff对象的方法
        public virtual Buffable<T> FindTarget(GameObject context)
        {
            return Target;
        }
        // IRuntimeBuff bridge
        int IRuntimeBuff.Stacks { get => Stacks; set => Stacks = value; }
        float IRuntimeBuff.RemainingSeconds { get => RemainingSeconds; set => RemainingSeconds = value; }
        BuffSO IRuntimeBuff.SO => SO;
    }

    /// <summary>
    /// Buff 叠层模式。
    /// </summary>
    public enum BuffStackMode
    {
        /// <summary>
        /// 不叠层：同 StackKey 存在时，直接替换（并可刷新持续时间）。
        /// </summary>
        NoStack = 0,

        /// <summary>
        /// 刷新：同 StackKey 存在时不增加层数，只刷新持续时间（若有）。
        /// 等价于常见的“重复施加只刷新时间”。
        /// </summary>
        RefreshDuration = 1,

        /// <summary>
        /// 叠层：同 StackKey 存在时增加层数（至 MaxStacks），并刷新持续时间（若有）。
        /// </summary>
        Stack = 2
    }

    /// <summary>
    /// Buff 配置（ScriptableObject）：只承载静态信息，用于编辑与 UI 展示。
    /// 
    /// 设计目标：
    /// - 类似 SkillSO：用一个可资产化的数据对象描述 Buff
    /// - 运行时状态（RemainingSeconds/Stacks/Source/Target 等）仍由 Buff&lt;T&gt; 实例承载，避免 SO 共享状态污染
    /// 
    /// 注意：本文件不引用其它项目的 SkillSO；仅提供 Buff 侧同构抽象。
    /// </summary>
#if UNITY_5_3_OR_NEWER
    [UnityEngine.CreateAssetMenu(fileName = "BuffConfig", menuName = "Gameplay/BuffConfig")]
#endif
    public abstract class BuffSO : UnityEngine.ScriptableObject
    {
        /// <summary>Buff 唯一 id（建议唯一）。</summary>
        public string Id;

        /// <summary>展示名。</summary>
        public string Name;

        /// <summary>图标（可选）。</summary>
        public UnityEngine.Sprite Icon;
        public UnityEngine.Sprite Sprite;

        /// <summary>描述（可选）。</summary>
        [UnityEngine.TextArea]
        public string Description;

        /// <summary>结算优先级，数值越小越先结算。</summary>
        public int Order = 0;

        /// <summary>运行是是否可见（影响 UI 展示）。</summary>
        public bool IsVisible = true;
        /// <summary>
        /// 默认持续时间（秒）。小于等于 0 代表永久。
        /// 运行时 RemainingSeconds 会由 BuffManager 倒计时。
        /// </summary>
        public float DurationSeconds = 0f;

        /// <summary>叠层策略。</summary>
        public BuffStackMode StackMode = BuffStackMode.NoStack;

        /// <summary>最大层数（仅 StackMode=Stack 时生效）。</summary>
        public int MaxStacks = 1;

        /// <summary>
        /// 叠层分组键（可选）。为空时默认使用 Id。
        /// </summary>
        public string StackKey;

        /// <summary>
        /// 创建运行时 Buff 实例。
        /// 
        /// 约定：
        /// - 返回值必须是 Buff&lt;T&gt; 的某个实例（通常以具体子类或 RuntimeBuff&lt;T&gt; 承载 Modify 逻辑）。
        /// - Source/Target/Stacks/RemainingSeconds 等运行态字段由返回实例和 BuffManager 共同维护。
        /// </summary>
        public abstract IRuntimeBuff CreateRuntime(object source = null);

        /// <summary>
        /// 运行时应使用的叠层键（兼容：为空则使用 Id）。
        /// </summary>
        public string GetRuntimeStackKey()
        {
            if (!string.IsNullOrEmpty(StackKey)) return StackKey;
            return Id;
        }

        /// <summary>
        /// 将 BuffSO 的通用配置下发到运行时 Buff 实例。
        /// 派生类 CreateRuntime 一般只需要：new 具体 Buff，然后调用此方法即可。
        /// </summary>
        protected void ApplyCommonToRuntime<T>(Buff<T> runtime, object source = null)
        {
            if (runtime == null) throw new ArgumentNullException(nameof(runtime));

            // 绑定静态配置，便于 UI/调试读取
            runtime.SO = this;

            // 通用参数下发（不触碰运行态 RemainingSeconds/Stacks；由 BuffManager 初始化/维护）
            runtime.Order = Order;
            runtime.DurationSeconds = DurationSeconds;
            runtime.StackMode = StackMode;
            runtime.MaxStacks = MaxStacks;
            
            // 如果派生运行时 Buff 没显式设置 Source，就用传入的 source
            if (runtime.Source == null && source != null)
                runtime.Source = source;
        }

        /// <summary>
        /// 构建运行时 Buff 并自动下发通用配置的便捷方法。
        /// </summary>
        protected Buff<T> BuildRuntime<T>(Buff<T> runtime, object source = null)
        {
            ApplyCommonToRuntime(runtime, source);
            return runtime;
        }

        /// <summary>
        /// 获取运行时使用的 buff id。
        /// 约定：当未填写 Id 时回落到资产名，避免出现空 id 导致 BuffManager.Add 抛异常。
        /// </summary>
        protected string GetRuntimeId()
        {
            return string.IsNullOrEmpty(Id) ? name : Id;
        }

        /// <summary>
        /// CreateRuntime 的通用 source 校验/提取逻辑。
        /// </summary>
        protected TSource RequireSource<TSource>(object source, string paramName = "source") where TSource : class
        {
            if (source is TSource ok) return ok;
            throw new ArgumentException($"{GetType().Name}.CreateRuntime 需要 {paramName} 为 {typeof(TSource).Name}", paramName);
        }

        public virtual Type getType()
        {
            return null;
        }
    }




    /// <summary>
    /// 一个通用的运行时 Buff 实现：
    /// - 继承现有 Buff&lt;T&gt;，完全兼容 BuffManager/Buffable
    /// - 通过委托描述 Modify 逻辑，减少样板代码
    /// - 持有 BuffSO 引用，便于 UI 读取图标/名称/描述
    /// 
    /// 使用方式：
    /// - 在你的具体 BuffSO 子类里 new RuntimeBuff&lt;T&gt;(this, (value, stacks) =&gt; ... )
    /// - 或直接在代码里临时创建（不使用 SO）
    /// </summary>
    public sealed class RuntimeBuff<T> : Buff<T>
    {
        /// <summary>指向静态配置（可为 null）。</summary>
        public BuffSO Definition { get; }

        private readonly System.Func<T, int, T> _modify;

        public RuntimeBuff(string id, System.Func<T, int, T> modify)
            : base(id)
        {
            _modify = modify;
        }

        public RuntimeBuff(BuffSO definition, System.Func<T, int, T> modify, object source = null)
            : base(definition != null ? definition.Id : string.Empty)
        {
            Definition = definition;
            _modify = modify;

            // 从定义初始化“静态运行参数”，运行态（RemainingSeconds/Stacks）仍由 BuffManager 管理
            if (definition != null)
            {
                Order = definition.Order;
                DurationSeconds = definition.DurationSeconds;
                StackMode = definition.StackMode;
                MaxStacks = definition.MaxStacks;
            }

            Source = source;
        }

        public override string StackKey
        {
            get
            {
                if (Definition == null) return base.StackKey;
                return Definition.GetRuntimeStackKey();
            }
        }

        public override T Modify(T value)
        {
            if (_modify == null) return value;
            return _modify.Invoke(value, Stacks);
        }
        
       
    }
}