using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.Runtime.UI.ReactUI.Reactive
{
    /// <summary>
    /// 低侵入的“自动响应式”回退方案：每帧调用已注册的检测函数，
    /// 但检测函数内部会做 last-value 对比，只有变化才会更新 UI。
    /// </summary>
    public sealed class ReactivePoller : MonoBehaviour
    {
        private readonly List<Action> _ticks = new List<Action>(4);

        public void Register(Action tick)
        {
            if (tick == null) return;
            _ticks.Add(tick);
        }

        public void TickOnce()
        {
            for (int i = 0; i < _ticks.Count; i++)
            {
                try { _ticks[i]?.Invoke(); }
                catch (Exception ex) { Debug.LogException(ex); }
            }
        }

        private void Update()
        {
            TickOnce();
        }
    }
}
