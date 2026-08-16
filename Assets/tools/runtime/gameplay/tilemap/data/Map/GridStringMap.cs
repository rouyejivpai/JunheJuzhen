using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 示例：值为 ScriptableObject 引用的 GridMap。
    /// </summary>
    [CreateAssetMenu(fileName = "GridStringMap", menuName = "Tilemap/GridStringMap")]
    public sealed class GridStringMap : GridMap<ScriptableObject>
    {
    }
}

