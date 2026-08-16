using System;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// GridMap 的非泛型基类：用于在 Unity 序列化/Inspector 中使用。
    /// 
    /// 说明：Unity 不支持直接序列化开放泛型 ScriptableObject（GridMap&lt;T&gt;），
    /// 因此采用“泛型逻辑 + 具体类型派生类”的方式。
    /// </summary>
    public abstract class GridMapBase : ScriptableObject
    {
        [Header("Grid Size Hint (Editor Only)")]
        [Min(1)] public int widthHint = 8;
        [Min(1)] public int heightHint = 8;

        /// <summary>清空所有 entries。</summary>
        public abstract void Clear();
    }
}

