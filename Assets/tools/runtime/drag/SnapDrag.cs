using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using DG.Tweening;

/// <summary>
/// 通用“拖拽 + 吸附”组件（基于 drag 基类）。
/// 
/// 工作方式（高层流程）：
/// 1) BeginDrag：打断任何正在播放的吸附/返回动画，进入可拖拽状态。
/// 2) Drag：调用基类移动；同时计算当前离自己最近且可接收的 DragTarget（只做选择，不会改层级）。
/// 3) EndDrag：如果存在 currentTarget -> 吸附；否则（可选）回到 BeginDrag 记录的 originalParent/originalPosition。
/// 
/// 设计选择：
/// - “目标接收”在动画完成后才调用 target.Accept(this)，避免动画中途目标列表先占位。
/// - Tween 可随时被 Kill（再次开始拖拽、对象禁用/销毁），避免残留状态。
/// </summary>
public class SnapDrag : drag
{
    [Header("Snap")]
    [Min(0f)]
    [Tooltip("吸附距离（屏幕像素）。若 DragTarget.snapDistance > 0 则优先使用目标自己的距离。")]
    public float snapDistance = 80f;

    [Min(0.01f)]
    [Tooltip("吸附/返回动画时长（秒）。")] 
    public float snapDuration = 0.15f;

    [Tooltip("吸附/返回动画缓动曲线。")]
    public Ease snapEase = Ease.OutCubic;

    [Tooltip("松手时没有目标，是否回到开始拖拽时记录的 originalParent/originalPosition。")]
    public bool returnToOriginal = true;

    [Header("Targets")]
    [Tooltip("可吸附目标列表。留空则在启用时自动 FindObjectsOfType<DragTarget>()。")]
    public List<DragTarget> targets = new List<DragTarget>();

    [Header("Events")]
    [Tooltip("拖拽开始（在 base.OnBeginDrag 之后触发）。")]
    public UnityEvent<SnapDrag> onDragBegin = new UnityEvent<SnapDrag>();
    [Tooltip("拖拽结束（在吸附/返回逻辑执行后触发）。")]
    public UnityEvent<SnapDrag> onDragEnd = new UnityEvent<SnapDrag>();

    [Tooltip("准备吸附到目标（开始播放 tween 前触发）。")]
    public UnityEvent<SnapDrag, DragTarget> onSnapStarted = new UnityEvent<SnapDrag, DragTarget>();
    [Tooltip("吸附成功（动画完成或瞬移后触发）。")]
    public UnityEvent<SnapDrag, DragTarget> onSnapSucceeded = new UnityEvent<SnapDrag, DragTarget>();
    [Tooltip("吸附失败（EndDrag 时没有目标，或目标不可接收）。")]
    public UnityEvent<SnapDrag, DragTarget> onSnapFailed = new UnityEvent<SnapDrag, DragTarget>();

    [Header("Debug")]
    [Tooltip("开启后在控制台输出吸附/返回的关键坐标，便于排查起点跳动问题")]
    public bool debugLogs = false;

    // Drag 过程中实时更新的“候选目标”（不会立刻接收/改层级）
    private DragTarget currentTarget;

    // 当前吸附/返回动画句柄（一个就够用）。
    private Tween moveTween;

    // 当前已被哪个目标“确认接收”（用于离开时从旧目标列表移除）
    private DragTarget acceptedTarget;

    protected override void Start()
    {
        base.Start();
        RefreshTargetsIfNeeded();
    }

    private void OnEnable()
    {
        // 典型用法：目标列表不手动配置时，让组件开箱即用。
        RefreshTargetsIfNeeded();
    }

    private void OnDisable()
    {
        // 防止对象 disable 后 tween 仍在跑导致 MissingReference。
        KillTween();
    }

    private void OnDestroy()
    {
        KillTween();
    }

