using System;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// GridMap 的“引用或内联”包装（asset 或 inline 二选一）。
    /// 
    /// Unity 对开放泛型序列化支持较弱，建议对常用 T 定义非泛型派生类（例如 GridSOMapRef）。
    /// </summary>
    [Serializable]
    public abstract class GridMapRef<T, TAsset, TInline>
        where TAsset : GridMap<T>
        where TInline : GridMapData<T>, new()
    {
        public TAsset asset;
        public TInline inline = new TInline();

        public bool HasAsset => asset != null;

        public T GetOrDefault(GridVector pos)
        {
            if (asset != null) return asset.GetOrDefault(pos);
            return inline != null ? inline.GetOrDefault(pos) : default;
        }

        public bool TryGet(GridVector pos, out T value)
        {
            if (asset != null) return asset.TryGet(pos, out value);
            if (inline != null) return inline.TryGet(pos, out value);
            value = default;
            return false;
        }
    }
}
