using System;
using UnityEngine;
using UnityEngine.UI;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tools.Runtime.UI.ReactUI.Reactive;
using TMPro;
using Object = UnityEngine.Object;

namespace Tools.Runtime.UI.ReactUI
{
    /// <summary>
    /// ReactUI 的“绑定引擎”。
    /// 
    /// 核心目标：
    /// 1) UIController 侧用 [UIBind("Key")] 标记 UI字段（Slider/Text/TMP等）；
    /// 2) 数据源侧用 [BindUI("Key")] 标记字段/属性；
    /// 3) PropertyBinder 根据 Key 建立“数据 -> UI”的单向或双向绑定（Slider 支持 UI->数据）。
    /// 
    /// 刷新机制：
    /// - 真正响应式：数据源实现 IReactiveSource，通过 Changed("MemberName") 事件驱动刷新；
    /// - 回退方案：数据源是 MonoBehaviour 但未实现 IReactiveSource 时，自动挂 ReactivePoller 每帧检测变化；
    /// - 否则：只在绑定时推一次初值。
    /// 
    /// 生命周期：
    /// - 绑定的订阅/监听都会注册到 BindingScopeHost，OnDisable/OnDestroy 自动解绑。
    /// - 若数据源是 UnityEngine.Object，则可选 SourceDestroyFollower：数据源销毁时 UI 自动销毁。
    /// </summary>
    public static class PropertyBinder
    {
        /// <summary>
        /// 用于记录“Source 还没赋值”的 UIController，下一帧重试绑定。
        /// （典型：UI prefab Awake 时 Source 还没被外部 Set，等一帧再绑定）
        /// </summary>
        private static readonly List<MonoBehaviour> pendingBinders = new List<MonoBehaviour>();

        /// <summary>
        /// 对一个 UIController 执行绑定。
        /// 
        /// 规则：
        /// - 优先使用 UIController 上显式声明的 [Source] 字段作为数据源（可多个）；
        /// - 如果完全没有 [Source]，则兼容模式：把 uiController 自身当作数据源。
        /// 
        /// 注意：该方法只会扫描 public instance 字段。
        /// </summary>
        public static void Bind(object uiController)
        {
            // 扫 UIController 上所有 public field，找到 UIBind 和 Source
            var uiFields = uiController.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
            var sourceFields = uiFields.Where(f => f.GetCustomAttribute<SourceAttribute>() != null).ToArray();

            // 兼容模式：如果 UIController 没有声明任何 [Source] 字段，则默认把自身当作数据源。
            // 这样可以支持“同一个类里 [UIBind] + [BindUI]”的写法。
            // 注意：如果你声明了 [Source]，仍然只会按 [Source] 来绑定。
            if (sourceFields.Length == 0)
            {
                BindFromSource(uiController, uiController, uiFields);
                return;
            }

            bool hasPending = false;

            // 对每个 Source 分别绑定（一个 UIController 可以同时绑定多个数据源 key 集合）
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

            // 如果有 Source 未赋值，加入待绑定列表：下一帧再试
            if (hasPending && uiController is MonoBehaviour mb && !pendingBinders.Contains(mb))
            {
                pendingBinders.Add(mb);
                mb.StartCoroutine(DelayedBind(mb));
            }
        }

        /// <summary>
        /// 使用指定数据源 sourceInstance，为 uiController 上的所有 [UIBind] 字段建立绑定。
        /// </summary>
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

            // 建立 key -> member 映射：从数据源上所有标了 [BindUI("Key")] 的字段/属性中收集
            var dataMembers = sourceInstance.GetType().GetMembers(BindingFlags.Public | BindingFlags.Instance);
            var memberByKey = new Dictionary<string, MemberInfo>();

            foreach (var member in dataMembers)
            {
                var dataAttr = member.GetCustomAttribute<BindUIAttribute>();
                if (dataAttr == null) continue;
                if (string.IsNullOrWhiteSpace(dataAttr.Key)) continue;
                memberByKey[dataAttr.Key] = member;
            }