    /// <summary>
    /// targets 为空时自动查找全场景 DragTarget。
    /// 注意：这是最简单的“开箱即用”策略；如果你的目标是动态生成/启用/禁用，
    /// 建议你在外部自己维护 targets 列表。
    /// </summary>
    private void RefreshTargetsIfNeeded()
    {
        if (targets != null && targets.Count > 0) return;
        targets = new List<DragTarget>(FindObjectsOfType<DragTarget>());
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        // 开始拖拽前先打断任何正在播放的吸附/返回动画。
        KillTween();

        // 若上一次已被某个目标接收，开始新拖拽时应从旧目标释放
        ReleaseFromAcceptedTarget();

        // 清空候选目标，避免沿用上一次拖拽的结果。
        currentTarget = null;

        // 基类会记录 originalPosition/originalParent/originalSiblingIndex，并把物体提到 Canvas 上等。
        base.OnBeginDrag(eventData);

        onDragBegin?.Invoke(this);
    }

    public override void OnDrag(PointerEventData eventData)
    {
        // 正在播放吸附/返回动画时，不允许继续拖（否则会抢位置）。
        if (moveTween != null && moveTween.IsActive()) return;

        // 基类负责把 rectTransform 跟随鼠标。
        base.OnDrag(eventData);

        if (!canDrag || rectTransform == null) return;

        // 每帧重新选择最近且可接收的目标。
        currentTarget = FindBestTarget();
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);

        // 松手后：若有目标就吸附；否则（可选）回原位。
        if (currentTarget != null)
        {
            SnapToTarget(currentTarget, true);
        }
        else
        {
            onSnapFailed?.Invoke(this, null);
            if (returnToOriginal) ReturnToOriginal(true);
        }

