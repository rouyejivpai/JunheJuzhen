using UnityEngine;
using UnityEngine.UI;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tools.Runtime.UI.ReactUI.Reactive;
using TMPro;

namespace Tools.Runtime.UI.ReactUI
{
    public static class PropertyBinder
    {
        // 用于记录待绑定的 UIController
        private static readonly List<MonoBehaviour> pendingBinders = new List<MonoBehaviour>();

        public static void Bind(object uiController)
        {
            var uiFields = uiController.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
            var sourceFields = uiFields.Where(f => f.GetCustomAttribute<SourceAttribute>() != null).ToArray();

            // 兼容模式：如果 UIController 没有声明任何 [Source] 字段，则默认把自身当作数据源。
            // 这样可以支持“同一个类里 [UIBind] + [BindUI]”的写法（例如 Spawnbuttun）。
            // 注意：如果你声明了 [Source]，仍然只会按 [Source] 来绑定。
            if (sourceFields.Length == 0)
            {
                BindFromSource(uiController, uiController, uiFields);
                return;
            }

            bool hasPending = false;

            foreach (var sourceField in sourceFields)
            {
                var sourceInstance = sourceField.GetValue(uiController);
                if (sourceInstance == null)
                {
                    hasPending = true;
                    continue;
                }

                BindFromSource(uiController, sourceInstance, uiFields);
            }

            // 如果有 Source 未赋值，加入待绑定列表
            if (hasPending && uiController is MonoBehaviour mb && !pendingBinders.Contains(mb))
            {
                pendingBinders.Add(mb);
                mb.StartCoroutine(DelayedBind(mb));
            }
        }

        private static void BindFromSource(object uiController, object sourceInstance, FieldInfo[] uiFields)
        {
            // 如果数据源是 UnityEngine.Object（MonoBehaviour/ScriptableObject 等），则让 UIController 生命周期跟随它。
            // 目标：数据源销毁（或被置空）后，绑定的 UI 自动销毁。
            if (uiController is MonoBehaviour uiMb && sourceInstance is Object unityObj)
            {
                var follower = uiMb.GetComponent<SourceDestroyFollower>();
                if (follower == null) follower = uiMb.gameObject.AddComponent<SourceDestroyFollower>();
                follower.Bind(unityObj);
            }

            // key -> member
            var dataMembers = sourceInstance.GetType().GetMembers(BindingFlags.Public | BindingFlags.Instance);
            var memberByKey = new Dictionary<string, MemberInfo>();

            foreach (var member in dataMembers)
            {
                var dataAttr = member.GetCustomAttribute<BindUIAttribute>();
                if (dataAttr == null) continue;
                if (string.IsNullOrWhiteSpace(dataAttr.Key)) continue;
                memberByKey[dataAttr.Key] = member;
            }

            foreach (var uiField in uiFields)
            {
                var uiAttr = uiField.GetCustomAttribute<UIBindAttribute>();
                if (uiAttr == null) continue;

                var uiElement = uiField.GetValue(uiController);
                if (uiElement == null)
                {
                    Debug.LogWarning($"PropertyBinder: UI控件 {uiField.Name} 未赋值");
                    continue;
                }

                if (!memberByKey.TryGetValue(uiAttr.Key, out var member))
                    continue;

                if (uiElement is Slider slider)
                {
                    BindSlider(uiController, slider, sourceInstance, member, uiAttr.Key);
                }
                else if (uiElement is Image image)
                {
                    BindImage(uiController, image, sourceInstance, member, uiAttr.Key);
                }
                else if (uiElement is RawImage rawImage)
                {
                    BindRawImage(uiController, rawImage, sourceInstance, member, uiAttr.Key);
                }
                else if (uiElement is Text text)
                {
                    BindText(uiController, text, sourceInstance, member, uiAttr.Key);
                }
                else if (uiElement is TMP_Text tmpText)
                {
                    BindTMPText(uiController, tmpText, sourceInstance, member, uiAttr.Key);
                }
            }
        }

        private static BindingScopeHost GetOrAddScopeHost(MonoBehaviour mb)
        {
            var scopeHost = mb.GetComponent<BindingScopeHost>();
            if (scopeHost == null) scopeHost = mb.gameObject.AddComponent<BindingScopeHost>();
            return scopeHost;
        }

        private static bool TryGetMemberValue(object sourceInstance, MemberInfo member, out object value)
        {
            value = null;
            try
            {
                if (member is FieldInfo fi)
                {
                    value = fi.GetValue(sourceInstance);
                    return true;
                }

                if (member is PropertyInfo pi)
                {
                    if (!pi.CanRead) return false;
                    value = pi.GetValue(sourceInstance);
                    return true;
                }

                return false;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"PropertyBinder: 读取 member<{member?.Name}> 失败: {ex.Message}");
                return false;
            }
        }

