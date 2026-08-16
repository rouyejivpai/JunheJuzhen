using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.SceneFlow;

namespace Tools.Runtime.Gameplay.Scene
{
    public class TeachScene:baseScene
    {
        public override void OnEnter()
        {
            Services.Get<LevelManager>().countdownText.gameObject.SetActive(false);
            Services.Get<SceneController>().open("battleScene");
           var teach= Services.Get<TeachManager>();
           teach.Init();
           Services.Get<AudioManager>().play("fight0");
           
        }

        public override void OnUpdate()
        {
            
        }

        public override void OnExit()
        {
            Services.Get<SceneController>().close("teach");
            Services.Get<TilemapWorld>().Clear();
            //Services.Get<LevelManager>().countdownText.gameObject.SetActive(true);
        }
    }
}