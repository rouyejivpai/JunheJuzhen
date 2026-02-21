    using System;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Inputing.Rebinding;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tools.tools.Runtime.Input
{
    public class InputService:MonoBehaviour
    {
        public KeySpriteMap keymap;
        public InputBindingsAsset bindingsAsset;
        public InputBindingsAsset defaultbindingsAsset;
        public Action<InputActionId> OnInputAction;
        public bool active = false;
        public InputBindingsProfile bindingsProfile=>bindingsAsset.Profile;
        public Dictionary<InputActionId,Action> Actions = new Dictionary<InputActionId,Action>();
        [Header("相机引用")]
        public Camera camera;
        [Header("鼠标相关")] 
        public GameObject TragetGameObject;
        private void Awake()
        {
            Services.Register(this);
            InitializeActionsFromBindings();
        }
        void InitializeActionsFromBindings()
        {
            if (bindingsAsset == null) return;

            foreach (var ab in bindingsProfile.bindings)
            {
                if (!Actions.ContainsKey(ab.action))
                    Actions.Add(ab.action, null);
            }
        }
        private void Update()
        {
            if (active)
            {
                Tick();
            }
            UpdateMouseTarget();
            
        }
        
        //更新鼠标目标物体
        void UpdateMouseTarget()
        {
            // 1. 获取鼠标屏幕坐标（Vector2）
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

            // 2. 转换为世界坐标（Z 轴由摄像机决定）
            Vector3 worldPos = camera.ScreenToWorldPoint(mouseScreenPos);

            // 3. 发射 2D 射线（注意：Physics2D.Raycast 不接受 Ray）
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

            // 4. 如果命中，记录目标对象
            if (hit.collider != null)
            {
                this.TragetGameObject = hit.collider.gameObject;
            }
            else
            {
                this.TragetGameObject = null;
            }
        }

        //
        void Tick()
        {
            foreach (var ab in bindingsProfile.bindings)
            {
                if (!bindingsProfile.IsPressedThisFrame(ab.action))
                    continue;

                if (Actions.TryGetValue(ab.action, out var callback) && callback != null)
                    callback.Invoke();
            }
        }
        public void Rebind(InputActionId action,KeyCode newBinding,bool isPrimary=true)
        {
            if (isPrimary)
            {
                bindingsProfile.SetBinding(action,newBinding,true);
            }
            else
            {
                bindingsProfile.SetBinding(action,newBinding,false);
            }
            
        }
    }
}