        private static void RegisterReactiveOrPoll(
            MonoBehaviour mb,
            object sourceInstance,
            MemberInfo member,
            System.Action tick)
        {
            var scopeHost = GetOrAddScopeHost(mb);

            if (sourceInstance is IReactiveSource reactiveSource)
            {
                System.Action<string> onSourceChanged = memberName =>
                {
                    if (memberName == null || memberName == member.Name)
                        tick?.Invoke();
                };

                reactiveSource.Changed += onSourceChanged;
                scopeHost.Scope.Add(() => reactiveSource.Changed -= onSourceChanged);
                tick?.Invoke();
                return;
            }

            // 自动回退：仅当数据源是 MonoBehaviour 时轮询（能跟随 Unity 生命周期）
            if (sourceInstance is MonoBehaviour)
            {
                var poller = mb.gameObject.AddComponent<ReactivePoller>();
                scopeHost.Scope.Add(() => { if (poller != null) Object.Destroy(poller); });
                poller.Register(tick);
                poller.TickOnce();
                return;
            }

            // 非响应式源：只推一次
            tick?.Invoke();
        }

        private static void BindText(
            object uiController,
            Text text,
            object sourceInstance,
            MemberInfo member,
            string key)
        {
            var mb = uiController as MonoBehaviour;
            if (mb == null) return;

            string last = null;

            void Tick()
            {
                if (text == null) return;
                if (!TryGetMemberValue(sourceInstance, member, out var raw)) return;
                var s = raw == null ? string.Empty : raw.ToString();
                if (s == last) return;
                last = s;
                text.text = s;
            }

            RegisterReactiveOrPoll(mb, sourceInstance, member, Tick);
        }

        private static void BindTMPText(
            object uiController,
            TMP_Text text,
            object sourceInstance,
            MemberInfo member,
            string key)
        {
            var mb = uiController as MonoBehaviour;
            if (mb == null) return;

            string last = null;

            void Tick()
            {
                if (text == null) return;
                if (!TryGetMemberValue(sourceInstance, member, out var raw)) return;
                var s = raw == null ? string.Empty : raw.ToString();
                if (s == last) return;
                last = s;
                text.text = s;
            }

            RegisterReactiveOrPoll(mb, sourceInstance, member, Tick);
        }

        private static void BindImage(
            object uiController,
            Image image,
            object sourceInstance,
            MemberInfo member,
            string key)
        {
            var mb = uiController as MonoBehaviour;
            if (mb == null) return;

            Sprite lastSprite = null;
            Color? lastColor = null;
            bool lastEnabled = image.enabled;

            void Tick()
            {
                if (image == null) return;
                if (!TryGetMemberValue(sourceInstance, member, out var raw)) return;

                if (raw is Sprite sprite)
                {
                    if (lastSprite == sprite) return;
                    lastSprite = sprite;
                    image.sprite = sprite;
                    return;
                }

                if (raw is Color color)
                {
                    if (lastColor.HasValue && lastColor.Value.Equals(color)) return;
                    lastColor = color;
                    image.color = color;
                    return;
                }

                if (raw is bool enabled)
                {
                    if (lastEnabled == enabled) return;
                    lastEnabled = enabled;
                    image.enabled = enabled;
                    return;
                }
            }

            RegisterReactiveOrPoll(mb, sourceInstance, member, Tick);
        }

        private static void BindRawImage(
            object uiController,
            RawImage image,
            object sourceInstance,
            MemberInfo member,
            string key)
        {
            var mb = uiController as MonoBehaviour;
            if (mb == null) return;

            Texture lastTexture = null;
            Color? lastColor = null;
            bool lastEnabled = image.enabled;

            void Tick()
            {
                if (image == null) return;
                if (!TryGetMemberValue(sourceInstance, member, out var raw)) return;

                if (raw is Texture tex)
                {
                    if (lastTexture == tex) return;
                    lastTexture = tex;
                    image.texture = tex;
                    return;
                }

                if (raw is Color color)
                {
                    if (lastColor.HasValue && lastColor.Value.Equals(color)) return;
                    lastColor = color;
                    image.color = color;
                    return;
                }

                if (raw is bool enabled)
                {
                    if (lastEnabled == enabled) return;
                    lastEnabled = enabled;
                    image.enabled = enabled;
                    return;
                }
            }

            RegisterReactiveOrPoll(mb, sourceInstance, member, Tick);
        }

