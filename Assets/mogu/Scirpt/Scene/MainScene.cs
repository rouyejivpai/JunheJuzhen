using Tools.Core;
using Tools.Runtime.SceneFlow;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Scene
{
    

	public class MainScene:baseScene
    {
        public MainScene()
        {
            
        }

        public override void OnEnter()
        {
           Services.Get<SceneController>().Switchto("MainMenu");
           Services.Get<AudioManager>().play("Main");
        }

        public override void OnUpdate()
        {
            
        }

        public override void OnExit()
        {
            Services.Get<SceneController>().close("MainMenu");
        }
    }
}