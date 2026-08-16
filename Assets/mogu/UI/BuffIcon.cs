using System;
using TMPro;
using tools.runtime.gameplay.Buff;
using UnityEngine;
using UnityEngine.UI;

// BuffIcon 的渲染脚本：负责把一个运行态 Buff 渲染成 UI 图标
public class BuffIcon : MonoBehaviour
{
    [Header("UI")]
    public Image icon;

    /// <summary>
    /// 约定：显示层数/倒计时等信息。
    /// </summary>
    public TMP_Text StackText;
    public TMP_Text TimeText;
    private IRuntimeBuff _runtime;
    public BuffSO _so;
    public bool useIcon = true;
    /// <summary>
    /// 绑定一个运行态 Buff。
    /// </summary>
    public void Bind(IRuntimeBuff runtime)
    {
        _runtime = runtime;
        _so = runtime != null ? runtime.SO : null;

        RefreshStatic();
        RefreshDynamic();
    }

    private void OnEnable()
    {
        // 如果外部没显式 Bind，但 Prefab 上已经通过脚本赋值 _runtime，可做一次刷新
        RefreshStatic();
        RefreshDynamic();
    }

    private void Update()
    {
        // 层数可能随叠层变化；按需刷新
        RefreshDynamic();
    }

    private void RefreshStatic()
    {
        if (icon == null) return;

        // 图标优先取 SO.Icon
        var sprite = _so!=null? _so.Icon : null;
        if (!useIcon&&_so!=null&&_so.Sprite!=null)
        {
            sprite = _so.Sprite;
        }
        icon.sprite = sprite;
       // icon.enabled = sprite != null;
    }

    private void RefreshDynamic()
    {
        if (StackText == null) return;

        if (_runtime == null)
        {
            StackText.text = string.Empty;
            return;
        }

        // 只显示层数：
        // - 仅 Stack 模式显示
        // - 1 层时可不显示（更干净）
        if (_runtime.StackMode == BuffStackMode.Stack && _runtime.Stacks > 1)
            StackText.text = $"x{_runtime.Stacks}";
        else
            StackText.text = string.Empty;
      // Debug.Log(_runtime.HasDuration);
        if (_runtime.HasDuration && TimeText != null)
        {
         //   Debug.Log("刷新时间");
            TimeText.text = $"{_runtime.RemainingSeconds:0.0}";
        }
    }
}
