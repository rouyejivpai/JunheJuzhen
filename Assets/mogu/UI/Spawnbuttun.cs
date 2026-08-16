using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Tools.Core;
using Tools.Runtime.Gameplay;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.Gameplay.mogu;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.Inputing.Rebinding;
using Tools.Runtime.UI.ReactUI;
using Tools.tools.Runtime.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

public class SpawnState : StateBase
{
    public Spawnbuttun sb;

    public SpawnState(Spawnbuttun sb)
    {
        this.sb = sb;
    }
    public override void OnEnter()
    {
        this.sb.IntoPutMode();
    }

    public override void OnExit()
    {
        this.sb.OuttoPutMode();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }
}

public class ConfirmState : StateBase
{
    public Spawnbuttun sb;
    public GridCell placedGrid;

    public ConfirmState(Spawnbuttun sb, GridCell placedGrid)
    {
        this.sb = sb;
        this.placedGrid = placedGrid;
    }

    public override void OnEnter()
    {
        this.sb.IntoConfirmMode(placedGrid);
    }

    public override void OnExit()
    {
        this.sb.OuttoConfirmMode();
    }
}

public class Spawnbuttun : BindableUIController, IPointerEnterHandler, IPointerExitHandler
{
    public string id;
    private DetailController _dc;
    private DetailController dc
    {
        get
        {
            if (_dc == null)
            {
                _dc = Services.Get<DetailController>();
            }
            return _dc;
        }
    }
    [Header("选中提示框")]
    public GameObject SelectUI;
    public Color Color1 = new Color(1, 1, 0, 0.5f);
    public Color Color2 = new Color(1, 0, 0, 1f);
    public Color Color3 = new Color(0, 1, 0, 1f);
    public static GameObject UnitPre;
    
    public static GridCell ReadyGrid;
    // [UIBind("putpre")] public  Image img;
    public MushroomSO mushroomSO;//当前按钮对应的蘑菇SO数据
    private  SpawnState state;//放置状态
    InputService ise;
    TilemapWorld tw;
    RuntimeData runtimeData;
     SpawnbuttunPanel sp;
    public Button button;

    public int Cost;
    public float cd;
    // 放置模式：临时禁用单位碰撞体，避免挡住点格子
    private readonly Dictionary<Collider2D, bool> _cachedUnitColliderEnabled = new Dictionary<Collider2D, bool>();

    // 二次确认模式：预选格子与当前方向
    public GridCell PreSelectGrid;
    public Dir CurrentDir = Dir.up;
    private Dir _lastDisplayedDir = (Dir)(-1); // 哨兵值，确保首次必定刷新范围提示

    /// <summary>
    /// 设置场上所有单位碰撞体的交互状态。
    /// 在进入放置模式时禁用碰撞体，避免鼠标射线被阻挡无法点选格子；在退出模式时恢复。
    /// </summary>
    /// <param name="interactable">是否允许交互</param>
    private void SetUnitsRaycastInteractable(bool interactable)
    {
        if (tw == null)
            tw = Services.Get<TilemapWorld>();
        if (tw == null || tw.entityRoot == null)
            return;

        if (!interactable)
        {
            _cachedUnitColliderEnabled.Clear();

            var units = tw.entityRoot.GetComponentsInChildren<UnitController>(true);
            foreach (var unit in units)
            {
                if (unit == null) continue;

                var cols = unit.GetComponentsInChildren<Collider2D>(true);
                foreach (var col in cols)
                {
                    if (col == null) continue;
                    if (!_cachedUnitColliderEnabled.ContainsKey(col))
                        _cachedUnitColliderEnabled[col] = col.enabled;
                    col.enabled = false;
                }
            }
        }
        else
        {
            foreach (var kv in _cachedUnitColliderEnabled)
            {
                if (kv.Key == null) continue;
                kv.Key.enabled = kv.Value;
            }

            _cachedUnitColliderEnabled.Clear();
        }
    }

    [UIBind("putpre")] public  Image img;
    [BindUI("putpre")] public Sprite sprite
    {
        get
        {
            return mushroomSO.icon;
        }
    }
    [UIBind("cost")] public  TextMeshProUGUI costtext;
    [BindUI("cost")] public string cost
    {
        get
        {
            return Cost.ToString();
        }
    }
    [UIBind("name")] public  TextMeshProUGUI nametext;

    [BindUI("name")]
    public string name
    {
        get { return mushroomSO.unitName; }
    }
    
