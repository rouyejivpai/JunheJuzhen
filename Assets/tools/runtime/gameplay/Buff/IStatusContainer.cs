namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// 通用状态容器：用字符串 key 表示状态（例如 "Stun"/"Silence"/"Root"）。
    /// Buff 系统只负责计数/开启关闭，不负责具体表现。
    /// </summary>
    public interface IStatusContainer
    {
        void Add(string statusId);
        void Remove(string statusId);
        bool Has(string statusId);
    }
}

