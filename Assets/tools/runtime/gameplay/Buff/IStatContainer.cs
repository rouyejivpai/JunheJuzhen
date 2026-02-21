using System.Collections.Generic;

namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// 通用数值属性容器。用 string 作为 key（例如 "MoveSpeed"/"Attack"），
    /// 让 Buff 系统不绑定任何具体的 UnitStats 字段。
    /// </summary>
    public interface IStatContainer
    {
        bool TryGetBaseValue(string statId, out float value);
        void SetValue(string statId, float value);

        /// <summary>
        /// 可选：枚举 base stats 的 key。用于 Recalculate 全量重算。
        /// </summary>
        IEnumerable<string> EnumerateStatIds();
    }
}

