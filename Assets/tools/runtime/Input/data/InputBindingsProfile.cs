using System;
using UnityEngine;

namespace Tools.Runtime.Inputing.Rebinding
{
    /// <summary>
    /// 一份“动作 -> 键位”的绑定配置（键盘版）。
    /// 
    /// 这份数据会被：
    /// - RebindableInputService 用来查询 Input.GetKey / GetKeyDown
    /// - InputBindingsRepository 用 JsonUtility 存档
    /// 
    /// 设计点：
    /// - 不使用 Dictionary：JsonUtility 不支持直接序列化 Dictionary。
    /// - 用固定数组 + 枚举索引：简单、快、可持久化。
    /// </summary>
    [Serializable]
    public  class InputBindingsProfile
    {
        [Serializable]
        public struct ActionBinding
        {
            public InputActionId action;
            public string name;
            public KeyCode primary;
            public KeyCode secondary;
        }

        // 说明：数组长度固定为 enum 的数量。
        // 这样 JsonUtility 序列化时也稳定。
        [SerializeField] private ActionBinding[] _bindings;
        
        public ActionBinding[] bindings => _bindings;

        private InputBindingsProfile(ActionBinding[] bindings)
        {
            _bindings = bindings;
        }

        //获取某组绑定
        public ActionBinding GetBinding(InputActionId action)
        {
            foreach (var ab in bindings)
            {
                if (ab.action == action)
                {
                    return ab;
                }
            }
            return new ActionBinding();
        }

        /// <summary>
        /// 获取某个动作的主/副键位。
        /// </summary>
        public void GetBinding(InputActionId action, out KeyCode primary, out KeyCode secondary)
        {
            //EnsureInit();
            var b = _bindings[(int)action];
            primary = b.primary;
            secondary = b.secondary;
        }

        /// <summary>
        /// 设置某个动作的主/副键位。
        /// </summary>
        public void SetBinding(InputActionId action, KeyCode primary, KeyCode secondary = default)
        {
            //EnsureInit();
            var idx = (int)action;
            _bindings[idx].action = action;
            _bindings[idx].primary = primary;
            _bindings[idx].secondary = secondary;
        }
        
        public void SetBinding(InputActionId action, KeyCode primary, bool isprimary)
        {
            //EnsureInit();
            var idx = (int)action;
            _bindings[idx].action = action;
            if (isprimary)
                _bindings[idx].primary = primary;
            else
                _bindings[idx].secondary = primary;
        }

        /// <summary>
        /// 当前帧是否按下（GetKeyDown）该动作对应主/副键位任一。
        /// </summary>
        public bool IsPressedThisFrame(InputActionId action)
        {
            //EnsureInit();
            var b = _bindings[(int)action];
            return ( UnityEngine.Input.GetKeyDown(b.primary)
                   || ( UnityEngine.Input.GetKeyDown(b.secondary) ));
        }

        /// <summary>
        /// 是否按住（GetKey）该动作对应主/副键位任一。
        /// </summary>
        public bool IsHeld(InputActionId action)
        {
            //EnsureInit();
            var b = _bindings[(int)action];
            return ( UnityEngine.Input.GetKey(b.primary))
                   || ( UnityEngine.Input.GetKey(b.secondary));
        }

        /// <summary>
        /// 防御性初始化：
        /// - 处理旧存档/空对象导致 _bindings 为 null 或长度不对。
        /// - 处理 enum 增减造成数组长度变化。
        /// </summary>
        // private void EnsureInit()
        // {
        //     var expected = Enum.GetValues(typeof(InputActionId)).Length;
        //     if (_bindings != null && _bindings.Length == expected)
        //     {
        //         // 确保 action 字段与索引一致（防止手动编辑/旧数据错乱）。
        //         for (var i = 0; i < expected; i++)
        //             _bindings[i].action = (InputActionId)i;
        //         return;
        //     }
        //
        //     // 用默认布局做迁移：保留能对上的旧值，其余用默认。
        //     var fallback = CreateDefaultKeyboard();
        //
        //     if (_bindings == null || _bindings.Length == 0)
        //     {
        //         _bindings = fallback._bindings;
        //         return;
        //     }
        //
        //     var newArr = fallback._bindings;
        //     var copyLen = Math.Min(_bindings.Length, newArr.Length);
        //     for (var i = 0; i < copyLen; i++)
        //     {
        //         // 仅复制 primary/secondary；action 以新 enum 为准。
        //         newArr[i].primary = _bindings[i].primary;
        //         newArr[i].secondary = _bindings[i].secondary;
        //     }
        //
        //     _bindings = newArr;
        // }
    }
}

