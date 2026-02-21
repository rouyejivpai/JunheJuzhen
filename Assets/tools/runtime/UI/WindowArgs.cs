namespace Tools.Runtime.UI
{
    /// <summary>
    /// 窗口打开参数基类。
    /// 
    /// 作用：
    /// - 为不同窗口传参提供一个统一入口。
    /// - 你可以继承它声明更具体的参数类型。
    /// 
    /// 用法：
    /// - var args = new PauseWindowArgs { ... };
    /// - windowService.Open<PauseWindow>(args);
    /// </summary>
    public abstract class WindowArgs { }
}

