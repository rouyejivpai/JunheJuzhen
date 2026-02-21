using System.Collections;
using System.Collections.Generic;
using TMPro;
using Tools.Core;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.Inputing.Rebinding;
using Tools.Runtime.UI.ReactUI;
using Tools.tools.Runtime.Input;
using UnityEngine;
using UnityEngine.UI;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

public class Spawnbuttun : BindableUIController
{
    
    public static GameObject ReadytoPut;
    // [UIBind("putpre")] public  Image img;
    public MushroomSO mushroomSO;
    public GameObject entityPre {
        get
        {
            return mushroomSO.prefab;
        }
}
    InputService ise;
    TilemapWorld tw;
    [UIBind("putpre")] public  Image img;
    [BindUI("putpre")] public Sprite sprite
    {
        get
        {
            return mushroomSO.icon;
        }
    }
    [UIBind("cost")] public  TextMeshProUGUI costtext;
    [BindUI("cost")] public string cost
    {
        get
        {
            return mushroomSO.cost.ToString();
        }
    }
    public void putready()
    {
        ise = Services.Get<InputService>();
        tw = Services.Get<TilemapWorld>();
        ReadytoPut = entityPre;
        ise.Actions[InputActionId.Confirm]+= put;
        ise.Actions[InputActionId.Cancel]+= cancel;
        Debug.Log("准备放置"+entityPre.name);
    }

    public void put()
    {
        Debug.Log("放置"+entityPre.name);
        if (ReadytoPut != null)
        {
            tw.Spawn(ReadytoPut, ise.TragetGameObject.GetComponent<Grid>().Pos);
        }
        else
        {
            Debug.Log("放置失败预制体为空");
        }
        
        ise.Actions[InputActionId.Confirm]-= put;
        ise.Actions[InputActionId.Cancel]-= cancel;
    }
    
    public void cancel()
    {
        ise.Actions[InputActionId.Confirm]-= put;
        ise.Actions[InputActionId.Cancel]-= cancel;
    }
}
