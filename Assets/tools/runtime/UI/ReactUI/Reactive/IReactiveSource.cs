using System;

namespace Tools.Runtime.UI.ReactUI
{
    /// <summary>
    /// 轻量、无分配的响应式通知接口。
    /// 约定：当某个成员（字段/属性）值发生变化时，调用 NotifyChanged("memberName")。
    /// </summary>
    public interface IReactiveSource
    {
        event Action<string> Changed;
    }
}

