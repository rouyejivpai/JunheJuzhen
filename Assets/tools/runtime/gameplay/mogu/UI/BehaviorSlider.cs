using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.UI.ReactUI;
using UnityEngine;
using UnityEngine.UI;

namespace Tools.Runtime.Gameplay
{
    public class BehaviorSlider:BindableUIController 
    {
        [Header("数据源")]
        [Source]public UnitAI unitAI;
        [Header("UI组件")]
        [UIBind("Behavior")] public Slider healthSlider;
    }
}