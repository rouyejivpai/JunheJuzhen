using System;
using System.Collections;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.UI.ReactUI;
using UnityEngine;
using UnityEngine.Serialization;

public class SpawnbuttunPanel : BindableUIController
{
    
    public GameObject ButtonPrefab;//配队按钮预制体
    public GameObject UnitPre;
    public static bool alwaysshow=false;
    protected override void Awake()
    {
        base.Awake();
        Services.Register(this);
    }

    private void Start()
    {
        GenerateSpawnButton();
    }

    //刷新配队按钮
    public void GenerateSpawnButton()
    {
         var us=Services.Get<UnitService>();
        //先清除原有按钮
        foreach (Transform child in transform)
        {
            GameObject.Destroy(child.gameObject);
        }

        var team = Services.Get<RuntimeData>().team;
        foreach (var id in team)
        {
            var button = Instantiate(ButtonPrefab, transform);
            var sb = button.GetComponent<Spawnbuttun>();
            sb.mushroomSO = us.GetMushroom(id);
            sb.id = id;
        }
        gameObject.SetActive(true);
    }
    
    public void ShowGridTip(bool show)
    {
        if (alwaysshow)
        {
            show = true;
        }
        Services.Get<EventBus>().OnTileShow?.Invoke();
        GridCell.ShowGridTipAction.Invoke(show);
    }
    
    public void SetAlwaysShow(bool show)
    {
       
        SpawnbuttunPanel.alwaysshow = show;
   
            ShowGridTip(show);
        
    }
}
