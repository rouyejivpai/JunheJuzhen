using UnityEngine;

namespace Tools.Runtime.Inputing.Rebinding
{
    /// <summary>
    /// “默认按键绑定配置”资产。
    /// 
    /// 你可以在 Project 里创建一个该资产，用 Inspector 统一维护默认键位。
    /// 运行时：
    /// - RebindableInputService 会先用这个资产作为默认值（深拷贝）
    /// - 然后再用存档覆盖玩家自定义
    /// 
    /// 设计原则：
    /// - 资产只负责“默认值”，不要把玩家改动写回资产。
    /// - 玩家改动应该写到 SaveService（InputBindingsRepository）。
    /// </summary>
    [CreateAssetMenu(menuName = "Tools/Input/Bindings Profile", fileName = "InputBindingsProfile")]
    public sealed class InputBindingsAsset : ScriptableObject
    {
        [Tooltip("默认按键方案（会被存档覆盖）。")] [SerializeField]
        private InputBindingsProfile _profile;

        public InputBindingsProfile Profile => _profile;
    }
}

