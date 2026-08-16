using UnityEngine;

public class Letterboxer : MonoBehaviour
{
    public float targetAspect = 16f / 9f;  // 目标宽高比
    
    void Start()
    {
        // 设置为无边框全屏
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        
        // 计算并应用黑边
        AdjustLetterbox();
    }
    
    void AdjustLetterbox()
    {
        float currentAspect = (float)Screen.width / Screen.height;
        float aspectRatio = targetAspect / currentAspect;
        
        // 创建黑边效果
        Camera mainCam = Camera.main;
        Rect rect = mainCam.rect;
        
        if (aspectRatio < 1f)
        {
            // 屏幕比16:9更宽 → 左右黑边
            float width = aspectRatio;
            rect.width = width;
            rect.x = (1f - width) / 2f;
            rect.height = 1f;
            rect.y = 0;
        }
        else if (aspectRatio > 1f)
        {
            // 屏幕比16:9更高 → 上下黑边
            float height = 1f / aspectRatio;
            rect.height = height;
            rect.y = (1f - height) / 2f;
            rect.width = 1f;
            rect.x = 0;
        }
        else
        {
            // 完美16:9 → 无黑边
            rect = new Rect(0, 0, 1, 1);
        }
        
        mainCam.rect = rect;
    }
}