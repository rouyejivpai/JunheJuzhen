namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// Buff 业务 id（推荐作为跨系统的唯一标识）。
    /// 
    /// 用法：
    /// - 在 BuffServiceDatabase 里配置 BuffId -> BuffSO 的映射。
    /// - 运行时通过 BuffService.CreateRuntime(BuffId.xxx, source) 获取运行态 Buff。
    /// </summary>
    public enum BuffId
    {
        None = 0,

        Inspire = 10,
        Sleep = 20,

        FloatBuff = 30,

        DamageReduce = 40,
        
        Cold = 50,
        
        Spread = 60,
        
        Cry = 70,
        
        
    }
}
