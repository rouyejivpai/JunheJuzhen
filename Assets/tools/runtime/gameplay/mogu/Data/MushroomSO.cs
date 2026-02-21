using System.Collections;
using System.Collections.Generic;   
using UnityEngine;  

namespace Tools.Runtime.Gameplay
{
    [CreateAssetMenu(fileName = "MushroomData", menuName = "Mushroom")]
    public class MushroomSO:ScriptableObject
    {
        [Header("基本信息")]
        public string unitName;
        public Sprite icon;
        public GameObject prefab; // 单位的预制体
        [Header("属性")] 
        public int maxHealth; // 最大生命值
        public float moveSpeed; // 移动速度
        public int attackRange; // 攻击范围
        public int attackDamage; // 攻击伤害
        [Header("经济")] 
        public int cost; 
        public float buildTime;
        [Header("行为")] public List<ScriptableObject> Skills;// 技能列表
        public List<ScriptableObject> behaviors; // 行为列表
    }
}