using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

/// <summary>
/// UI透明度忽明忽暗效果组件
/// </summary>
public class UIBreathingEffect : MonoBehaviour
{
    [Header("目标图片组件（可选）")]
    [Tooltip("如果不设置，会自动获取或添加Image组件")]
    public Image targetImage;
    
    [Header("目标文本组件（可选）")]
    [Tooltip("如果需要同时控制文本透明度")]
    public Text targetText;
    
    [Header("参数设置")]
    [Tooltip("淡出时的最小透明度")]
    [Range(0f, 1f)]
    public float minAlpha = 0.2f;
    
    [Tooltip("淡入时的最大透明度")]
    [Range(0f, 1f)]
    public float maxAlpha = 1f;
    
    [Tooltip("一个完整呼吸周期的时间（秒）")]
    public float duration = 2f;
    
    [Tooltip("是否在启动时自动开始")]
    public bool autoStart = true;
    
    [Tooltip("循环类型")]
    public LoopType loopType = LoopType.Yoyo;
    
    [Header("高级设置")]
    [Tooltip("是否从最小透明度开始")]
    public bool startFromMinAlpha = false;
    
    [Tooltip("延迟开始时间（秒）")]
    public float startDelay = 0f;
    
    [Tooltip("是否使用UnscaledTime（不受Time.timeScale影响）")]
    public bool useUnscaledTime = false;
    
    private Graphic[] graphics;
    private Tween currentTween;
    private CanvasGroup canvasGroup;
    private bool isBreathing = false;
    
    void Awake()
    {
        // 获取或添加必要的组件
        InitializeComponents();
    }
    
    void Start()
    {
        if (autoStart)
        {
            if (startDelay > 0)
                Invoke("StartBreathing", startDelay);
            else
                StartBreathing();
        }
    }
    
    /// <summary>
    /// 初始化组件
    /// </summary>
    private void InitializeComponents()
    {
        // 如果没有指定目标图片，自动获取或添加
        if (targetImage == null)
        {
            targetImage = GetComponent<Image>();
            if (targetImage == null)
                targetImage = gameObject.AddComponent<Image>();
        }
        
        // 获取所有Graphic组件（支持Image、Text、RawImage等）
        graphics = GetComponents<Graphic>();
        
        // 获取或添加CanvasGroup（用于控制整体透明度）
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null && graphics.Length == 0)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        // 设置初始透明度
        float startAlpha = startFromMinAlpha ? minAlpha : maxAlpha;
        SetAlpha(startAlpha);
    }
    
    /// <summary>
    /// 开始呼吸效果
    /// </summary>
    public void StartBreathing()
    {
        if (isBreathing)
            StopBreathing();
        
        isBreathing = true;
        PlayBreathingAnimation();
    }
    
    /// <summary>
    /// 播放呼吸动画
    /// </summary>
    private void PlayBreathingAnimation()
    {
        if (!isBreathing) return;
        
        // 获取当前透明度作为起始值
        float currentAlpha = GetCurrentAlpha();
        float startAlpha = startFromMinAlpha ? minAlpha : currentAlpha;
        float targetAlpha = startFromMinAlpha ? maxAlpha : minAlpha;
        
        // 如果已经达到目标值，从当前值开始
        if (Mathf.Approximately(currentAlpha, maxAlpha))
        {
            startAlpha = maxAlpha;
            targetAlpha = minAlpha;
        }
        else if (Mathf.Approximately(currentAlpha, minAlpha))
        {
            startAlpha = minAlpha;
            targetAlpha = maxAlpha;
        }
        
        // 创建动画序列
        Sequence sequence = DOTween.Sequence();
        
        // 添加透明度变化
        Tween alphaTween = DOTween.To(
            () => startAlpha,
            x => SetAlpha(x),
            targetAlpha,
            duration / 2f
        );
        
        if (useUnscaledTime)
            alphaTween.SetUpdate(true);
        
        sequence.Append(alphaTween);
        
        // 循环播放
        sequence.SetLoops(-1, loopType);
        
        currentTween = sequence;
        currentTween.Play();
    }
    
    /// <summary>
    /// 停止呼吸效果
    /// </summary>
    public void StopBreathing()
    {
        if (currentTween != null && currentTween.IsActive())
        {
            currentTween.Kill();
            currentTween = null;
        }
        isBreathing = false;
    }
    
    /// <summary>
    /// 暂停呼吸效果
    /// </summary>
    public void PauseBreathing()
    {
        if (currentTween != null && currentTween.IsActive())
            currentTween.Pause();
    }
    
    /// <summary>
    /// 恢复呼吸效果
    /// </summary>
    public void ResumeBreathing()
    {
        if (currentTween != null && currentTween.IsActive())
            currentTween.Play();
    }
    
    /// <summary>
    /// 设置透明度
    /// </summary>
    private void SetAlpha(float alpha)
    {
        // 通过CanvasGroup控制（如果存在）
        if (canvasGroup != null)
        {
            canvasGroup.alpha = alpha;
            return;
        }
        
        // 通过各个Graphic组件控制
        foreach (Graphic graphic in graphics)
        {
            if (graphic != null)
            {
                Color color = graphic.color;
                color.a = alpha;
                graphic.color = color;
            }
        }
        
        // 单独控制指定的图片或文本
        if (targetImage != null && !System.Array.Exists(graphics, g => g == targetImage))
        {
            Color color = targetImage.color;
            color.a = alpha;
            targetImage.color = color;
        }
        
        if (targetText != null && !System.Array.Exists(graphics, g => g == targetText))
        {
            Color color = targetText.color;
            color.a = alpha;
            targetText.color = color;
        }
    }
    
    /// <summary>
    /// 获取当前透明度
    /// </summary>
    private float GetCurrentAlpha()
    {
        if (canvasGroup != null)
            return canvasGroup.alpha;
        
        if (graphics != null && graphics.Length > 0 && graphics[0] != null)
            return graphics[0].color.a;
        
        if (targetImage != null)
            return targetImage.color.a;
        
        if (targetText != null)
            return targetText.color.a;
        
        return 1f;
    }
    
    /// <summary>
    /// 动态改变参数并重新开始动画
    /// </summary>
    public void UpdateParameters(float newMinAlpha, float newMaxAlpha, float newDuration)
    {
        minAlpha = Mathf.Clamp01(newMinAlpha);
        maxAlpha = Mathf.Clamp01(newMaxAlpha);
        duration = Mathf.Max(0.1f, newDuration);
        
        if (isBreathing)
        {
            StartBreathing();
        }
    }
    
    /// <summary>
    /// 立即设置透明度并停止动画
    /// </summary>
    public void SetAlphaImmediately(float alpha)
    {
        StopBreathing();
        SetAlpha(Mathf.Clamp01(alpha));
    }
    
    void OnDestroy()
    {
        StopBreathing();
    }
    
    void OnDisable()
    {
        if (currentTween != null && currentTween.IsActive())
            currentTween.Pause();
    }
    
    void OnEnable()
    {
        if (isBreathing && currentTween != null && currentTween.IsActive())
            currentTween.Play();
        else if (isBreathing && autoStart)
            StartBreathing();
    }
}