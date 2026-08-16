using System;

namespace Tools.Runtime.UI.ReactUI
{
    /// <summary>
    /// 将 UIController 上的方法标记为对某个 key 的“响应式回调”。
    /// 当对应 key 的数据更新时，PropertyBinder 会调用该方法。
    /// 
    /// 支持的方法签名：
    /// - void Method()
    /// - void Method(T value)  (value 为数据源该 key 对应成员的值，会尝试做类型转换)
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class BindAttribute : Attribute
    {
        public string Key { get; }
        public BindAttribute(string key) { Key = key; }
    }
}
