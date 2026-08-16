using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Tools.Runtime.Gameplay;
using Tools.Runtime.UI.ReactUI;
using UnityEngine;
using UnityEngine.UI;

public class GridTipController: BindableUIController
{
    [Source] public GridCell gridCell;
    [Header("UI组件")]
    [UIBind("Image")] public Image image;
    [UIBind("name")] public TextMeshProUGUI name;
    [UIBind("Description")] public TextMeshProUGUI description;
    [UIBind("Output")] public  TextMeshProUGUI output;
    public void SetGridCell(GridCell cell)
    {
        gridCell = cell;
        if (gridCell != null)
        {
            var data = gridCell.gridType;
            if (name != null)
                name.text = data.Name;
            if (description != null)
                description.text = data.description;
            if (image != null)
                image.sprite = data.Sprite;
            if (output != null)
            {
                output.text = cell.output.ToString();
            }
        }
    }

    protected override void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void OnDestroy()
    {
       
    }
}
