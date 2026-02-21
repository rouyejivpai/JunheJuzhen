using System;
using UnityEngine;

namespace Tools.Runtime.Inputing.Rebinding
{
    /// <summary>
    /// 一个“键位绑定”。
    /// 
    /// 设计目标：
    /// - 足够小：目前只支持键盘 KeyCode。
    /// - 可序列化：用于 JsonUtility 存档/读档。
    /// - 可展示：提供 ToDisplayString() 给设置界面显示。
    /// 
    /// 后续扩展方向：
    /// - 添加鼠标按键、手柄按钮、输入轴等。
    /// </summary>
    [Serializable]
    public struct KeyBinding : IEquatable<KeyBinding>
    {
        [SerializeField] private KeyCode _key;

        public KeyCode Key => _key;

        public bool IsEmpty => _key == KeyCode.None;

        public KeyBinding(KeyCode key)
        {
            _key = key;
        }

        public static KeyBinding Empty => new KeyBinding(KeyCode.None);

        public static KeyBinding For(KeyCode key) => new KeyBinding(key);

        /// <summary>
        /// 用于设置界面展示的友好文本。
        /// </summary>
        public string ToDisplayString()
        {
            if (IsEmpty) return "(None)";

            // 这里用 Unity 的 KeyCode.ToString() 就够用。
            // 如果你希望更好看的显示（例如 LeftArrow 显示为 ←），可以在这里做映射表。
            return _key.ToString();
        }

        public override string ToString() => ToDisplayString();

        public bool Equals(KeyBinding other) => _key == other._key;
        public override bool Equals(object obj) => obj is KeyBinding other && Equals(other);
        public override int GetHashCode() => (int)_key;

        public static bool operator ==(KeyBinding left, KeyBinding right) => left.Equals(right);
        public static bool operator !=(KeyBinding left, KeyBinding right) => !left.Equals(right);
    }
}

