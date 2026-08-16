using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.SceneFlow;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Scene
{
    

    public class LevelScene:baseScene
    {
        public LevelScene()
        {
        }

        public  override  void OnEnter()
        {
            Services.Get<AudioManager>().play("Level");
            var PLAYING = Services.Get<RuntimeData>().PLAYING;
            if (!PLAYING)
            {
                Services.Get<RuntimeData>().Init();
                Services.Get<RuntimeData>().PLAYING = true;
            }
            else
            {
                Services.Get<RuntimeData>().load();
            }
            //获取当前关卡数据
            var l = Services.Get<RuntimeData>().level;
            if (l==0)
            {
                
                //直接进入教学关
               Services.Get<SceneController>().Switchto(new TeachScene());
               // var levelConfig = Services.Get<LevelManager>().TestlevelConfig;
               // Services.Get<SceneController>().Switchto(new fightScene(levelConfig));
                return;
                
            }
            
            Debug.Log("进入选关");
            //进入关卡界面
            Services.Get<SceneController>().Switchto("LevelPanel");
            Services.Get<LevelManager>().UpateLevelUI();
            
        }

        public override  void OnUpdate()
        {
           
        }

        public override void OnExit()
        {
            
        }
    }
}