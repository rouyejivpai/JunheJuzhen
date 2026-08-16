using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.tools.Runtime.Input;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tools.Runtime.Gameplay
{
    public class DetailController : MonoBehaviour
    {
        // 实现对鼠标目标的监听
        public float time = 0;
        public GameObject target;
        public GameObject unitTarget;
        public GameObject gridTarget;
        [FormerlySerializedAs("detailUI")] public GameObject UnitdetailUI;
        public GameObject GirdDetailUI;
        public float showTime = 1f; // 鼠标悬停多久显示详情

        [Header("范围预览")]
        public Color RangeCenterColor = new Color(0, 1, 0, 0.5f);
        public Color AttackRangeColor = new Color(1, 0, 0, 0.5f);
        public Color SkillRangeColor = new Color(0, 1, 1, 0.5f);

        private bool _isShowing;
        private bool _isLocked;
        private TilemapWorld _tw;
        private UnitController _previewedUnit;

        private void Awake()
        {
            Services.Register(this);
            if (UnitdetailUI != null)
                UnitdetailUI.SetActive(false);
            _isShowing = false;
        }

        private void Update()
        {
            var input = Services.Get<InputService>();
            
            GameObject newUnitTarget = null;
            GameObject newGridTarget = null;

            if (input != null && input.TargetGameObjects != null)
            {
                foreach (var obj in input.TargetGameObjects)
                {
                    if (obj == null) continue;
                    
                    if (newUnitTarget == null && obj.CompareTag("Entity"))
                    {
                        newUnitTarget = obj;
                    }

                    if (newGridTarget == null && obj.CompareTag("Gird"))
                    {
                        newGridTarget = obj;
                    }

                    if (newUnitTarget != null && newGridTarget != null)
                    {
                        break;
                    }
                }
            }
            
            var newtarget = newUnitTarget != null ? newUnitTarget : (newGridTarget != null ? newGridTarget : null);

            // 处理左键点击锁定逻辑
            if (UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (newtarget != null && (newtarget.GetComponent<UnitController>() != null || newtarget.GetComponent<RewardBtn>() != null))
                {
                    _isLocked = true;
                    target = newtarget;
                    unitTarget = newUnitTarget;
                    gridTarget = newGridTarget;
                    time = showTime; // 立即显示
                    _isShowing = true;
                    ShowDetail(target);
                }
                else
                {
                    _isLocked = false;
                }
            }

            if (!_isLocked)
            {
                if (newtarget != target)
                {
                    target = newtarget;
                    unitTarget = newUnitTarget;
                    gridTarget = newGridTarget;

                    time = 0f;

                    // 目标变化：隐藏详情
                    if (_isShowing)
                    {
                        _isShowing = false;
                        if (UnitdetailUI != null) UnitdetailUI.SetActive(false);
                        GirdDetailUI.SetActive(false);
                    }
                }
                else
                {
                    // 目标不变且目标存在：计时
                    if (target != null)
                        time += UnityEngine.Time.unscaledDeltaTime;
                    else
                        time = 0f;
                }
            }

            // 达到悬停时间：显示详情
            if (!_isShowing && target != null && time >= showTime)
            {
                _isShowing = true;
                
                if (gridTarget != null)
                {
                    ShowDetail(gridTarget);
                }
                if (unitTarget != null)
                {
                    ShowDetail(unitTarget);
                }
            }

            // 目标丢失：隐藏
            if (_isShowing && target == null && !_isLocked)
            {
                _isShowing = false;
                if (UnitdetailUI != null) UnitdetailUI.SetActive(false);
                GirdDetailUI.SetActive(false);
            }

            // 范围预览：详情显示且指向单位时显示旋转后的范围，否则清除
            if (_isShowing && unitTarget != null && unitTarget.TryGetComponent<UnitController>(out var uc))
            {
                ShowUnitRangePreview(uc);
            }
            else
            {
                ClearRangePreview();
            }
        }

        public void ShowDetail(GameObject target)
        {
            
            //区分不同的目标类型，显示不同的详情
            if (target.TryGetComponent<GridCell>(out var gridCell))
            {
                if (gridCell.isAir)
                {
                    return;
                }
//                Debug.Log("显示格子详情");
                    var gridCellDetail = GirdDetailUI.GetComponent<GridTipController>();
                    gridCellDetail.SetGridCell(gridCell);
                    GirdDetailUI.SetActive(true);
                return;
            }
            var detail = UnitdetailUI.GetComponent<MushroomDetail>();
            // detail.follow = target;
            if (target.TryGetComponent(out UnitController controller))
            {
                detail.SetController(controller);
                Services.Get<EventBus>().OnUnitShow?.Invoke();
            }
            if (target.TryGetComponent<RewardBtn>(out var rewardBtn))
            {
                            var so = Services.Get<UnitService>().GetMushroom(rewardBtn.id);
                            detail.SetSO(so);
            }
            UnitdetailUI.SetActive(true);
        }

        public void ShowDetail(string id)
        {  
            var detail = UnitdetailUI.GetComponent<MushroomDetail>();
            var so = Services.Get<UnitService>().GetMushroom(id);
            detail.SetSO(so);
            UnitdetailUI.SetActive(true);
        }

        /// <summary>
        /// 显示单位的作用范围预览（根据朝向旋转地图后着色）。
        /// </summary>
        private void ShowUnitRangePreview(UnitController unit)
        {
            if (unit == null || unit.CurrentGridCell == null || unit.data == null)
            {
                ClearRangePreview();
                return;
            }

            // 单位切换时先清除旧范围，避免残留着色
            if (_previewedUnit != null && _previewedUnit != unit)
                ClearRangePreview();

            if (_tw == null)
            {
                _tw = Services.Get<TilemapWorld>();
                if (_tw == null) return;
            }

            var data = unit.data;

            // 确定要显示的地图和颜色（优先级：Area技能 > 普通攻击范围）
            SparseGridIntMapRef mapRef = data.Map;
            Color rangeColor = AttackRangeColor;

            foreach (var obj in data.Skills)
            {
                var sk = obj as SkillSO;
                if (sk != null && sk.Type == SkillType.Area && sk.Map != null)
                {
                    mapRef = sk.Map;
                    rangeColor = SkillRangeColor;
                    break;
                }
            }

            if (mapRef == null) return;

            // 根据单位朝向旋转地图
            var rotatedMap = unit.dir.TransposeMap(mapRef.inline);
            var tempRef = new SparseGridIntMapRef { inline = rotatedMap };

            var grids = _tw.GetGridsInMap(unit.CurrentGrid, tempRef);
            foreach (var g in grids)
            {
                if (g is GridCell c)
                    c.SetColorTip(rangeColor);
            }

            // 高亮单位所在格子
            unit.CurrentGridCell.SetColorTip(RangeCenterColor);

            _previewedUnit = unit;
        }

        /// <summary>
        /// 清除当前单位的范围预览着色。
        /// </summary>
        private void ClearRangePreview()
        {
            if (_previewedUnit == null) return;

            if (_tw == null)
            {
                _tw = Services.Get<TilemapWorld>();
                if (_tw == null) return;
            }

            foreach (var k in _tw.Gridmaps)
            {
                var grid = k.Value as GridCell;
                if (grid != null)
                    grid.SetColorTip();
            }

            _previewedUnit = null;
        }
    }
}