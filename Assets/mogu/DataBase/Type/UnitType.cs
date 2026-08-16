using System.ComponentModel;



namespace tools.runtime.gameplay.Buff
{
    public enum UnitType
    {
        [Description("生产菇")]
        Production,
        Function
        
    }
    public static class UnitTypeService{
    public static string UnitType2String(UnitType type)
        {
            switch (type)
            {
                case UnitType.Production:
                    return "生产菇";
                case UnitType.Function:
                    return "功能菇";
                default:
                    return "未知";
            }
        }
    }
    
}