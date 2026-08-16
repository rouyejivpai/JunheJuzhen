using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.Scene;
using Tools.Runtime.SceneFlow;
using UnityEngine;
using UnityEngine.UIElements;

public class TeachChoose : MonoBehaviour
{
    public void Click()
    {
        this.gameObject.SetActive(false);
    }
    
    public void skip()
    {
        Debug.Log("跳过教学");
        this.gameObject.SetActive(false);
        Services.Get<RuntimeData>().level = 1;
        Services.Get<SceneController>().Switchto(new LevelScene(),true);
    }
}
