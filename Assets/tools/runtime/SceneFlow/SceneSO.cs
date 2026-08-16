using Tools.Runtime.SceneFlow;
using Unity.VisualScripting;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Scene
{
    public class SceneSO:ScriptableObject
    {

       public  Iscene create()
       {
           return new scene();
       }
    }

    public class scene : Iscene
    {
        public void OnEnter()
        {
            throw new System.NotImplementedException();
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