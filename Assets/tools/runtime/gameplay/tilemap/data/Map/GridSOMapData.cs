using System;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 内联版：值为 ScriptableObject 引用。
    /// </summary>
    [Serializable]
    public sealed class GridSOMapData : GridMapData<ScriptableObject>
    {
    }
}

