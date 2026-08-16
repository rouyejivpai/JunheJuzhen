using Tools.Core;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.SceneFlow;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Scene
{
    public class WinScene:baseScene
    {
        SceneController sceneController;
        public override void OnEnter()
        {
            sceneController = Services.Get<SceneController>();
            //进入胜利界面
            sceneController.open("win");
            Services.Get<AudioManager>().play("Win");
        }

        public override void OnUpdate()
        {
            
        }

        public override void OnExit()
        {
            sceneController.close("win");
            Services.Get<TilemapWorld>().Clear();
        }
    }
}