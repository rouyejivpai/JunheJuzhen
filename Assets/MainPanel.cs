using UnityEngine;
using DG.Tweening;

public class MainPanel : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject studioLogo;
    public GameObject gameLogo;
    public GameObject blackBackground;
    public GameObject background;
    public GameObject decorativeElement;
    public GameObject button1;
    public GameObject button2;
    public GameObject button3;

    private static bool _hasPlayedIntro;

    private void OnEnable()
    {
        if (background == null) return;

        if (_hasPlayedIntro)
        {
            // 如果已经播放过，直接设置最终状态
            SetAlpha(studioLogo, 0f);
            SetAlpha(gameLogo, 0f);
            SetAlpha(blackBackground, 0f);

            SetAlpha(background, 1f);
            background.transform.localScale = Vector3.one;

            SetAlpha(decorativeElement, 1f);
            SetAlpha(button1, 1f);
            SetAlpha(button2, 1f);
            SetAlpha(button3, 1f);
            return;
        }

        // 初始化背景图放大状态
        background.transform.localScale = Vector3.one * 1.5f;
        SetAlpha(background, 0f);

        // 初始化其他元素的透明度为0
        SetAlpha(studioLogo, 0f);
        SetAlpha(gameLogo, 0f);
        SetAlpha(decorativeElement, 0f);
        SetAlpha(button1, 0f);
        SetAlpha(button2, 0f);
        SetAlpha(button3, 0f);

        // 初始化黑色背景为完全不透明
        SetAlpha(blackBackground, 1f);

        Sequence seq = DOTween.Sequence();

        // 工作室Logo渐显、停留、渐隐
        seq.Append(GetOrAddCanvasGroup(studioLogo).DOFade(1f, 1f));
        seq.AppendInterval(0.5f);
        seq.Append(GetOrAddCanvasGroup(studioLogo).DOFade(0f, 1f));

        // 游戏Logo渐显、停留、渐隐
        seq.Append(GetOrAddCanvasGroup(gameLogo).DOFade(1f, 1f));
        seq.AppendInterval(0.5f);
        seq.Append(GetOrAddCanvasGroup(gameLogo).DOFade(0f, 1f));

        // 黑色背景渐隐，同时主背景图显示并缓动缩小
        seq.Append(GetOrAddCanvasGroup(blackBackground).DOFade(0f, 0.5f));
        seq.Join(GetOrAddCanvasGroup(background).DOFade(1f, 0.5f));
        seq.Join(background.transform.DOScale(Vector3.one, 1f).SetEase(Ease.OutQuad));
        
        seq.OnComplete(() =>
        {
            FadeIn(decorativeElement, 0.5f);
            FadeIn(button1, 0.5f);
            FadeIn(button2, 0.5f);
            FadeIn(button3, 0.5f);
            _hasPlayedIntro = true; // 标记动画已播放
        });
    }

    private CanvasGroup GetOrAddCanvasGroup(GameObject obj)
    {
        if (obj == null) return null;
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();
        return cg;
    }

    private void SetAlpha(GameObject obj, float alpha)
    {
        if (obj == null) return;
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();
        cg.alpha = alpha;
    }

    private void FadeIn(GameObject obj, float duration)
    {
        if (obj == null) return;
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();
        cg.DOFade(1f, duration);
    }
}
