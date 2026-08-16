using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.Gameplay.Scene;
using Tools.Runtime.SceneFlow;
using UnityEngine;

public enum LevelStateEnum
{
    Locked,
    Unlocked,
    Completed
}
public class LevelBtnController : MonoBehaviour
{
   public levelConfig LevelConfig;

   public void setState(levelConfig state)
   {
      LevelConfig = state;

      switch (LevelConfig.state)
      {
          case LevelStateEnum.Unlocked:
          {
                //设置按钮为可见状态
              gameObject.SetActive(true);
                //设置按钮为可点击状态
                GetComponent<UnityEngine.UI.Button>().interactable = true;
                break;
          }
          case LevelStateEnum.Locked:
          {
                //设置按钮为不可见状态
              gameObject.SetActive(false);
                //设置按钮为不可点击状态
                GetComponent<UnityEngine.UI.Button>().interactable = false;
                break;
          }
          case LevelStateEnum.Completed:
          {
                //设置按钮为可见状态
              gameObject.SetActive(true);
                //设置按钮为不可点击状态
                GetComponent<UnityEngine.UI.Button>().interactable = false;
                break;
          }
      }
   }


   //进入关卡
   public void Enter()
   {
       Services.Get<SceneController>().Switchto(new  fightScene(LevelConfig),true);
       //加载关卡
       
   }
}
