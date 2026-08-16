using System;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine;

namespace tools.runtime.gameplay.Buff
{
    [Serializable]
    public struct EnemyData
    {
        public string id;
        public MushroomSO So;
    }
    [CreateAssetMenu(fileName = "GridSOMap", menuName = "Tilemap/LevelEnemyMap")]
    public class LevelEnemyMapSO:GridMap<EnemyData>
    {
        
    }
}