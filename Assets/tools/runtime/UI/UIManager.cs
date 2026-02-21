using System;
using Tools.Core;
using UnityEngine;

namespace Tools.Runtime.UI
{
    using UnityEngine;
    using System.Collections.Generic;

    public class UIManager : MonoBehaviour
    {
        [Header("注册的UI预制体")]
        public List<GameObject> uiPrefabs; // 可在 Inspector 中拖拽预制体

        [Header("UI根节点")]
        public Transform uiRoot; // 通常是 Canvas 下的一个容器

        private Dictionary<string, GameObject> prefabDict = new Dictionary<string, GameObject>();

        private void Awake()
        {
            Services.Register(this);

            // 初始化字典，方便通过名字查找预制体
            foreach (var prefab in uiPrefabs)
            {
                if (prefab != null)
                    prefabDict[prefab.name] = prefab;
            }
        }

        /// <summary>
        /// 生成一个 UI 实例
        /// </summary>
        public T CreateUI<T>(string prefabName) where T : Component
        {
            if (!prefabDict.TryGetValue(prefabName, out var prefab))
            {
                Debug.LogError($"UIManager: 未找到预制体 {prefabName}");
                return null;
            }

            var instance = Instantiate(prefab, uiRoot);
            return instance.GetComponent<T>();
        }

        /// <summary>
        /// 销毁一个 UI 实例
        /// </summary>
        public void DestroyUI(GameObject uiInstance)
        {
            if (uiInstance != null)
                Destroy(uiInstance);
        }
    }

}