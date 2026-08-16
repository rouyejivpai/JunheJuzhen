using Tools.Core;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.SceneFlow;

namespace Tools.Runtime.Gameplay.Scene
{
    public class LoseScene:baseScene
    {
        public override void OnEnter()
        {
            Services.Get<AudioManager>().play("Lose");
        }

        public override void OnUpdate()
        {
        
        }

        public override void OnExit()
        {
            Services.Get<TilemapWorld>().Clear();
        }
    }
}