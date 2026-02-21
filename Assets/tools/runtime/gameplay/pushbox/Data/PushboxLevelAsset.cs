using UnityEngine;

namespace Tools.Runtime.Gameplay.Pushbox.Data
{
    /// <summary>
    /// 推箱子关卡数据（ASCII）。
    /// 
    /// 字符约定（Sokoban 常用）：
    /// # Wall
    /// ' ' Floor
    /// . Goal
    /// @ Player
    /// + Player on Goal
    /// $ Box
    /// * Box on Goal
    /// </summary>
    [CreateAssetMenu(menuName = "Tools/Gameplay/Pushbox/Level", fileName = "PushboxLevel")]
    public sealed class PushboxLevelAsset : ScriptableObject
    {
        [TextArea(5, 30)]
        public string ascii;
    }
}

