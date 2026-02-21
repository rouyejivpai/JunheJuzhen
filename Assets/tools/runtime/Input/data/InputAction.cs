namespace Tools.Runtime.Inputing.Rebinding
{
    /// <summary>
    /// 历史遗留的占位类型。
    /// 
    /// 说明：
    /// - 早期曾计划做一套“可组合的 InputAction 对象模型”，但在 GameJam 极简化后改为：
    ///   1) 用 <see cref="InputActionId"/> 表达语义动作；
    ///   2) 用 <see cref="InputBindingsProfile"/>（+ ScriptableObject 资产）维护默认按键绑定；
    ///   3) 用 <see cref="RebindableInputService"/> / <see cref="IInputService"/> 在运行时输出语义输入。
    /// 
    /// 因此这个接口目前不参与运行逻辑，仅保留以避免破坏旧分支的引用。
    /// 如果你的项目没有用到它，可以安全删除。
    /// </summary>
    [System.Obsolete("Unused placeholder. Use InputActionId + InputBindingsProfile instead.")]
    public interface InputAction
    {
    }
}