using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Tools.Core;
using Tools.Runtime.Gameplay.Scene;
using UnityEngine;

namespace Tools.Runtime.SceneFlow
{
    public enum sceneType
    {
        Main,
        Independent,
    }
   public  interface Iscene
    {
        void OnEnter();
        void OnStart();
        void OnUpdate();
        void OnExit();
    }

    public abstract class baseScene : Iscene
    {
        public abstract void OnEnter();
        public virtual void OnStart()
        {
            
        }
        public abstract void OnUpdate();

        public abstract void OnExit();
    }
    [Serializable]
    public struct SceneInfo
    {
        public string name;//场景名字
        public sceneType sceneType;
        
        public GameObject sceneroot;//场景根节点
    } 
    public class SceneController:MonoBehaviour
    {
        [SerializeField]
        public List<SceneInfo> Scenemap=new List<SceneInfo>();
        public Dictionary<string, SceneInfo> SceneMap = new Dictionary<string, SceneInfo>();
        public baseScene LastScene ;
        public baseScene currentScene;
        //过场动画
        public GameObject CutScene;
        private Animator animator;
        
        private void Awake()
        {
            //注册自己
            Services.Register(this);

            //建立字典
            foreach (var sceneInfo in Scenemap)
            {
               
                if (!SceneMap.ContainsKey(sceneInfo.name))
                {
                    SceneMap.Add(sceneInfo.name, sceneInfo);
                }
            }
        }

        private void Start()
        {
            Switchto(new MainScene());
            animator = CutScene.GetComponent<Animator>();
        }

        //场景切换方法
        public void Switchto(string sceneName)
        {
            foreach (var Scene in SceneMap)
            {
                Scene.Value.sceneroot.SetActive(Scene.Value.name == sceneName);
            }
            
                
        }

        //场景切换方法
        public async void Switchto(baseScene scene,bool playCutScene = false)
        {
            if (playCutScene)
            {
                await switchto(scene);
                return;
            }
            currentScene?.OnExit();
            LastScene = currentScene;
            currentScene = scene;
            currentScene?.OnEnter();
            
            //Debug.Log(currentScene);
        }

        
        private async Task switchto(baseScene scene)
        {
            
            
            animator.SetTrigger("in");
            await Task.Delay(1000); 
            currentScene?.OnExit();
            LastScene = currentScene;
            currentScene = scene;
            currentScene?.OnEnter();
            
                animator.SetTrigger("out");
                await Task.Delay(1000); 
            currentScene.OnStart();
        }
        public void Back()
        {
            Switchto(LastScene);
        }
        
        public void open(string sceneName)
        {
            if (!SceneMap.ContainsKey(sceneName))
            {
                Debug.LogError("场景不存在，请检查场景名字是否正确");
                return;
            }
            SceneMap[sceneName].sceneroot.SetActive(true);
        }

        public void close(string sceneName)
        {
            if (!SceneMap.ContainsKey(sceneName))
            {
                Debug.LogError("场景不存在，请检查场景名字是否正确");
                return;
            }
            SceneMap[sceneName].sceneroot.SetActive(false);
        }
        
    }
}