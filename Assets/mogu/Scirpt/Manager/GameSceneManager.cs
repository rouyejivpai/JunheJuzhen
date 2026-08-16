using System;
using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.Gameplay.Scene;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.SceneFlow;
using UnityEngine;

public class GameSceneManager : MonoBehaviour
{

    private LevelManager lm;
    public TilemapWorld tw;
    private SceneController SceneController;
    public GameObject choosePanel;
    private void Awake()
    {
        Services.Register(this);
        
        
    }

    private void Start()
    {
        tw =Services.Get<TilemapWorld>();
        lm = Services.Get<LevelManager>();
        SceneController = Services.Get<SceneController>();
        
       
    }

    //进入选关页
    public void Switch2LevelPanel()
    {
        //Debug.Log(SceneController);
        SceneController.Switchto(new LevelScene(),true);
        
    }
    public void Switch2MainPanel()
    {
        Debug.Log(SceneController);
        SceneController.Switchto(new MainScene());
        
    }

    public void Switch2Reward()
    {
        var currentIndex = Services.Get<RuntimeData>().level;
        
        if (currentIndex >6)
        {
            //如果当前序号大于等于6，说明已经通关所有关卡，直接进入结局界面
            Services.Get<SceneController>().open("ending");
            Services.Get<RuntimeData>().PLAYING = false;
            return;
        }
        SceneController.Switchto(new RewardScene());
    }

    public void OpenSetting()
    {
        
    }
    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
