using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 通用“吸附目标”组件。
/// 
/// 职责：
/// - 判断一个 SnapDrag 是否可以被接收（容量/重复等规则）
/// - 提供吸附落点（anchoredPosition）
/// - 在 SnapDrag 动画完成后，真正确认接收（Accept）
/// 
/// 注意：
/// - CanAcceptDrag 必须是“纯判断”，不要在里面改状态；否则 Drag 阶段每帧调用会产生副作用。
/// - 预览是可选的：这里只对同物体上的 UI Graphic 变色，避免引入与具体项目强绑定的表现逻辑。
/// </summary>
public class DragTarget : MonoBehaviour
{
    [Header("Accept")]
    [Tooltip("是否允许接收拖拽物。")]
    public bool canAcceptDrag = true;

    [Tooltip("容量：0 表示不限制；>0 表示最多允许接收多少个 SnapDrag。")]
    public int capacity = 1;

    [Tooltip("是否允许同一个 SnapDrag 重复被接收（一般为 false）。")]
    public bool allowDuplicates = false;

    [Header("Snap")]
    [Tooltip("吸附距离（屏幕像素）。<= 0 时由 SnapDrag 使用自身的 snapDistance。")]
    public float snapDistance = 0f;

    [Tooltip("目标容器内的落点（anchoredPosition）。默认 (0,0) 表示居中。")]
    public Vector2 snapAnchoredPosition = Vector2.zero;

    [Header("Preview (Optional)")]
    [Tooltip("是否启用预览高亮。")]
    public bool showPreview = true;

    [Tooltip("预览高亮颜色（仅当同物体上存在 UI Graphic 时生效）。")]
    public Color previewColor = new Color(1f, 1f, 0f, 0.35f);

    [Header("Events")]
    [Tooltip("当某个 SnapDrag 被最终确认接收时触发（动画完成/瞬移后）。")]
    public UnityEvent<GameObject> OnItemAccepted;

    [Tooltip("当某个 SnapDrag 被移除时触发。")]
    public UnityEvent<GameObject> OnItemRemoved;

    // 当前已接收的拖拽物列表（用于容量/重复判断）。
    // 约定：外部请把它当作“只读视图”使用；如需变更请调用 Accept/Remove。
    public readonly List<SnapDrag> acceptedItems = new List<SnapDrag>();

    // 可选的“预览高亮”实现：拿到同物体上的 Graphic（Image/Text/TMPUGUI 等）并改颜色。
    private Graphic graphic;
    private Color? originalGraphicColor;

    private void Awake()
    {
        graphic = GetComponent<Graphic>();
        if (graphic != null) originalGraphicColor = graphic.color;
    }

    /// <summary>
    /// 判断是否可以接收（纯判断）。
    /// </summary>
    public bool CanAcceptDrag(SnapDrag item)
    {
        if (!canAcceptDrag || item == null) return false;
        if (!allowDuplicates && acceptedItems.Contains(item)) return false;
        if (capacity > 0 && acceptedItems.Count >= capacity) return false;
        return true;
    }

    /// <summary>
    /// 提供吸附落点。SnapDrag 会把自己 SetParent 到本 transform 下，然后把 anchoredPosition tween 到该值。
    /// </summary>
    public Vector2 GetSnapAnchoredPosition() => snapAnchoredPosition;

    /// <summary>
    /// 真正确认接收（由 SnapDrag 在动画结束/瞬移后调用）。
    /// 这样设计是为了避免拖拽过程中每帧尝试“预占位”导致容量统计混乱。
    /// </summary>
    public void Accept(SnapDrag item)
    {
        if (!CanAcceptDrag(item)) return;

        acceptedItems.Add(item);
        HidePreview();
        OnItemAccepted?.Invoke(item.gameObject);
    }

    /// <summary>
    /// 从目标中移除一个拖拽物（如果你需要“拿走/腾位”逻辑，可以在外部调用）。
    /// </summary>
    public void Remove(SnapDrag item)
    {
        if (item == null) return;

        // Remove 可能被多次调用（例如 BeginDrag 时释放、ReturnToOriginal 时释放），所以这里保持幂等。
        if (acceptedItems.Remove(item))
        {
            OnItemRemoved?.Invoke(item.gameObject);
        }
    }

    /// <summary>
    /// 显示预览高亮（可选）。注意：目前 SnapDrag 没有自动调用它，避免强绑定表现。
    /// 你可以在自己的逻辑里（或在 SnapDrag.OnDrag 里）调用 ShowPreview/HidePreview 来做交互提示。
    /// </summary>
    public void ShowPreview()
    {
        if (!showPreview) return;
        if (graphic == null) return;
        graphic.color = previewColor;
    }

    /// <summary>
    /// 取消预览高亮。
    /// </summary>
    public void HidePreview()
    {
        if (graphic == null) return;
        if (originalGraphicColor.HasValue) graphic.color = originalGraphicColor.Value;
    }
}
