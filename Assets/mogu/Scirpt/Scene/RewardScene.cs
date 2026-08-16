using Tools.Core;
using Tools.Runtime.SceneFlow;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Scene
{
    public class RewardScene:baseScene
    {
        SceneController sceneController;
        public override void OnEnter()
        {
            var choosePanel = Services.Get<GameSceneManager>().choosePanel;
            
            sceneController = Services.Get<SceneController>();
            //进入胜利界面
            sceneController.open("Reward");
            choosePanel.GetComponent<ChoosePanel>().Init();
        }

        public override void OnUpdate()
        {
            
        }

        public override void OnExit()
        {
            Services.Get<GameSceneManager>().choosePanel.GetComponent<ChoosePanel>().close();

                sceneController.close("Reward");
        }
    }
}