    [Header("冷却")]
    [Tooltip("当前冷却剩余时间（秒）")]
    [SerializeField] private float cdRemaining;
    //是否足够种植
    bool canput=>runtimeData.currentStore>=mushroomSO.cost;
    bool incd => cdRemaining > 0f;
    [UIBind("CD")]public Slider cdslider;
    [BindUI("CD")] public float cdpercent
    {
        get
        {
            return cd > 0f ? ( cdRemaining) / cd : 0f;
        }
    }
    
    private void Start()
    {
        state = new SpawnState(this);
        runtimeData = Services.Get<RuntimeData>();
        sp =Services.Get<SpawnbuttunPanel>();
        UnitPre = sp.UnitPre;
        Cost = mushroomSO.cost;
        cd = mushroomSO.cd;
    }

    private void Update()
    {
        // CD 倒计时
        if (cdRemaining > 0f)
            cdRemaining = Mathf.Max(0f, cdRemaining - Time.deltaTime);

        // 同时满足：资源足够 && 不在冷却
        button.interactable = canput && !incd;
    }

    /// <summary>
    /// 当玩家准备放置此单位时调用，主要用于初始化依赖以及切换状态机进入放置状态
    /// </summary>
    public void putready()
    {
        ise = Services.Get<InputService>();
        tw = Services.Get<TilemapWorld>();
        Services.Get<StateMachine>().ChangeState(state);
      // IntoPutMode();
    }

    /// <summary>
    /// 执行放置操作。如果通过一系列条件验证（选中合法格子、资源足够、CD冷却就绪），
    /// 将生成该单位并在场上执行相应的逻辑扣除资源与进入冷却。
    /// 无论成功与否随后都会切回空闲状态。
    /// </summary>
    public void put()
    {
//        Debug.Log("放置" + mushroomSO.name);
        if (UnitPre != null && ise.TragetGameObject != null && canput && !incd)
        {

            //
            var grid = ise.TragetGameObject.GetComponent<Grid>();
            if (grid == null||grid.isAir)
            {
                Debug.Log("放置失败：未指向格子");
                return;
            }

            if (grid.Entities.Count > 0)
            {
                Debug.Log("放置失败：格子上已有实体");
                return;
            }
            
            
            if (mushroomSO.needConfirm)
            {
                var confirmState = new ConfirmState(this, grid as GridCell);
                Services.Get<StateMachine>().ChangeState(confirmState);
                return; // 直接返回，把切回 Idle 的工作交给二次确认流程
            }
            //扣减花费
            runtimeData.currentStore -= mushroomSO.cost;
            //播放音效
            Services.Get<AudioManager>().play("plant");
            //生成单位
           var unit = Services.Get<UnitService>().CreateUnit(mushroomSO, grid.Pos);
           //播报事件
           Services.Get<EventBus>().OnPlant?.Invoke(unit);
            if (unit == null)
            {
                Debug.LogError($"放置失败：生成的实体不是 UnitController");
                Services.Get<StateMachine>().ChangeState(new IdleState());
                return;
            }

            
            // 开始冷却
            cdRemaining = Mathf.Max(0f, mushroomSO.cd);

            
        }
        else
        {
            Debug.Log("放置失败：预制体为空/未指向格子/资源不足/冷却中");
            if (UnitPre != null )
            {
                Debug.Log("预制体存在");
            }

            if (ise.TragetGameObject != null )
            {
                Debug.Log("有指向对象");
            }

            if ( canput )
            {
                Debug.Log("资源足够");
            }
        }
        Services.Get<StateMachine>().ChangeState(new IdleState());
       // OuttoPutMode();
    }


    
    /// <summary>
    /// 取消当前的放置操作，并回到空闲状态。
    /// </summary>
    public void cancel()
    {
        Services.Get<StateMachine>().ChangeState(new IdleState());
        //OuttoPutMode();
    }

    /// <summary>
    /// 进入确认模式（如确立方向等），禁用场上单位碰撞，监听输入。
    /// </summary>
    public void IntoConfirmMode(GridCell placedGrid)
    {
        PreSelectGrid = placedGrid;
        CurrentDir = Dir.up; // Reset to default

        SetUnitsRaycastInteractable(false);
        ise.Actions[InputActionId.Confirm] += ConfirmPut;
        ise.Actions[InputActionId.Cancel] += cancel;
        ise.OnMouseTargetChanged += ConfirmTargetChanged;

        // 立即显示默认方向（Dir.up）的范围预览
        CleanColor();
        ShowDirectionalRangePreview();
        PreSelectGrid.SetColorTip(Color3);
        _lastDisplayedDir = CurrentDir; // 同步，避免 ConfirmTargetChanged 首次冗余重绘

        Debug.Log("进入二次确认模式：" + mushroomSO.name + "，默认方向：" + CurrentDir);
    }

