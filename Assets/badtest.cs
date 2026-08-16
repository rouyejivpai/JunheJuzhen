using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using UnityEngine;

public class badtest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //按下E键执行某个函数
        if (Input.GetKeyDown(KeyCode.E))
        {
            Services.Get<LevelManager>().LevelEnd();
        }
    }
}
