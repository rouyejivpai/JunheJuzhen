using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine;

namespace tools.runtime.gameplay.Buff
{
    
    [CreateAssetMenu(fileName = " LevelConfigSO", menuName = " LevelConfigSO")]
    public class LevelConfigSO : ScriptableObject
    {
        public MapConfig MapConfig;
        //敌人
        public LevelEnemyMapSO enemyMapSo;
        //关卡地形
        public GirdTypeMapSO girdTypeMapSo;
        
    }
}