using Tools.Runtime.SceneFlow;
using Unity.VisualScripting;
using UnityEngine;

namespace Tools.Runtime.SceneFlow
{
    public class SceneSO:ScriptableObject
    {
        public GameObject panel;
        public string sceneName;
        public virtual Iscene create()
        {
            return null;
        }
    }

    public class scene : Iscene
    {
        SceneSO sceneSO;
        public scene(SceneSO sceneSO)
        {
            this.sceneSO = sceneSO;
        }
        public void OnEnter()
        {
            throw new System.NotImplementedException();
        }

        public void OnStart()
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