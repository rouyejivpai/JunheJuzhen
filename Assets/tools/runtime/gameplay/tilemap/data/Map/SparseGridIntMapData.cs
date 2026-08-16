using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 可内联序列化的稀疏网格数据（坐标 -> int）。
    /// 
    /// 用途：当你不想创建独立的 ScriptableObject 资产，而希望在引用者（例如某个 SkillSO）上直接编辑矩阵配置。
    /// </summary>
    [Serializable]
    public sealed class SparseGridIntMapData
    {
        [Serializable]
        public struct Entry
        {
            public Vector2Int pos;
            public int value;
        }

        [Min(1)] public int widthHint = 8;
        [Min(1)] public int heightHint = 8;
        public int defaultValue = 0;

        [SerializeField] private List<Entry> entries = new List<Entry>();

        [NonSerialized] private Dictionary<GridVector, int> _cache;
        [NonSerialized] private bool _dirty = true;

        public IReadOnlyList<Entry> Entries => entries;

        public void MarkDirty() => _dirty = true;

        private void EnsureCache()
        {
            if (!_dirty && _cache != null) return;

            _cache = new Dictionary<GridVector, int>(entries.Count);
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                _cache[new GridVector(e.pos.x, e.pos.y)] = e.value;
            }

            _dirty = false;
        }

        public bool TryGet(GridVector pos, out int value)
        {
            EnsureCache();
            if (_cache != null && _cache.TryGetValue(pos, out value))
                return true;

            value = defaultValue;
            return false;
        }

        public int GetOrDefault(GridVector pos)
        {
            EnsureCache();
            return _cache != null && _cache.TryGetValue(pos, out var v) ? v : defaultValue;
        }

        public void Set(GridVector pos, int value)
        {
            EnsureCache();

            if (_cache != null && _cache.TryGetValue(pos, out var existing) && existing == value)
                return;

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].pos.x == pos.X && entries[i].pos.y == pos.Y)
                {
                    entries[i] = new Entry { pos = new Vector2Int(pos.X, pos.Y), value = value };
                    MarkDirty();
                    return;
                }
            }

            entries.Add(new Entry { pos = new Vector2Int(pos.X, pos.Y), value = value });
            MarkDirty();
        }

        public bool Remove(GridVector pos)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].pos.x == pos.X && entries[i].pos.y == pos.Y)
                {
                    entries.RemoveAt(i);
                    MarkDirty();
                    return true;
                }
            }

            return false;
        }

        public void Clear()
        {
            if (entries.Count == 0) return;
            entries.Clear();
            MarkDirty();
        }

#if UNITY_EDITOR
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
