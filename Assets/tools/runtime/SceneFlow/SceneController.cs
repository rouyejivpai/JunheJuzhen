using System;
using System.Collections.Generic;
using Tools.Core;
using UnityEngine;

namespace Tools.Runtime.SceneFlow
{
    [Serializable]
    public struct SceneInfo
    {
        public string name;//场景名字
        public GameObject sceneroot;//场景根节点
    } 
    public class SceneController:MonoBehaviour
    {
        [SerializeField]
        public List<SceneInfo> Scenemap=new List<SceneInfo>();
        private void Awake()
        {
            //注册自己
            Services.Register(gameObject);
        }

        public void Switchto(string sceneName)
        {
            foreach (var sceneInfo in Scenemap)
            {
                //遍历场景，只启用目标场景
                sceneInfo.sceneroot.SetActive(sceneInfo.name == sceneName);
            }
        }
    }
}