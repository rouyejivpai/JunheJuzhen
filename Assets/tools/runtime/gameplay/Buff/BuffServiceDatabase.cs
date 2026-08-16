using System;
using System.Collections.Generic;
using UnityEngine;

namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// BuffId -> BuffSO 映射表（可配置资产）。
    /// 
    /// 推荐：项目中只维护 1 份该资产（或按玩法拆分多份），并在运行时注入给 BuffService。
    /// </summary>
    [CreateAssetMenu(fileName = "BuffServiceDatabase", menuName = "Buff/BuffServiceDatabase")]
    public sealed class BuffServiceDatabase : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public BuffId id;
            public BuffSO so;
        }

        [SerializeField]
        private List<Entry> entries = new();

        private Dictionary<BuffId, BuffSO> _cache;

        public IReadOnlyList<Entry> Entries => entries;

        public void RebuildCache()
        {
            _cache = new Dictionary<BuffId, BuffSO>();
            if (entries == null) return;

            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                if (e == null) continue;
                if (e.id == BuffId.None) continue;
                if (e.so == null) continue;

                _cache[e.id] = e.so;
            }
        }

        public bool TryGet(BuffId id, out BuffSO so)
        {
            so = null;
            if (_cache == null) RebuildCache();
            return _cache != null && _cache.TryGetValue(id, out so) && so != null;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // 编辑器下保持缓存一致（运行时不依赖）
            _cache = null;
        }
#endif
    }
}
