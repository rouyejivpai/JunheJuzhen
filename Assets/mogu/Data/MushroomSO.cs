using System.Collections;
using System.Collections.Generic;
using tools.runtime.gameplay.Buff;
using UnityEngine;  
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.Gameplay.Tilemap;
namespace Tools.Runtime.Gameplay
{
    [CreateAssetMenu(fileName = "MushroomData", menuName = "Mushroom")]
    public class MushroomSO:ScriptableObject
    {
        [Header("基本信息")]
        public string id; // 唯一标识符
        public string unitName;
        public string Aka;
        public UnitType type;
        [TextArea(3, 10)]
        public string description;
        public Sprite icon;
        // public GameObject prefab; // 单位的预制体
        [Header("表现与动画")] 
        public Sprite Sprite;
        public RuntimeAnimatorController animator;
        [Header("属性")] 
        public int maxHealth; // 最大生命值
        public float moveSpeed; // 移动速度
        public int attackRange; // 攻击范围
        public int attackDamage; // 攻击伤害
        public float maxStore;// 最大储存量
        public camp camp;
        [Header("经济")] 
        public int cost; 
        public float cd;
        [Header("种植交互")]
        public SparseGridIntMapRef Map;

        public bool needConfirm ;//是否需要二段放置来决定方向
        [Header("行为")] public List<ScriptableObject> Skills;// 技能列表
        public List<ScriptableObject> behaviors; // 行为列表
    }
}