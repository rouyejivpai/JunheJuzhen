using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 稀疏网格数据（坐标 -> T）的 ScriptableObject 资产版本。
    /// 
    /// 说明：Unity 不能直接序列化/创建开放泛型 ScriptableObject 资产菜单，
    /// 需要为每个具体 T 创建一个派生类，例如：
    /// - GridSOMap : GridMap&lt;ScriptableObject&gt;
    /// - GridFloatMap : GridMap&lt;float&gt;
    /// </summary>
    public abstract class GridMap<T> : GridMapBase
    {
        [Serializable]
        public struct Entry
        {
            public Vector2Int pos;
            public T value;
        }

        public T defaultValue;

        [SerializeField] private List<Entry> entries = new List<Entry>();

        [NonSerialized] private Dictionary<GridVector, T> _cache;
        [NonSerialized] private bool _dirty = true;

        public IReadOnlyList<Entry> Entries => entries;

        protected virtual void OnEnable()
        {
            _dirty = true;
        }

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

        public override void Clear()
        {
            if (entries.Count == 0) return;
            entries.Clear();
            MarkDirty();
        }

        private void MarkDirty()
        {
            _dirty = true;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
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
