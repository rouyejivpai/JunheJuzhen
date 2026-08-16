using Tools.Core;
using Tools.Runtime.SceneFlow;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Scene
{
    [CreateAssetMenu(fileName = "LevelSceneSO", menuName = "SceneSO/LevelSceneSO")]
    public class LevelSceneSO:SceneSO
    {
        


        public override Iscene create()
        {
            return new LevelScene(this);
        }
    }

    public class LevelScene:scene
    {
        public LevelScene(SceneSO sceneSO) : base(sceneSO)
        {
        }

        public  void OnEnter()
        {
            //获取当前关卡数据
            var l = Services.Get<RuntimeData>().level;
            if (l==0)
            {
                //直接进入教学关
                
                
            }
            else
            {
                //进入正常关卡列表
                
                
            }
        }

        public void OnUpdate()
        {
            throw new System.NotImplementedException();
        }

        public void OnExit()
        {
            throw new System.NotImplementedException();
        }
    }
}