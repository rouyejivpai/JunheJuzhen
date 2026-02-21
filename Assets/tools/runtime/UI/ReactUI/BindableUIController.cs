using UnityEngine;

namespace Tools.Runtime.UI.ReactUI
{
    using UnityEngine;
    using UnityEngine.UI;
    using System.Reflection;

    public abstract class BindableUIController : MonoBehaviour
    {
        public GameObject follow; // 跟随的物体（不是数据源）
        [Header("跟随参数")]
        public Vector3 offset = new Vector3(0, 2, 0); // 偏移量
        public bool smoothFollow = true;
        public float smoothSpeed = 5f;
        public Camera worldCamera;

        private RectTransform rectTransform;

        protected virtual void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            if (worldCamera == null) worldCamera = Camera.main; // 自动获取主相机

            // 确保有绑定生命周期宿主（禁用/销毁自动解绑）
            if (GetComponent<BindingScopeHost>() == null)
            {
                gameObject.AddComponent<BindingScopeHost>();
            }

            // 保留原有的自动绑定逻辑
            PropertyBinder.Bind(this);
        }

        protected virtual void LateUpdate()
        {
            if (follow != null && worldCamera != null && rectTransform != null)
            {
                // 世界坐标 → 屏幕坐标
                Vector3 screenPos = worldCamera.WorldToScreenPoint(follow.transform.position + offset);

                // 屏幕坐标 → UI坐标
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rectTransform.parent as RectTransform,
                    screenPos,
                    worldCamera,
                    out Vector2 localPos);

                if (smoothFollow)
                    rectTransform.localPosition = Vector3.Lerp(rectTransform.localPosition, localPos, Time.deltaTime * smoothSpeed);
                else
                    rectTransform.localPosition = localPos;
            }
        }
    }


}