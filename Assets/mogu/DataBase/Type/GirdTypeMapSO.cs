using System;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine;

namespace tools.runtime.gameplay.Buff
{
    [Serializable]

    [CreateAssetMenu(fileName = "GirdTypeMapSO", menuName = "Tilemap/GirdTypeMapSO")]
    public class GirdTypeMapSO:GridMap<TypeEnum>
    {
        
    }
}