    /// <summary>
    /// 退出确认模式。
    /// </summary>
    public void OuttoConfirmMode()
    {
        SetUnitsRaycastInteractable(true);
        ise.Actions[InputActionId.Confirm] -= ConfirmPut;
        ise.Actions[InputActionId.Cancel] -= cancel;
        ise.OnMouseTargetChanged -= ConfirmTargetChanged;
        CleanColor();
    }

    /// <summary>
    /// 在二次确认模式下最终确定。
    /// </summary>
    public void ConfirmPut()
    {
        Debug.Log("[二次确认] 确认放置：" + mushroomSO.name + "，位置：" + PreSelectGrid.Pos + "，方向：" + CurrentDir);

        if (PreSelectGrid == null)
        {
            Debug.LogError("[二次确认] 放置失败：预选格子为 null");
            Services.Get<StateMachine>().ChangeState(new IdleState());
            return;
        }

        if (!canput)
        {
            Debug.Log("[二次确认] 放置失败：资源不足，当前资源：" + runtimeData.currentStore + "，需要：" + mushroomSO.cost);
            Services.Get<StateMachine>().ChangeState(new IdleState());
            return;
        }

        if (incd)
        {
            Debug.Log("[二次确认] 放置失败：冷却中，剩余 " + cdRemaining.ToString("F1") + " 秒");
            Services.Get<StateMachine>().ChangeState(new IdleState());
            return;
        }

        // 扣减资源
        runtimeData.currentStore -= mushroomSO.cost;
        Debug.Log("[二次确认] 扣除资源：" + mushroomSO.cost + "，剩余：" + runtimeData.currentStore);

        // 播放音效
        Services.Get<AudioManager>().play("plant");
        Debug.Log("[二次确认] 播放放置音效：plant");

        // 生成单位
        var unit = Services.Get<UnitService>().CreateUnit(mushroomSO, PreSelectGrid.Pos, CurrentDir);
        Debug.Log("[二次确认] 生成单位：" + (unit != null ? unit.UnitId : "null"));

        // 播报事件
        Services.Get<EventBus>().OnPlant?.Invoke(unit);

        if (unit == null)
        {
            Debug.LogError("[二次确认] 放置失败：生成的实体不是 UnitController");
            Services.Get<StateMachine>().ChangeState(new IdleState());
            return;
        }

        // 开始冷却
        cdRemaining = Mathf.Max(0f, mushroomSO.cd);
        Debug.Log("[二次确认] 进入冷却：" + cdRemaining + " 秒");

        Debug.Log("[二次确认] 放置流程全部完成");

        Services.Get<StateMachine>().ChangeState(new IdleState());
    }

    /// <summary>
    /// 在二次确认模式下鼠标移动时处理的逻辑（如选择方向）。
    /// </summary>
    public void ConfirmTargetChanged(GameObject target)
    {
        if (target == null)
        {
            Debug.Log("[二次确认] 鼠标目标为空，保持当前方向：" + CurrentDir);
            return;
        }

        if (!target.TryGetComponent(out GridCell cell))
        {
            Debug.Log("[二次确认] 鼠标未指向有效格子，保持当前方向：" + CurrentDir);
            return;
        }

        // GridVector 减法 + 隐式转 Vector2Int → ToApproximateDir() 计算方向
        Vector2Int delta = cell.Pos - PreSelectGrid.Pos;
        var newDir = delta.ToApproximateDir();

        if (cell == PreSelectGrid)
        {
            Debug.Log("[二次确认] 鼠标回到预选格子，保持当前方向：" + CurrentDir);
        }
        else if (newDir != CurrentDir)
        {
            CurrentDir = newDir;
            Debug.Log("[二次确认] 方向变更为：" + CurrentDir + "（" + CurrentDir.ToGridVector() + "），鼠标格子：" + cell.Pos + "，预选格子：" + PreSelectGrid.Pos + "，偏移：" + delta);
        }
        else
        {
            Debug.Log("[二次确认] 方向未变：" + CurrentDir + "，鼠标格子：" + cell.Pos);
        }

        // 方向变化时刷新旋转后的范围预览（方向未变时无需重绘，避免残留着色）
        if (CurrentDir != _lastDisplayedDir)
        {
            CleanColor();
            ShowDirectionalRangePreview();
            PreSelectGrid.SetColorTip(Color3);
            _lastDisplayedDir = CurrentDir;
        }
    }
    
    /// <summary>
    /// 进入放置模式：禁用场上单位射线检测，订阅输入事件（确认、取消和鼠标目标改变），并显示相应的UI提示。
    /// </summary>
    public void IntoPutMode()
    {
        SetUnitsRaycastInteractable(false);

        ise.Actions[InputActionId.Confirm]+= put;
        ise.Actions[InputActionId.Cancel]+= cancel;
        ise.OnMouseTargetChanged+= targetchanged;
        Debug.Log("准备放置"+mushroomSO.name);
        SelectUI.SetActive(true);
        sp. ShowGridTip(true);
       // GridCell.ShowGridTipAction.Invoke(true);
    }
    
