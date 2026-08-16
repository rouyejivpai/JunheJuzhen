using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 可内联序列化的稀疏网格数据（坐标 -> T）。
    /// 
    /// 说明：使用 Vector2Int 存坐标，避免 readonly struct 在 Inspector 下不可写的问题。
    /// </summary>
    [Serializable]
    public class GridMapData<T>
    {
        [Serializable]
        public struct Entry
        {
            public Vector2Int pos;
            public T value;
        }

        [Min(1)] public int widthHint = 8;
        [Min(1)] public int heightHint = 8;

        public T defaultValue;

        [SerializeField] protected List<Entry> entries = new List<Entry>();

        [NonSerialized] private Dictionary<GridVector, T> _cache;
        [NonSerialized] private bool _dirty = true;

        public IReadOnlyList<Entry> Entries => entries;

        public void MarkDirty() => _dirty = true;

        private void EnsureCache()
        {
            if (!_dirty && _cache != null) return;

            _cache = new Dictionary<GridVector, T>(entries.Count);
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                _cache[new GridVector(e.pos.x, e.pos.y)] = e.value;
            }

            _dirty = false;
        }

        public bool TryGet(GridVector pos, out T value)
        {
            EnsureCache();
            if (_cache != null && _cache.TryGetValue(pos, out value))
                return true;

            value = defaultValue;
            return false;
        }

        public T GetOrDefault(GridVector pos)
        {
            EnsureCache();
            return _cache != null && _cache.TryGetValue(pos, out var v) ? v : defaultValue;
        }

        public void Set(GridVector pos, T value)
        {
            EnsureCache();

            if (_cache != null && _cache.TryGetValue(pos, out var existing) && EqualityComparer<T>.Default.Equals(existing, value))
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
        public void FillRect(int xMin, int yMin, int width, int height, T value, bool overwrite = true)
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

