using System;
using Tools.Runtime.UI.ReactUI;
using UnityEngine;

namespace Tools.Runtime.Gameplay
{
    public class GridTipUI : BindableUIController
    {
        // 绑定数据源：由外部在创建/显示 Tip 时赋值
        // PropertyBinder 支持 Source 为空时延迟绑定
        [Source] public GridCell cell;

        [Header("UI")] 
        [UIBind("output")]


        [Header("Color Mapping")]
        [Tooltip("value <= minValue 时为白色")]
        public float minValue = 0f;

        [Tooltip("value >= maxValue 时为最深绿色")]
        public float maxValue = 20f;

        public SpriteRenderer outputSprite;

        private void OnEnable()
        {
            if (cell != null)
            {
                // 刚启用时先更新一次颜色
                changecolor(cell.output.CurrentValue);
            }
        }

        [Bind("output")]
        public void changecolor(float value)
        {
            if (outputSprite == null) return;

            // 透明度保持不变
            var a = outputSprite.color.a;

            // 约定：
            // - value >= 0：白 -> 绿（越大越绿）
            // - value < 0 ：白 -> 红（越小越红）
            // 两边都做 0~1 的归一化并 clamp。

            // 用同一套 min/max 做尺度：
            //  - 正数侧：minValue -> 0, maxValue -> 1
            //  - 负数侧：-minValue -> 0, -maxValue -> 1（等价于用 abs(value) 映射）
            var denom = Mathf.Max(0.0001f, maxValue - minValue);

            if (value < 0f)
            {
                // 负数：按绝对值映射强度，白(1,1,1) -> 红(1,0,0)
                var t = Mathf.Clamp01((Mathf.Abs(value) - minValue) / denom);
                var r = 1f;
                var g = Mathf.Lerp(1f, 0f, t);
                var b = Mathf.Lerp(1f, 0f, t);
                outputSprite.color = new Color(r, g, b, a);
            }
            else
            {
                // 正数：白(1,1,1) -> 绿(0,1,0)
                var t = Mathf.Clamp01((value - minValue) / denom);
                var r = Mathf.Lerp(1f, 0f, t);
                var g = 1f;
                var b = Mathf.Lerp(1f, 0f, t);
                outputSprite.color = new Color(r, g, b, a);
            }
        }
    }
}