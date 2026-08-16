using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 稀疏网格整数数据（坐标 -> int）。
    /// 
    /// Unity 不支持直接序列化 Dictionary，因此使用 List 作为序列化载体，运行时构建字典缓存。
    /// 该结构适合保存“矩阵式配置数据”，但仅存储被设置过的格子（稀疏）。
    /// </summary>
    [CreateAssetMenu(fileName = "SparseGridIntMap", menuName = "Tilemap/Sparse Grid Int Map")]
    public sealed class GridIntMap : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public GridVector pos;
            public int value;
        }

        [Header("Grid Size Hint (Editor Only)")]
        [Min(1)] public int widthHint = 8;
        [Min(1)] public int heightHint = 8;

        [Header("Default")]
        public int defaultValue = 0;

        [SerializeField] private List<Entry> entries = new List<Entry>();

        [NonSerialized] private Dictionary<GridVector, int> _cache;
        [NonSerialized] private bool _dirty = true;

        public IReadOnlyList<Entry> Entries => entries;

        private void OnEnable()
        {
            _dirty = true;
        }

        private void EnsureCache()
        {
            if (!_dirty && _cache != null) return;

            _cache = new Dictionary<GridVector, int>(entries.Count);
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                _cache[e.pos] = e.value;
            }

            _dirty = false;
        }

        /// <summary>
        /// 尝试获取指定坐标的值。
        /// 返回 true 表示该坐标有显式 entry；否则返回 false 并输出 defaultValue。
        /// </summary>
        public bool TryGet(GridVector pos, out int value)
        {
            EnsureCache();
            if (_cache != null && _cache.TryGetValue(pos, out value))
                return true;

            value = defaultValue;
            return false;
        }

        /// <summary>
        /// 获取指定坐标的值，若不存在 entry 则返回 defaultValue。
        /// </summary>
        public int GetOrDefault(GridVector pos)
        {
            EnsureCache();
            return _cache != null && _cache.TryGetValue(pos, out var v) ? v : defaultValue;
        }

        /// <summary>
        /// 设置指定坐标的值。
        /// 若该坐标已存在 entry，则覆盖；否则新增。
        /// </summary>
        public void Set(GridVector pos, int value)
        {
            EnsureCache();

            // 同值不写，减少脏标记
            if (_cache != null && _cache.TryGetValue(pos, out var existing) && existing == value)
                return;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].pos == pos)
                {
                    entries[i] = new Entry { pos = pos, value = value };
                    MarkDirty();
                    return;
                }
            }

            entries.Add(new Entry { pos = pos, value = value });
            MarkDirty();
        }

        /// <summary>
        /// 移除指定坐标的 entry。
        /// </summary>
        public bool Remove(GridVector pos)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].pos == pos)
                {
                    entries.RemoveAt(i);
                    MarkDirty();
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 清空所有 entries。
        /// </summary>
        public void Clear()
        {
            if (entries.Count == 0) return;
            entries.Clear();
            MarkDirty();
        }

        /// <summary>
        /// 遍历已显式配置的 entry。
        /// </summary>
        public IEnumerable<KeyValuePair<GridVector, int>> Enumerate()
        {
            EnsureCache();
            return _cache;
        }

        private void MarkDirty()
        {
            _dirty = true;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

#if UNITY_EDITOR
        /// <summary>
        /// Editor 专用：填充矩形区域。
        /// </summary>
        public void FillRect(int xMin, int yMin, int width, int height, int value, bool overwrite = true)
        {
            for (int y = yMin; y < yMin + height; y++)
            for (int x = xMin; x < xMin + width; x++)
            {
                var pos = new GridVector(x, y);

                if (!overwrite)
                {
                    EnsureCache();
                    if (_cache != null && _cache.ContainsKey(pos))
                        continue;
                }

                Set(pos, value);
            }
        }
#endif
    }
}
