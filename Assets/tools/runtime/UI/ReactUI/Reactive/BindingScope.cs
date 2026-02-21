using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.Runtime.UI.ReactUI
{
    /// <summary>
    /// 绑定生命周期容器：在 OnDisable/OnDestroy 统一解绑。
    /// </summary>
    public sealed class BindingScope
    {
        private readonly List<Action> _disposers = new List<Action>();
        private bool _disposed;

        public void Add(Action disposer)
        {
            if (disposer == null) return;
            if (_disposed)
            {
                try { disposer(); } catch { /* ignore */ }
                return;
            }
            _disposers.Add(disposer);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            for (int i = _disposers.Count - 1; i >= 0; i--)
            {
                try { _disposers[i]?.Invoke(); }
                catch (Exception ex) { Debug.LogException(ex); }
            }

            _disposers.Clear();
        }
    }
}

