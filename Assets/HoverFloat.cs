using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class HoverFloat : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("视觉物体（上浮的UI物体）")]
    [SerializeField] public RectTransform visualTarget;
    
    [Header("浮动参数")]
    [SerializeField] private float floatOffset = 20f;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private Ease easeType = Ease.OutQuad;
    
    private Vector2 originalPosition;
    private Tween currentTween;
    
    private void Awake()
    {
        if (visualTarget == null)
            visualTarget = GetComponent<RectTransform>();
        
        originalPosition = visualTarget.anchoredPosition;
    }
    
    private void OnDisable()
    {
        currentTween?.Kill();
        visualTarget.anchoredPosition = originalPosition;
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        currentTween?.Kill();
        currentTween = visualTarget.DOAnchorPosY(originalPosition.y + floatOffset, duration)
            .SetEase(easeType);
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        currentTween?.Kill();
        currentTween = visualTarget.DOAnchorPosY(originalPosition.y, duration)
            .SetEase(easeType);
    }
}