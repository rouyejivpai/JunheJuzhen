namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// 约定：实现该接口的对象具备一个可用的 BuffManager。
    /// 
    /// 用途：
    /// - 让施加 Buff 的代码只依赖接口（低侵入、可替换）。
    /// - 统一从单位/实体上获取 BuffManager。
    /// </summary>
    public interface IBuffTarget
    {
        BuffManager BuffManager { get; }
    }
}

