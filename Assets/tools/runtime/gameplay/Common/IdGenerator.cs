using System;
using System.Collections.Generic;
using System.Threading;

namespace Tools.Runtime.Gameplay.Common
{
    /// <summary>
    /// 通用 ID 生成器。
    /// 
    /// 能力：
    /// - NextId(): 本次运行(Play Session)内唯一递增 int。
    /// - NewGuidString(): 全局唯一 string（可用于跨场景/存档）。
    /// - GetUniqueId(key): 维护 key->计数 的字典，为输入 key 自动追加后缀得到唯一字符串 id。
    ///   例如 key="enemy" => "enemy_1", "enemy_2" ...
    /// </summary>
    public static class IdGenerator
    {
        private static int _counter;

        // key -> counter
        private static readonly Dictionary<string, int> _keyCounters = new Dictionary<string, int>(StringComparer.Ordinal);
        private static readonly object _lock = new object();

        /// <summary>
        /// 获取一个本次运行内唯一的递增整数 ID（从 1 开始）。
        /// </summary>
        public static int NextId() => Interlocked.Increment(ref _counter);

        /// <summary>
        /// 生成一个新的 GUID 字符串（32 位 N 格式，不含横杠）。
        /// </summary>
        public static string NewGuidString() => Guid.NewGuid().ToString("N");

        /// <summary>
        /// 为给定 key 生成一个唯一字符串 id：在 key 后面追加递增后缀。
        /// 例如：key="unit" => "unit_1"。
        /// 
        /// 说明：
        /// - 若 key 为空/空白，使用 "id" 作为默认 key。
        /// - 线程安全。
        /// </summary>
        public static string GetUniqueId(string key, string separator = "_")
        {
            if (string.IsNullOrWhiteSpace(key))
                key = "id";

            // separator 允许外部传入自定义，但空值时给默认
            if (separator == null)
                separator = "_";

            int next;
            lock (_lock)
            {
                _keyCounters.TryGetValue(key, out var current);
                next = current + 1;
                _keyCounters[key] = next;
            }

            return string.Concat(key, separator, next.ToString());
        }

        /// <summary>
        /// 重置计数器（一般仅用于测试）。
        /// </summary>
        public static void ResetForTests(int value = 0)
        {
            _counter = value;
            lock (_lock)
            {
                _keyCounters.Clear();
            }
        }
    }
}