    /// <summary>
    /// 退出放置模式：恢复场上单位射线检测，取消订阅相关的输入事件，并隐藏和清理UI提示。
    /// </summary>
    public void OuttoPutMode()
    {
        SetUnitsRaycastInteractable(true);

        ise.Actions[InputActionId.Confirm]-= put;
        ise.Actions[InputActionId.Cancel]-= cancel;
        ise.OnMouseTargetChanged-= targetchanged;
        CleanColor();
        if (SelectUI != null)
        {
            SelectUI.SetActive(false);
        }
        sp. ShowGridTip(false);
        //GridCell.ShowGridTipAction.Invoke(false);
        
    }

    /// <summary>
    /// 当鼠标指向目标改变时触发，用于处理并显示要放置在格子上的技能/攻击指示范围。
    /// </summary>
    /// <param name="target">当前鼠标悬停的物体</param>
    public void targetchanged(GameObject target)
    {
        if (target==null)
        {
            CleanColor();
            return;
        }
        if ( target.TryGetComponent(out GridCell cell))
        {
            //设置准备格子·
            ReadyGrid = cell;
            //清理之前的提示
            CleanColor();
            ReadyGrid.SetColorTip(Color1);
            var  map = mushroomSO.Map;
             var color =   Color2;
            //如果有生产类技能，显示生产范围
            foreach (var skill in mushroomSO.Skills)
            {
                var sk=skill as SkillSO;
                if (sk.Type==SkillType.Area)
                {
                    var ska = sk as AuraOutputBuffSO;
                     map = ska.Map;
                     color = Color3;
                     break;
                    //map = sk.Map;
                    //color = Color3;
                    break;
                }
            }
           
            
            //攻击范围
            var grids = tw.GetGridsInMap(ReadyGrid, map);
            foreach (var g in grids)
            {
                if (g is GridCell c)
                {
                    c.SetColorTip(color);
                }
            }
        }
        
    }

    /// <summary>
    /// 清理并重置全图格子的颜色提示。
    /// </summary>
    public void CleanColor()
    {
        foreach (var k in tw.Gridmaps)
        {
            var grid = k.Value as GridCell;
            grid.SetColorTip();
        }
    }

    /// <summary>
    /// 在二次确认模式下，根据当前方向旋转并显示攻击/技能的范围预览。
    /// 逻辑与放置阶段的 targetchanged 一致，但额外对地图做 TransposeMap 旋转。
    /// </summary>
    private void ShowDirectionalRangePreview()
    {
        if (tw == null)
        {
            tw = Services.Get<TilemapWorld>();
            if (tw == null)
            {
                Debug.LogWarning("[二次确认] ShowDirectionalRangePreview：无法获取 TilemapWorld");
                return;
            }
        }

        // 确定要显示的地图和颜色（优先级：Area技能 > 普通攻击范围）
        SparseGridIntMapRef mapRef = mushroomSO.Map;
        Color rangeColor = Color2;

        foreach (var obj in mushroomSO.Skills)
        {
            var sk = obj as SkillSO;
            if (sk != null && sk.Type == SkillType.Area)
            {
                var ska = sk as AuraOutputBuffSO;
                if (ska != null && ska.Map != null)
                {
                    mapRef = ska.Map;
                    rangeColor = Color3;
                    break;
                }
            }
        }

        // 根据当前方向旋转地图
        var rotatedMap = CurrentDir.TransposeMap(mapRef.inline);

        // 构造临时 SparseGridIntMapRef 供 GetGridsInMap 使用
        var tempRef = new SparseGridIntMapRef();
        tempRef.inline = rotatedMap;

        var grids = tw.GetGridsInMap(PreSelectGrid, tempRef);
        int count = 0;
        foreach (var g in grids)
        {
            if (g is GridCell c)
            {
                c.SetColorTip(rangeColor);
                count++;
            }
        }

        Debug.Log("[二次确认] 显示旋转范围预览：方向=" + CurrentDir + "（" + CurrentDir.ToGridVector() + "），格子数=" + count);
    }

    /// <summary>
    /// 当指针悬停进入本UI时触发，显示具体的详情UI。
    /// </summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        dc.ShowDetail(id);
    }

    /// <summary>
    /// 当指针悬停离开本UI时触发，隐藏详情UI。
    /// </summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        dc.UnitdetailUI.SetActive(false);
    }

}