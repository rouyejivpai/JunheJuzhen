using UnityEngine;

namespace Tools.Runtime.UI.ReactUI.Reactive
{
    /// <summary>
    /// 让 UIController 的生命周期跟随数据源：当数据源被销毁/置空时，自动销毁 UI。
    /// 不需要数据源实现任何接口，也不需要显式事件。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SourceDestroyFollower : MonoBehaviour
    {
        private Object _source;

        /// <summary>
        /// 绑定一个 UnityEngine.Object（通常是 MonoBehaviour/ScriptableObject）。
        /// </summary>
        public void Bind(Object source)
        {
            _source = source;
        }

        private void LateUpdate()
        {
            // Unity 对已销毁对象的 == null 有特殊处理
            if (_source == null)
            {
                Destroy(gameObject);
            }
        }
    }
}
