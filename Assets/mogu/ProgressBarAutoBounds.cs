using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[ExecuteAlways]
public class ProgressBarAutoBounds : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    private MaterialPropertyBlock _propBlock;
    private Sprite _lastSprite;

    private static readonly int MinY = Shader.PropertyToID("_MinY");
    private static readonly int MaxY = Shader.PropertyToID("_MaxY");

    void OnEnable()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _propBlock = new MaterialPropertyBlock();
    }

    void LateUpdate()
    {
        if (_spriteRenderer == null || _spriteRenderer.sprite == null) return;

        // 只有当图片发生变化时才重新计算和传递，节省性能
        if (_spriteRenderer.sprite != _lastSprite || !Application.isPlaying)
        {
            _lastSprite = _spriteRenderer.sprite;
            UpdateShaderBounds();
        }
    }

    private void UpdateShaderBounds()
    {
        Sprite sprite = _spriteRenderer.sprite;
        
        // 获取此 Sprite 的四边形 UV 范围
        Vector2[] uvs = sprite.uv;
        if (uvs.Length == 0) return;

        float minY = float.MaxValue;
        float maxY = float.MinValue;

        // 计算此精灵真正的最小和最大UV Y值
        for (int i = 0; i < uvs.Length; i++)
        {
            if (uvs[i].y < minY) minY = uvs[i].y;
            if (uvs[i].y > maxY) maxY = uvs[i].y;
        }

        // 把计算出的范围赋值给材质
        _spriteRenderer.GetPropertyBlock(_propBlock);
        _propBlock.SetFloat(MinY, minY);
        _propBlock.SetFloat(MaxY, maxY);
        _spriteRenderer.SetPropertyBlock(_propBlock);
    }
}

