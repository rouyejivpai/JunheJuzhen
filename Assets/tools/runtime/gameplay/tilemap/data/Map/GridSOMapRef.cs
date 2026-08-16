using System;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// Ref：资产或内联（二选一），值类型为 ScriptableObject 引用。
    /// </summary>
    [Serializable]
    public sealed class GridSoMapRef : GridMapRef<ScriptableObject, GridSoMap, GridSOMapData>
    {
    }
}