        onDragEnd?.Invoke(this);
    }

    /// <summary>
    /// 选择策略：
    /// - 使用屏幕空间距离（像素）计算
    /// - 选“距离最近且 <= threshold”的那个目标
    /// - threshold 优先用 DragTarget.snapDistance（>0）否则用本组件 snapDistance
    /// </summary>
    private DragTarget FindBestTarget()
    {
        if (targets == null) return null;

        Camera cam = canvas != null ? canvas.worldCamera : null;
        Vector2 myScreenPos = RectTransformUtility.WorldToScreenPoint(cam, rectTransform.position);

        DragTarget best = null;
        float bestDist = float.MaxValue;

        for (int i = 0; i < targets.Count; i++)
        {
            DragTarget t = targets[i];
            if (t == null || !t.isActiveAndEnabled) continue;
            if (!t.CanAcceptDrag(this)) continue;

            Vector2 tScreenPos = RectTransformUtility.WorldToScreenPoint(cam, t.transform.position);
            float dist = Vector2.Distance(myScreenPos, tScreenPos);
            float threshold = t.snapDistance > 0 ? t.snapDistance : snapDistance;

            if (dist <= threshold && dist < bestDist)
            {
                bestDist = dist;
                best = t;
            }
        }

        return best;
    }

    /// <summary>
    /// 立即或动画吸附到目标。
    /// 
    /// 注意：
    /// - 这里会先 SetParent 到目标容器下（本地坐标系马上切换），然后 tween anchoredPosition 到目标落点。
    /// - target.Accept(this) 在动画完成/瞬移后调用，用于真正“占位/计数”。
    /// </summary>
    public void SnapToTarget(DragTarget target, bool animate)
    {
        if (target == null) return;

        // 二次校验（防止 Drag 中目标可接收、EndDrag 时又满了）。
        if (!target.CanAcceptDrag(this))
        {
            onSnapFailed?.Invoke(this, target);
            if (returnToOriginal) ReturnToOriginal(animate);
            return;
        }

        KillTween();
        onSnapStarted?.Invoke(this, target);

        // 切换到新目标前，先从旧目标释放（避免列表残留/重复占位）
        ReleaseFromAcceptedTarget();

        // ----- 关键：修复“动画起始点不合理” -----
        // SetParent 会改变 anchoredPosition 的坐标系，导致一帧内位置跳变。
        // 解决：先记住当前世界坐标，再 SetParent，然后把世界坐标换算成新父级下的 anchoredPosition 作为 tween 起点。
        Vector3 worldPosBefore = rectTransform.position;

        transform.SetParent(target.transform, false);
        transform.SetAsLastSibling();

        Vector2 startAnchored;
        if (!TryWorldToAnchoredPosition(rectTransform, worldPosBefore, out startAnchored))
        {
            startAnchored = rectTransform.anchoredPosition;
        }
        rectTransform.anchoredPosition = startAnchored;

        Vector2 targetPos = target.GetSnapAnchoredPosition();

        if (debugLogs)
        {
            Debug.Log($"[SnapDrag] Snap start rt={name} worldBefore={worldPosBefore} startAnchored={startAnchored} targetAnchored={targetPos} target={target.name}");
        }

        if (!animate)
        {
            rectTransform.anchoredPosition = targetPos;
            target.Accept(this);
            acceptedTarget = target;
            onSnapSucceeded?.Invoke(this, target);
            return;
        }

        moveTween = DOTween.Sequence()
            .SetUpdate(true)
            .Append(
                DOTween.To(
                        () => rectTransform.anchoredPosition,
                        v => rectTransform.anchoredPosition = v,
                        targetPos,
                        snapDuration)
                    .SetEase(snapEase))
            .OnComplete(() =>
            {
                rectTransform.anchoredPosition = targetPos;
                target.Accept(this);
                acceptedTarget = target;
                onSnapSucceeded?.Invoke(this, target);
            });
    }

    /// <summary>
    /// 返回到 base.OnBeginDrag 记录的原父级与 anchoredPosition。
    /// </summary>
    public void ReturnToOriginal(bool animate)
    {
        if (originalParent == null) return;

        KillTween();

        // 返回原位意味着“离开目标”，所以要从已接收目标释放
        ReleaseFromAcceptedTarget();

        Vector3 worldPosBefore = rectTransform.position;

        transform.SetParent(originalParent, false);
        transform.SetSiblingIndex(originalSiblingIndex);

        Vector2 startAnchored;
        if (!TryWorldToAnchoredPosition(rectTransform, worldPosBefore, out startAnchored))
        {
            startAnchored = rectTransform.anchoredPosition;
        }
        rectTransform.anchoredPosition = startAnchored;

        if (debugLogs)
        {
            Debug.Log($"[SnapDrag] Return start rt={name} worldBefore={worldPosBefore} startAnchored={startAnchored} targetAnchored={originalPosition}");
        }

        if (!animate)
        {
            rectTransform.anchoredPosition = originalPosition;
            return;
        }

        moveTween = DOTween.To(
                () => rectTransform.anchoredPosition,
                v => rectTransform.anchoredPosition = v,
                originalPosition,
                snapDuration)
            .SetUpdate(true)
            .SetEase(snapEase)
            .OnComplete(() => rectTransform.anchoredPosition = originalPosition);
    }

    private void ReleaseFromAcceptedTarget()
    {
        if (acceptedTarget == null) return;

        // 目标可能已销毁/禁用
        if (acceptedTarget != null)
        {
            acceptedTarget.Remove(this);
        }

        acceptedTarget = null;
    }

    /// <summary>
    /// 将 RectTransform 当前的“世界坐标点”换算成其父级坐标系下的 anchoredPosition。
    /// 用于在 SetParent 后把视觉位置保持不变，从而让 tween 的起点合理。
    /// </summary>
    private static bool TryWorldToAnchoredPosition(RectTransform rt, Vector3 worldPos, out Vector2 anchoredPos)
    {
        anchoredPos = default;
        if (rt == null) return false;

        RectTransform parentRt = rt.parent as RectTransform;
        if (parentRt == null) return false;

        Canvas canvas = rt.GetComponentInParent<Canvas>();
        Camera cam = canvas != null ? canvas.worldCamera : null;

        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(cam, worldPos);
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRt, screenPos, cam, out localPoint))
        {
            return false;
        }

        // localPoint 是父级的局部坐标点；当 pivot 为中心且无额外偏移时，它等价于 anchoredPosition。
        // 对绝大多数 UI Drag 场景足够稳定；若你的布局/锚点更复杂，可在此处改为更精确的换算。
        anchoredPos = localPoint;
        return true;
    }

    /// <summary>
    /// 打断正在进行的动画。
    /// 说明：Kill(false) 不会触发 OnComplete；适用于“用户又开始拖了”等场景。
    /// </summary>
    private void KillTween()
    {
        if (moveTween != null && moveTween.IsActive())
        {
            moveTween.Kill(false);
        }
        moveTween = null;
    }
}
