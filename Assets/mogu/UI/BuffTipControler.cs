using System;
using tools.runtime.gameplay.Buff;
using UnityEngine;
using UnityEngine.UI;

public class BuffTipControler : MonoBehaviour
{
    public GameObject BuffIconPrefab;
    public BuffManager BuffManager;

    private void Awake()
    {
        if (BuffManager != null)
            BuffManager.Changed += UpdateBuffTips;

        UpdateBuffTips();
    }

    void UpdateBuffTips()
    {
        // 清理所有子物体
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i);
            if (child != null)
                Destroy(child.gameObject);
        }

        if (BuffManager == null || BuffIconPrefab == null) return;

        foreach (var rb in BuffManager.GetRuntimeBuffs())
        {
            if (rb == null) continue;
           //如果可见性为false则不显示
           
            if (!rb.IsVisible) continue;
            var go = Instantiate(BuffIconPrefab, transform);

            // 优先用 BuffIcon 组件渲染
            var buffIcon = go.GetComponent<BuffIcon>();
            if (buffIcon != null)
            {
                buffIcon.Bind(rb);
                continue;
            }

           
        }
    }
}
