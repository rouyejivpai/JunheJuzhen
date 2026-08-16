using System;
using System.Collections.Generic;
using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.Inputing.Rebinding;
using Tools.Runtime.UI.ReactUI;
using Tools.tools.Runtime.Input;
using UnityEngine;
using Object = System.Object;

namespace Tools.Runtime.Gameplay
{
    public class IdleState : StateBase
    {
        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
        }
    }
    public class DeleteState : StateBase
    {
                    public override void OnEnter()
                    {
                       IntoDeleteMode();
                    }
            
                    public override void OnExit()
                    {
                        Debug.Log("退出铲子模式");
                        OuttoDeleteMode();
                    }
            
                    public override void OnUpdate()
                    {
                        base.OnUpdate();
                    }

                 public DeleteState(GameObject Btn)
                    {
                        this.deleteButton = Btn;
                    }
                      
        [Header("悬停提示透明度(0~1)")]
        [Range(0f, 1f)]
        public float HoverAlpha = 0.5f;
        public GameObject deleteButton;
        private InputService _input;
        private TilemapWorld _world;
        public Texture2D cursorTexture=null;//缓存
        // 当前鼠标指向的单位
        private UnitController _targetUnitController;

        // 记录被改过的 SpriteRenderer 原颜色，方便恢复
        private readonly Dictionary<SpriteRenderer, Color> _cachedRendererColors = new Dictionary<SpriteRenderer, Color>();

        /// <summary>
        /// UI 按钮调用：进入删除模式。
        /// </summary>
        public void DeleteReady()
        {
            _input = Services.Get<InputService>();
            _world = Services.Get<TilemapWorld>();
            IntoDeleteMode();
        }

        public void IntoDeleteMode()
        {
            if (_input == null) _input = Services.Get<InputService>();
            if (_world == null) _world = Services.Get<TilemapWorld>();
            if (_input == null || _world == null)
            {
                Debug.LogWarning("deleteButton: 缺少 InputService 或 TilemapWorld，无法进入删除模式");
                return;
            }
            Services.Get<AudioManager>().play("clickchanzi");
            //调整UI
            //隐藏铲子图标
            var c = deleteButton.transform.Find("chanziImage").gameObject;
            c.SetActive(false);
            if (cursorTexture==null)
            {
                cursorTexture  =  deleteButton.GetComponent<deleteButton>().cursorTexture  ;
            }
            //把光标图改成铲子
            Cursor.SetCursor(cursorTexture, new Vector2(cursorTexture.width/2,cursorTexture.height/2) , CursorMode.ForceSoftware);
            
            
            _input.Actions[InputActionId.Confirm] += Delete;
            _input.Actions[InputActionId.Cancel] += Cancel;
            _input.OnMouseTargetChanged += TargetChanged;
        }

        public void OuttoDeleteMode()
        {
            if (_input != null)
            {
                _input.Actions[InputActionId.Confirm] -= Delete;
                _input.Actions[InputActionId.Cancel] -= Cancel;
                _input.OnMouseTargetChanged -= TargetChanged;
            }

            //调整UI
            //隐藏铲子图标
            var c = deleteButton.transform.Find("chanziImage").gameObject;
            c.SetActive(true);

            //把光标图改成铲子
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);


            
            ClearHoverVisual();
            _targetUnitController = null;
        }

        private void Cancel()
        {
            Services.Get<StateMachine>().ChangeState(new IdleState());
           // OuttoDeleteMode();
        }

        private void TargetChanged(GameObject target)
        {
            var unit = GetUnitFromTarget(target);

            if (unit == null)
            {
                return;
            }
            if (unit == _targetUnitController)
                return;

            ClearHoverVisual();
            _targetUnitController = unit;
            ApplyHoverVisual(_targetUnitController);
        }

        private static UnitController GetUnitFromTarget(GameObject target)
        {
            if (target == null)
                return null;

            // 直接命中单位
            if (target.TryGetComponent(out UnitController unit))
                return unit;

            // 命中单位子物体（例如子节点上有 Collider2D）
            return target.GetComponentInParent<UnitController>();
        }

        private void ApplyHoverVisual(UnitController unit)
        {
            if (unit.camp!=camp.player)
            {
                return;
            }
            if (unit == null)
                return;

            var renderers = unit.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var r in renderers)
            {
                if (r == null) continue;

                if (!_cachedRendererColors.ContainsKey(r))
                    _cachedRendererColors[r] = r.color;

                var c = r.color;
                c.a = HoverAlpha;
                r.color = c;
            }
        }

        private void ClearHoverVisual()
        {
            foreach (var kv in _cachedRendererColors)
            {
                if (kv.Key == null) continue;
                kv.Key.color = kv.Value;
            }

            _cachedRendererColors.Clear();
        }

        private void Delete()
        {
            
            if (_world == null) _world = Services.Get<TilemapWorld>();
            if (_targetUnitController == null)
                return;

            var targetUnit = _targetUnitController;
            if (targetUnit .camp != camp.player&&targetUnit.UnitId!="E006")
            {
                
                return;
            }
            // 删之前先清理提示，避免残留透明度
            ClearHoverVisual();
            _targetUnitController = null;
            Services.Get<AudioManager>().play("chanzi");
            
            Services.Get<EventBus>().OnDelete?.Invoke(targetUnit);
                _world.Despawn(targetUnit);
                if (targetUnit.stats != null&&Services.Get<EventBus>()!=null&&Services.Get<EventBus>().OnUnitDied!=null)
                {
                    Services.Get<EventBus>().OnUnitDied.Invoke(targetUnit.stats);
                }
                
                UnityEngine.Object.Destroy(targetUnit.gameObject);
                OuttoDeleteMode();
        }
    }
    /// <summary>
    /// 铲子：进入删除模式后，鼠标指向单位并按确认键删除该单位。
    /// 提示效果：直接修改目标物体的透明度。
    /// </summary>
    public class deleteButton : MonoBehaviour
    {

        public Texture2D cursorTexture;
        private DeleteState State;

        private void Awake()
        {
            
        }

        private void Start()
        {
            State = new DeleteState(gameObject);
        }

        public void Onclick()
        {
            Services.Get<StateMachine>().ChangeState(State);
            
        }
    }
}