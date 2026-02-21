using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.UI.ReactUI;
using UnityEngine;
using UnityEngine.UI;

namespace Tools.Runtime.Gameplay
{
    public class HealthSlider:BindableUIController 
    {
        [Header("数据源")]
        [Source]public UnitStats unitStats;
        [Header("UI组件")]
        [UIBind("Health")] public Slider healthSlider;
    }
}