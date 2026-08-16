using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 示例：值为 ScriptableObject 引用的 GridMap。
    /// </summary>
    [CreateAssetMenu(fileName = "GridSOMap", menuName = "Tilemap/Grid SO Map")]
    public sealed class GridSOMap : GridMap<ScriptableObject>
    {
    }
}