            // 额外：方法回调绑定 [Bind("key")]，用于响应数据变化执行自定义逻辑
            // 例如：数值变化时切换颜色、播放动画等（不一定是直接赋 UI 文本/数值）
            BindCallbacks(uiController, sourceInstance, memberByKey);

            // 遍历所有 UI 字段：按控件类型建立绑定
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

                // UIKey 必须在数据源中存在同 Key 的 [BindUI]
                if (!memberByKey.TryGetValue(uiAttr.Key, out var member))
                    continue;

                // 按 UI 控件类型绑定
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

        /// <summary>
        /// 绑定 UIController 上标了 [Bind("Key")] 的方法。
        /// 
        /// 逻辑：当某个 Key 对应的数据变化时，调用这个方法。
        /// - 支持 void Method()
        /// - 支持 void Method(T value)
        /// </summary>
        private static void BindCallbacks(object uiController, object sourceInstance, Dictionary<string, MemberInfo> memberByKey)
        {
            // 回调需要挂在 MonoBehaviour 上才能参与生命周期解绑
            if (uiController is not MonoBehaviour mb) return;

            var methods = uiController.GetType().GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (var method in methods)
            {
                var bindAttr = method.GetCustomAttribute<BindAttribute>();
                if (bindAttr == null) continue;
                if (string.IsNullOrWhiteSpace(bindAttr.Key)) continue;

                // 只有数据源存在该 key，才会触发回调
                if (!memberByKey.TryGetValue(bindAttr.Key, out var member))
                    continue;

                var parameters = method.GetParameters();
                if (parameters.Length > 1)
                {
                    Debug.LogWarning($"PropertyBinder: [Bind({bindAttr.Key})] 方法 {method.Name} 参数过多（仅支持 0 或 1 个参数）");
                    continue;
                }

                // 变更去重：值没变化不调用
                object lastValue = null;
                bool hasLast = false;

                void Tick()
                {
                    // TryGetMemberValue 内部会捕获 getter 异常（例如空引用）并输出 warning
                    if (!TryGetMemberValue(sourceInstance, member, out var raw)) return;

                    if (hasLast && Equals(lastValue, raw))
                        return;

                    hasLast = true;
                    lastValue = raw;

                    try
                    {
                        if (parameters.Length == 0)
                        {
                            method.Invoke(uiController, null);
                            return;
                        }

                        // 单参方法：尝试把 raw 转换成目标参数类型
                        var targetType = parameters[0].ParameterType;
                        object arg = raw;

                        if (raw == null)
                        {
                            arg = targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
                        }
                        else if (!targetType.IsInstanceOfType(raw))
                        {
                            arg = Convert.ChangeType(raw, targetType);
                        }

                        method.Invoke(uiController, new[] { arg });
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"PropertyBinder: 调用 [Bind({bindAttr.Key})] {method.Name} 失败: {ex.Message}");
                    }
                }

                // 回调也遵循同一套“事件驱动优先 + MonoBehaviour 轮询回退”的策略
                RegisterReactiveOrPoll(mb, sourceInstance, member, Tick);
            }
        }

        /// <summary>
        /// 获取或添加 BindingScopeHost。
        /// BindingScopeHost 用于在 UIController 禁用/销毁时自动解绑所有订阅。
        /// </summary>
        private static BindingScopeHost GetOrAddScopeHost(MonoBehaviour mb)
        {
            var scopeHost = mb.GetComponent<BindingScopeHost>();
            if (scopeHost == null) scopeHost = mb.gameObject.AddComponent<BindingScopeHost>();
            return scopeHost;
        }

        /// <summary>
        /// 从数据源 sourceInstance 读取某个成员 member 的值。
        /// 支持 FieldInfo / PropertyInfo。
        /// 
        /// 重要：如果 getter 抛异常（常见：访问了未初始化字段），会被捕获并返回 false，避免打断整帧 UI 更新。
        /// </summary>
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

