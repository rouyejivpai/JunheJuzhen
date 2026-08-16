using DG.Tweening;
using UnityEngine;

public class PopupPanel : MonoBehaviour
{
    [Header("动画设置")]
    [SerializeField] private SlideDirection direction = SlideDirection.Bottom;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private bool playOnEnable = true; // 新增：控制是否激活时执行动画
   // [SerializeField] private Ease easeType = Ease.OutQuad;
    
    private RectTransform rectTransform;
    private Vector2 targetPos;
    private Vector2 hiddenPos;
    private bool isInitialized = false;
    
    public enum SlideDirection
    {
        Bottom, Right, Top, Left
    }
    
    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    
    void OnEnable()
    {
        // 每次激活时重新计算位置（防止画布大小改变）
        if (!isInitialized)
        {
            InitializePositions();
            isInitialized = true;
        }
        
        if (playOnEnable)
        {
            play();
        }
        else
        {
            // 直接设置到目标位置
            rectTransform.anchoredPosition = targetPos;
        }
    }

    public void play()
    {  // 重置位置并播放滑入动画
        rectTransform.anchoredPosition = hiddenPos;
        rectTransform.DOAnchorPos(targetPos, duration).SetEase(Ease.OutBack,0.5f).SetUpdate(true);


    }
    void OnDisable()
    {
        // 停止正在进行的动画，防止残留
        rectTransform.DOKill();
    }
    
    void InitializePositions()
    {
        targetPos = rectTransform.anchoredPosition;
        hiddenPos = GetHiddenPosition();
    }
    
    private Vector2 GetHiddenPosition()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return targetPos;
        
        Rect canvasRect = canvas.GetComponent<RectTransform>().rect;
        Vector2 pos = targetPos;
        float width = rectTransform.rect.width;
        float height = rectTransform.rect.height;
        
        switch (direction)
        {
            case SlideDirection.Bottom:
                pos.y = targetPos.y - canvasRect.height - height;
                break;
            case SlideDirection.Top:
                pos.y = targetPos.y + canvasRect.height + height;
                break;
            case SlideDirection.Right:
                pos.x = targetPos.x + canvasRect.width + width;
                break;
            case SlideDirection.Left:
                pos.x = targetPos.x - canvasRect.width - width;
                break;
        }
        return pos;
    }
}