        private static void BindSlider(
            object uiController,
            Slider slider,
            object sourceInstance,
            MemberInfo member,
            string key)
        {
            var mb = uiController as MonoBehaviour;
            if (mb == null)
            {
                Debug.LogWarning("PropertyBinder: uiController 不是 MonoBehaviour，无法进行绑定生命周期管理");
                return;
            }

            var scopeHost = GetOrAddScopeHost(mb);

            bool isPushingToUI = false;

            bool TryRead(out float value)
            {
                value = slider.value;
                try
                {
                    object raw = null;

                    if (member is FieldInfo fi)
                        raw = fi.GetValue(sourceInstance);
                    else if (member is PropertyInfo pi)
                    {
                        if (!pi.CanRead) return false;
                        raw = pi.GetValue(sourceInstance);
                    }

                    if (raw == null) return false;

                    if (raw is float f) { value = f; return true; }
                    if (raw is int i) { value = i; return true; }
                    if (raw is double d) { value = (float)d; return true; }
                    if (raw is long l) { value = l; return true; }

                    value = System.Convert.ToSingle(raw);
                    return true;
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning($"PropertyBinder: Slider<{key}> 读取数据失败: {ex.Message}");
                    return false;
                }
            }

            void TryWrite(float value)
            {
                try
                {
                    if (member is FieldInfo fi)
                    {
                        if (fi.FieldType == typeof(float)) fi.SetValue(sourceInstance, value);
                        else if (fi.FieldType == typeof(int)) fi.SetValue(sourceInstance, Mathf.RoundToInt(value));
                        else if (fi.FieldType == typeof(double)) fi.SetValue(sourceInstance, (double)value);
                        else fi.SetValue(sourceInstance, System.Convert.ChangeType(value, fi.FieldType));
                    }
                    else if (member is PropertyInfo pi)
                    {
                        if (!pi.CanWrite) return;

                        if (pi.PropertyType == typeof(float)) pi.SetValue(sourceInstance, value);
                        else if (pi.PropertyType == typeof(int)) pi.SetValue(sourceInstance, Mathf.RoundToInt(value));
                        else if (pi.PropertyType == typeof(double)) pi.SetValue(sourceInstance, (double)value);
                        else pi.SetValue(sourceInstance, System.Convert.ChangeType(value, pi.PropertyType));
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning($"PropertyBinder: Slider<{key}> 写入数据失败: {ex.Message}");
                }
            }

            void PushToUI(float v)
            {
                if (Mathf.Approximately(slider.value, v)) return;
                isPushingToUI = true;
                slider.SetValueWithoutNotify(v);
                isPushingToUI = false;
            }

            // 初始值
            if (TryRead(out var initial)) PushToUI(initial);

            // UI -> 数据
            UnityEngine.Events.UnityAction<float> onSliderChanged = v =>
            {
                if (isPushingToUI) return;
                TryWrite(v);
            };
            slider.onValueChanged.AddListener(onSliderChanged);
            scopeHost.Scope.Add(() =>
            {
                if (slider != null) slider.onValueChanged.RemoveListener(onSliderChanged);
            });

            // 数据 -> UI
            // 1) 严格事件驱动（如果 sourceInstance 实现了 IReactiveSource）
            if (sourceInstance is IReactiveSource reactiveSource)
            {
                System.Action<string> onSourceChanged = memberName =>
                {
                    // 事件里给的是 memberName；这里 memberName 可以不传或不匹配，此时用 null 全量刷新
                    if (memberName == null || memberName == member.Name)
                    {
                        if (TryRead(out var v)) PushToUI(v);
                    }
                };

                reactiveSource.Changed += onSourceChanged;
                scopeHost.Scope.Add(() => reactiveSource.Changed -= onSourceChanged);
                return;
            }

            // 2) 自动响应式回退：不要求数据源维护 Changed。
            //    方案：由“数据源所在的 MonoBehaviour”每帧触发一次“变更检测”，仅当值变化时更新 UI。
            //    这不是强制每帧写 UI，也不需要数据源改代码。
            if (sourceInstance is MonoBehaviour)
            {
                var poller = mb.gameObject.AddComponent<ReactivePoller>();
                scopeHost.Scope.Add(() => { if (poller != null) Object.Destroy(poller); });

                float last = float.NaN;
                poller.Register(() =>
                {
                    if (slider == null) return;
                    if (!TryRead(out var v)) return;
                    if (float.IsNaN(last) || !Mathf.Approximately(last, v))
                    {
                        last = v;
                        PushToUI(v);
                    }
                });

                // 立即跑一次，避免等到下一帧
                poller.TickOnce();
            }
        }

        private static IEnumerator DelayedBind(MonoBehaviour uiController)
        {
            // 等待一帧，确保外部赋值完成
            yield return null;
            Bind(uiController);
            pendingBinders.Remove(uiController);
        }
    }
}
