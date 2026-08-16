using System;
using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using UnityEngine;

public class FightManager : MonoBehaviour
{
    public bool isStop=false;//是否暂停
    private void Awake()
    {
        Services.Register(this);
    }

    //切换暂停状态
    public void ChangeStop()
    {
        ChangeStop(!isStop);
    }

    public void ChangeStop(bool isStop)
    {

        if (isStop)
        {
            Time.timeScale = 0;
            this.isStop = true;
        }
        else
        {
            Time.timeScale = 1;
            this.isStop = false;
        }
    }
    
}
