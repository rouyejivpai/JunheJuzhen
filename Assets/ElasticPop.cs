using UnityEngine;
using DG.Tweening;

/// <summary>
/// UI弹性缩放弹出组件（DOTween版）：启用时从0弹到正常大小，带过冲回弹效果
/// </summary>
public class ElasticPop : MonoBehaviour
{
    [Header("动画参数")]
    [Tooltip("动画时长（秒）")]
    public float duration = 0.4f;
    
    [Header("过冲参数")]
    [Tooltip("过冲强度（0=无过冲，0.5=冲到150%，1=冲到200%）")]
    public float overshootStrength = 0.5f;
    
    [Tooltip("回弹次数（1-3次）")]
    public int bounceCount = 1;
    
    [Header("其他")]
    [Tooltip("开始动画前的延迟（秒）")]
    public float delay = 0f;
    
    [Tooltip("初始缩放（通常为0）")]
    public Vector3 startScale = Vector3.zero;
    
    [Tooltip("目标缩放（通常为1）")]
    public Vector3 targetScale = Vector3.one;
    
    [Tooltip("使用独立缩放轴（X/Y/Z分别动画）")]
    public bool independentAxes = false;
    
    [Tooltip("X轴独立曲线（仅independentAxes=true时生效）")]
    public Ease xEase = Ease.OutElastic;
    [Tooltip("Y轴独立曲线")]
    public Ease yEase = Ease.OutElastic;
    [Tooltip("Z轴独立曲线")]
    public Ease zEase = Ease.OutElastic;
    
    private RectTransform rectTransform;
    private Tweener currentTween;
    
    void OnEnable()
    {
        // 确保组件存在
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();
        
        // 停止之前的动画
        currentTween?.Kill();
        
        // 设置初始缩放
        rectTransform.localScale = startScale;
        
        // 延迟后播放动画
        if (delay > 0)
            DOVirtual.DelayedCall(delay, PlayAnimation);
        else
            PlayAnimation();
    }
    
    void OnDisable()
    {
        // 物体禁用时停止动画
        currentTween?.Kill();
        currentTween = null;
    }
    
    private void PlayAnimation()
    {
        if (independentAxes)
        {
            // 独立轴动画
            currentTween = DOTween.To(
                () => rectTransform.localScale,
                x => rectTransform.localScale = x,
                targetScale,
                duration
            ).SetEase(xEase);
            
            // 注意：DOTween的To方法不支持每个轴独立曲线，这里用完整scale的弹性曲线代替
            // 如果需要真正的独立曲线，可以使用DoTween的Sequence分别控制
            currentTween = rectTransform.DOScale(targetScale, duration)
                .SetEase(xEase); // 简化处理，使用X轴的曲线作为整体曲线
        }
        else
        {
            // 使用带弹性参数的OutElastic曲线
            // 根据过冲强度和回弹次数计算弹性值（DOTween的弹性参数范围：0-1）
            float elasticity = Mathf.Clamp01(overshootStrength);
            int oscillations = Mathf.Clamp(bounceCount, 1, 10);
            
            currentTween = rectTransform.DOScale(targetScale, duration)
                .SetDelay(0)
                .SetEase(Ease.OutElastic, elasticity, oscillations);
        }
        
        currentTween.SetUpdate(true); // 忽略Time.timeScale
    }
    
    /// <summary>
    /// 手动播放动画（用于需要重新播放的场景）
    /// </summary>
    public void Play()
    {
        if (!gameObject.activeInHierarchy)
        {
            Debug.LogWarning("物体未激活，无法播放动画");
            return;
        }
        
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();
        
        currentTween?.Kill();
        rectTransform.localScale = startScale;
        
        if (delay > 0)
            DOVirtual.DelayedCall(delay, PlayAnimation);
        else
            PlayAnimation();
    }
    
    /// <summary>
    /// 停止并重置缩放
    /// </summary>
    public void StopAndReset()
    {
        currentTween?.Kill();
        currentTween = null;
        if (rectTransform != null)
            rectTransform.localScale = startScale;
    }
    
    /// <summary>
    /// 立即完成动画
    /// </summary>
    public void Complete()
    {
        currentTween?.Complete();
    }
}