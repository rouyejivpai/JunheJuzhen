using UnityEngine;

namespace Tools.Runtime.UI.ReactUI
{
    /// <summary>
    /// 挂在 UIController 上，负责在禁用/销毁时释放所有绑定。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BindingScopeHost : MonoBehaviour
    {
        public BindingScope Scope { get; } = new BindingScope();

        private void OnDisable()
        {
            Scope.Dispose();
        }

        private void OnDestroy()
        {
            Scope.Dispose();
        }
    }
}

