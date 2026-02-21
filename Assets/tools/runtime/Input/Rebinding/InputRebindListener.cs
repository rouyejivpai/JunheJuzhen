using System;
using Tools.Core;
using Tools.tools.Runtime.Input;
using UnityEngine;

namespace Tools.Runtime.Inputing.Rebinding
{
    /// <summary>
    /// 一个最小的“按任意键进行绑定”监听器。
    /// 
    /// 用法（示例）：
    /// - 在设置界面点“重新绑定 Jump”时：
    ///   - StartListening(InputActionId.Jump, onDone)
    /// - 然后用户按下某个键，这里会回调并自动写入 RebindableInputService。
    /// 
    /// 说明：
    /// - 这是 UI 层的桥梁，但不依赖具体 UI 框架。
    /// - 当前仅支持键盘 KeyCode（不含鼠标/手柄）。
    /// </summary>
    public sealed class InputRebindListener : MonoBehaviour
    {
        private InputService _input;

        private bool _listening;
        private InputActionId _action;
        public Action<InputActionId> rebindEvent;
        private bool _isPrimary;
        private void Awake()
        {
            _input = Services.Get<InputService>() as InputService;
            if (_input == null)
                Debug.LogWarning("[Tools.Input] InputRebindListener 需要 RebindableInputService 才能工作。");
            Services.Register(this);
        }

        public void StartListening(InputActionId action, bool isPrimary)
        {
            _action = action;
            _isPrimary = isPrimary;
            _listening = true;
        }

        public void StopListening()
        {
            _listening = false;
            
        }

        private void Update()
        {
            if (!_listening || _input == null) return;

            // Unity 没有“任意按键按下返回 KeyCode”的直接 API，这里用枚举扫描。
            // 这对设置界面是足够的（只在重绑时运行）。
            foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
            {
                if (key == KeyCode.None) continue;
                if (!UnityEngine.Input.GetKeyDown(key)) continue;

                
                _input.Rebind(_action, key,_isPrimary);
                rebindEvent?.Invoke(_action);
                StopListening();
                return;
            }
        }
    }
}