        /// <summary>
        /// 注册一个 tick（刷新函数）。
        /// 
        /// 优先级：
        /// 1) 如果数据源实现 IReactiveSource：订阅 Changed 事件（真正响应式，零轮询）。
        ///    - 事件参数是 memberName（成员名），与 member.Name 做匹配；
        ///    - memberName 为 null 表示“全量刷新”。
        /// 2) 否则如果数据源是 MonoBehaviour：挂 ReactivePoller 每帧调用 tick（回退方案）。
        /// 3) 否则：只调用一次 tick（非响应式源）。
        /// </summary>
        private static void RegisterReactiveOrPoll(
            MonoBehaviour mb,
            object sourceInstance,
            MemberInfo member,
            System.Action tick)
        {
            var scopeHost = GetOrAddScopeHost(mb);

            // 1) 真正响应式：Changed 事件驱动
            if (sourceInstance is IReactiveSource reactiveSource)
            {
                System.Action<string> onSourceChanged = memberName =>
                {
                    if (memberName == null || memberName == member.Name)
                        tick?.Invoke();
                };

                reactiveSource.Changed += onSourceChanged;
                scopeHost.Scope.Add(() => reactiveSource.Changed -= onSourceChanged);

                // 绑定后立即推一次初值
                tick?.Invoke();
                return;
            }

            // 2) 轮询回退：仅当数据源是 MonoBehaviour 时轮询（能跟随 Unity 生命周期）
            if (sourceInstance is MonoBehaviour)
            {
                var poller = mb.gameObject.AddComponent<ReactivePoller>();
                scopeHost.Scope.Add(() => { if (poller != null) Object.Destroy(poller); });
                poller.Register(tick);

                // 立即跑一次，避免等到下一帧
                poller.TickOnce();
                return;
            }

            // 3) 非响应式源：只推一次
            tick?.Invoke();
        }

        /// <summary>
        /// 将数据源某个成员按 ToString() 映射到 UnityEngine.UI.Text。
        /// </summary>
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

        /// <summary>
        /// 将数据源某个成员按 ToString() 映射到 TMP_Text。
        /// </summary>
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

        /// <summary>
        /// 将数据源某个成员映射到 Image：
        /// - Sprite -> image.sprite
        /// - Color  -> image.color
        /// - bool   -> image.enabled
        /// </summary>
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

        /// <summary>
        /// 将数据源某个成员映射到 RawImage：
        /// - Texture -> image.texture
        /// - Color   -> image.color
        /// - bool    -> image.enabled
        /// </summary>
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

        /// <summary>
        /// Slider 的双向绑定：
        /// - 数据 -> UI：写入 slider.value（事件驱动优先，否则轮询回退）；
        /// - UI -> 数据：监听 slider.onValueChanged，把值写回数据源对应字段/属性。
        /// 
        /// 说明：
        /// - 为避免 UI->数据 触发回写导致死循环，PushToUI 使用 SetValueWithoutNotify 并用 isPushingToUI 标记。
        /// - 数据读取 TryRead 会把成员值转换成 float（支持 int/double/long 等）。
        /// </summary>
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

            // 从数据源读取数值并转换为 float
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

            // 把 slider 值写回数据源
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

            // 防止循环：PushToUI 时不触发 onValueChanged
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
            //    方案：由“数据源所在的 MonoBehaviour”每帧触发一次“变更检测”，仅当值变化才更新 UI。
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

        /// <summary>
        /// Source 延迟绑定：等待一帧再调用 Bind。
        /// 用于处理外部在 Awake 后才给 [Source] 赋值的场景。
        /// </summary>
        private static IEnumerator DelayedBind(MonoBehaviour uiController)
        {
            // 等待一帧，确保外部赋值完成
            yield return null;
            Bind(uiController);
            pendingBinders.Remove(uiController);
        }
    }
}
