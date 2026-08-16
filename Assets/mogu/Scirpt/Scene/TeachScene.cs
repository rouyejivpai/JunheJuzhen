using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.SceneFlow;

namespace Tools.Runtime.Gameplay.Scene
{
    public class TeschScene:baseScene
    {
        public override void OnEnter()
        {
           var teach= Services.Get<TeachManager>();
           teach.Init();
        }

        public override void OnUpdate()
        {
            
        }

        public override void OnExit()
        {
            Services.Get<SceneController>().close("teach");
            Services.Get<TilemapWorld>().Clear();
        }
    }
}