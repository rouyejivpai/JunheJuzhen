using System;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 既支持引用 ScriptableObject 资产，也支持内联数据编辑的包装类型。
    /// 
    /// 规则：
    /// - 如果 Asset 不为空：读取 Asset
    /// - 否则读取 Inline
    /// </summary>
    [Serializable]
    public sealed class SparseGridIntMapRef
    {
        public GridIntMap asset;
        public SparseGridIntMapData inline = new SparseGridIntMapData();

        public bool HasAsset => asset != null;

        public int GetOrDefault(GridVector pos)
        {
            if (asset != null) return asset.GetOrDefault(pos);
            return inline != null ? inline.GetOrDefault(pos) : 0;
        }

        public bool TryGet(GridVector pos, out int value)
        {
            if (asset != null) return asset.TryGet(pos, out value);
            if (inline != null) return inline.TryGet(pos, out value);
            value = 0;
            return false;
        }
    }
}

