using System;
using UnityEngine;
using DG.Tweening;
using Tools.Core;
using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine.Serialization;
using System.Collections.Generic;

namespace tools.runtime.gameplay.mogu.Scirpt.Vfx
{

    public sealed class AnimationService:MonoBehaviour
    {
        private TilemapWorld _tw;

        [Header("Prefab")]
        public GameObject projectilePrefab;

        [FormerlySerializedAs("projectileOffset")] [Header("Defaults")]
        public Vector2 StartOffset;
        public Vector2 EndOffset;
        [Min(0.01f)] public float defaultDuration = 0.5f;
        public Ease defaultEase = Ease.Linear;

        [Header("Pooling")]
        [Min(0)] [SerializeField] private int projectilePrewarmCount = 0;
        [Min(1)] [SerializeField] private int projectilePoolMaxSize = 32;
        [Tooltip("按坐标播放 Animation 时生成的承载物（可为空，表示使用一个空 GameObject）。")]
        [SerializeField] private GameObject animationHostPrefab;
        [Min(0)] [SerializeField] private int animationHostPrewarmCount = 0;
        [Min(1)] [SerializeField] private int animationHostPoolMaxSize = 16;
        private AnimatorOverrideController _animatorOverrideController;
        private readonly SimpleGameObjectPool _projectilePool = new SimpleGameObjectPool();
        private readonly SimpleGameObjectPool _animationHostPool = new SimpleGameObjectPool();

        private void Awake()
        {
            Services.Register(this);
        }

        private void Start()
        {
            _tw = Services.Get<TilemapWorld>();

            // 预热池（可选）
            if (projectilePrefab != null)
                _projectilePool.Configure(projectilePrefab, transform, projectilePoolMaxSize, projectilePrewarmCount);

            if (animationHostPrefab != null)
                _animationHostPool.Configure(animationHostPrefab, transform, animationHostPoolMaxSize, animationHostPrewarmCount);
        }

        private void OnDestroy()
        {
            _projectilePool.Clear(destroyActive: true);
            _animationHostPool.Clear(destroyActive: true);
        }

        public enum TrajectoryMode
        {
            Straight,
            Arc
        }

        [Serializable]
        public struct PlayOptions
        {
            public TrajectoryMode mode;

            /// <summary>起点世界坐标偏移（会叠加服务的 projectileOffset）。</summary>
            public Vector2 startOffset;

            /// <summary>终点世界坐标偏移。</summary>
            public Vector2 endOffset;

            [Min(0.01f)]
            public float duration;

            public Ease ease;

            /// <summary>抛射高度（仅 mode=Arc 生效，单位：世界坐标）。</summary>
            public float arcHeight;
            
            [Tooltip("是否自动设置投射物的方向，默认朝右")]
            public bool autoRotate;
        }

        /// <summary>
        /// 兼容旧调用：直射 + 使用默认参数。
        /// </summary>
        public void Play(GridVector start, GridVector end, Action onComplete, Sprite sprite)
        {
            Play(start, end, onComplete, sprite, new PlayOptions
            {
                mode = TrajectoryMode.Straight,
                startOffset = Vector2.zero,
                endOffset = Vector2.zero,
                duration = defaultDuration,
                ease = defaultEase,
                arcHeight = 0f,
                autoRotate = true
            });
        }

        /// <summary>
        /// 新接口：可配置直射/抛射、偏移、时长等。
        /// 
        /// 约束：不做兜底；依赖/映射/组件缺失会直接抛异常暴露问题。
        /// </summary>
        public void Play(GridVector start, GridVector end, Action onComplete, Sprite sprite, PlayOptions options)
        {
            if (_tw == null) throw new InvalidOperationException("ProjectileService: TilemapWorld 未初始化（_tw == null）");
            if (projectilePrefab == null) throw new InvalidOperationException("ProjectileService: projectilePrefab 不能为空");
            if (sprite == null) throw new ArgumentNullException(nameof(sprite));

            if (!_tw.TryGetWorldPosition(start, out var startPos))
                throw new Exception($"ProjectileService: 起点格子不存在或无法映射: {start}");
            if (!_tw.TryGetWorldPosition(end, out var endPos))
                throw new Exception($"ProjectileService: 终点格子不存在或无法映射: {end}");

            var startOffset = (Vector3)(StartOffset + options.startOffset);
            var endOffset = (Vector3)(EndOffset+options.endOffset);
            startPos += startOffset;
            endPos += endOffset;

            var duration = options.duration > 0f ? options.duration : defaultDuration;
            var ease = options.ease != 0 ? options.ease : defaultEase;

            // 从池中取投射物
            if (!_projectilePool.IsConfigured)
                _projectilePool.Configure(projectilePrefab, transform, projectilePoolMaxSize, projectilePrewarmCount);

            var projectile = _projectilePool.Get(startPos, Quaternion.identity);

            var sr = projectile.GetComponent<SpriteRenderer>();
            if (sr == null) throw new MissingComponentException("ProjectilePrefab 上缺少 SpriteRenderer");
            sr.sprite = sprite;

            // 防止复用对象上残留 tween
            projectile.transform.DOKill(complete: false);
            
            // 自动调整朝向（由于精灵图默认朝右，所以将 transform.right 对齐飞行方向）
            if (options.autoRotate)
            {
                var dir = endPos - startPos;
                if (dir != Vector3.zero)
                    projectile.transform.right = dir;
            }

            Tween tween;
            if (options.mode == TrajectoryMode.Arc)
            {
                // 抛射：手写一个简单抛物线（两端为 0，中间为 arcHeight）
                var h = options.arcHeight;
                tween = DOTween.To(
                        () => 0f,
                        t =>
                        {
                            var p = Mathf.Clamp01(t);
                            var pos = Vector3.Lerp(startPos, endPos, p);
                            pos.y += 4f * h * p * (1f - p);
                            projectile.transform.position = pos;
                        },
                        1f,
                        duration)
                    .SetEase(ease);
            }
            else
            {
                // 直射
                tween = projectile.transform.DOMove(endPos, duration).SetEase(ease);
            }

            // 绑定到对象，池回收时更安全
            tween.SetTarget(projectile);

            tween.OnComplete(() =>
            {
                _projectilePool.Release(projectile);
                onComplete?.Invoke();
            });
        }

        /// <summary>
        /// 多段路径抛射/直射：依次经过多个点，并可以在每个途径点（不包含终点）触发对应的回调。
        /// </summary>
        /// <param name="path">完整的路径点列表（起点 -> 途径点 -> 终点），至少需要2个点。</param>
        /// <param name="waypointCallbacks">到达途径点时的回调列表。第 i 个回调对应到达第 i+1 个路径点时触发。可传null。</param>
        public void Play(IList<GridVector> path, IList<Action> waypointCallbacks, Action onComplete, Sprite sprite, PlayOptions options)
        {
            if (_tw == null) throw new InvalidOperationException("ProjectileService: TilemapWorld 未初始化（_tw == null）");
            if (projectilePrefab == null) throw new InvalidOperationException("ProjectileService: projectilePrefab 不能为空");
            if (sprite == null) throw new ArgumentNullException(nameof(sprite));
            if (path == null || path.Count < 2) throw new ArgumentException("ProjectileService: 多段路径至少需要包含起点和终点2个坐标");

            // 映射所有的坐标，并为首尾应用偏移
            List<Vector3> worldPoints = new List<Vector3>(path.Count);
            for (int i = 0; i < path.Count; i++)
            {
                if (!_tw.TryGetWorldPosition(path[i], out var pos))
                    throw new Exception($"ProjectileService: 路径中格子不存在或无法映射: {path[i]}");
                
                if (i == 0) pos += (Vector3)(StartOffset + options.startOffset);
                if (i == path.Count - 1) pos += (Vector3)(EndOffset + options.endOffset);
                
                worldPoints.Add(pos);
            }

            var duration = options.duration > 0f ? options.duration : defaultDuration;
            // 平分每段的飞行时长
            int segmentsCount = path.Count - 1;
            float segDuration = duration / segmentsCount;
            var ease = options.ease != 0 ? options.ease : defaultEase;

            if (!_projectilePool.IsConfigured)
                _projectilePool.Configure(projectilePrefab, transform, projectilePoolMaxSize, projectilePrewarmCount);

            var projectile = _projectilePool.Get(worldPoints[0], Quaternion.identity);

            var sr = projectile.GetComponent<SpriteRenderer>();
            if (sr == null) throw new MissingComponentException("ProjectilePrefab 上缺少 SpriteRenderer");
            sr.sprite = sprite;

            projectile.transform.DOKill(complete: false);
            Sequence seq = DOTween.Sequence();
            seq.SetTarget(projectile);

            for (int i = 0; i < segmentsCount; i++)
            {
                var segStart = worldPoints[i];
                var segEnd = worldPoints[i + 1];
                
                // 每段开始时调整朝向
                if (options.autoRotate)
                {
                    seq.AppendCallback(() =>
                    {
                        var dir = segEnd - segStart;
                        if (dir != Vector3.zero)
                            projectile.transform.right = dir;
                    });
                }
                
                Tween segmentTween;
                if (options.mode == TrajectoryMode.Arc)
                {
                    var h = options.arcHeight;
                    segmentTween = DOTween.To(
                        () => 0f,
                        t =>
                        {
                            var p = Mathf.Clamp01(t);
                            var pos = Vector3.Lerp(segStart, segEnd, p);
                            pos.y += 4f * h * p * (1f - p);
                            projectile.transform.position = pos;
                        },
                        1f,
                        segDuration).SetEase(ease);
                }
                else
                {
                    segmentTween = projectile.transform.DOMove(segEnd, segDuration).SetEase(ease);
                }
                
                seq.Append(segmentTween);

                // 除了最后一段外，其余的到达点视为途径点，可以在这里触发回调
                if (i < segmentsCount - 1 && waypointCallbacks != null && i < waypointCallbacks.Count)
                {
                    Action cb = waypointCallbacks[i];
                    if (cb != null)
                    {
                        seq.AppendCallback(() => cb());
                    }
                }
            }

            seq.OnComplete(() =>
            {
                _projectilePool.Release(projectile);
                onComplete?.Invoke();
            });
        }

        
        [Serializable]
        public struct AnimatorPlayOptions
        {
            [Tooltip("要播放的 Animator state 名称（优先使用）。")]
            public string stateName;

            [Tooltip("如果 stateName 为空，则触发该 Trigger。")]
            public string triggerName;

            [Tooltip("Animator layer。")]
            [Min(0)] public int layer;

            [Tooltip("从 0~1 的 normalizedTime 开���播放。")]
            [Range(0f, 1f)] public float normalizedTime;

            [Tooltip("安全兜底：最长等待时间（秒），防止动画状态机配置错误导致永不回收。")]
            [Min(0.01f)] public float maxWaitSeconds;
        }

        public void Play(GridVector gridVector, Action onComplete,  AnimationClip clip)
        {
            if (_tw == null) throw new InvalidOperationException("AnimationService: TilemapWorld 未初始化（_tw == null）");
            if (clip == null) throw new ArgumentNullException(nameof(clip));

            if (!_tw.TryGetWorldPosition(gridVector, out var worldPos))
                throw new Exception($"AnimationService: 目标格子不存在或无法映射: {gridVector}");

            // 动画承载对象：优先用 prefab 的池，否则创建一个空物体
            GameObject host;
            if (animationHostPrefab != null)
            {
                if (!_animationHostPool.IsConfigured)
                    _animationHostPool.Configure(animationHostPrefab, transform, animationHostPoolMaxSize, animationHostPrewarmCount);

                host = _animationHostPool.Get(worldPos, Quaternion.identity);
            }
            else
            {
                host = new GameObject("AnimationHost");
                host.transform.position = worldPos;
                host.transform.SetParent(transform, worldPositionStays: true);
            }

            // 清理残留 tween/DelayedCall（包括上一次播放注册的回收逻辑）
            host.transform.DOKill(complete: false);
            DOTween.Kill(host, complete: false);

            var animator = host.GetComponent<Animator>() ?? host.AddComponent<Animator>();
            if (animator.runtimeAnimatorController == null)
            {
                // 没有 Controller 就无法播放
                if (animationHostPrefab != null) _animationHostPool.Release(host); else Destroy(host);
                throw new InvalidOperationException("AnimationService: Animator.runtimeAnimatorController 为空。请在 animationHostPrefab 的 Animator 上绑定 AnimatorController。");
            }

            // 为这个 host 准备一个 override controller（不要全局共用，避免不同 animator/controller 混用）
            var current = animator.runtimeAnimatorController;
            var aoc = current as AnimatorOverrideController;
            if (aoc == null)
            {
                aoc = new AnimatorOverrideController(current);
                animator.runtimeAnimatorController = aoc;
            }

            // 找到一个可被 override 的“占位 clip”（一般你的 Controller 里会放一个 runtime 状态引用某个 clip）
            // 这里取第一个原始 clip 作为占位目标。如果你想更精确，可把 placeholder 名字做成 SerializeField。
            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            aoc.GetOverrides(overrides);
            if (overrides.Count == 0 || overrides[0].Key == null)
            {
                if (animationHostPrefab != null) _animationHostPool.Release(host); else Destroy(host);
                throw new InvalidOperationException("AnimationService: AnimatorOverrideController 没有可 override 的 AnimationClip。请确保 Controller 中至少有一个 State 引用了 AnimationClip。");
            }

            var placeholder = overrides[0].Key;
            aoc[placeholder] = clip;

            // 播放：默认按 stateName=\"runtime\"。如果你的状态机里不是这个名字，请改成对应 State。
            const string stateName = "runtime";
            animator.Play(stateName, 0, 0f);
            animator.Update(0f);

            // 动画结束后回收到对象池（轮询 normalizedTime，带超时兜底）
            var maxWait = Mathf.Max(0.5f, clip.length + 0.1f);
            var startTime = Time.time;

            void Finish()
            {
                // 防止重复回收
                DOTween.Kill(host, complete: false);

                if (animationHostPrefab != null)
                    _animationHostPool.Release(host);
                else
                    Destroy(host);

                onComplete?.Invoke();
            }

            void Tick()
            {
                if (host == null) return;
                if (!host.activeInHierarchy)
                {
                    onComplete?.Invoke();
                    return;
                }

                var info = animator.GetCurrentAnimatorStateInfo(0);
                var timeout = (Time.time - startTime) >= maxWait;

                // 只有当确实处于 runtime state 时才判断 finished，避免被状态机立刻切走导致误判
                var inState = info.IsName(stateName);
                var finished = inState && info.normalizedTime >= 1f && info.length > 0f;

                if (finished || timeout)
                {
                    Finish();
                    return;
                }

                DOVirtual.DelayedCall(0.02f, Tick, ignoreTimeScale: false).SetTarget(host);
            }

            DOVirtual.DelayedCall(0.02f, Tick, ignoreTimeScale: false).SetTarget(host);
        }

        //粒子动画Play方法
        public void Play(GridVector gridVector,GameObject pre)
        {
            if (!_tw.TryGetWorldPosition(gridVector, out var worldPos))
                throw new Exception($"AnimationService: 目标格子不存在或无法映射: {gridVector}");
            
            Instantiate(pre, worldPos, Quaternion.identity);
            
        }
        [Serializable]
        private sealed class SimpleGameObjectPool
        {
            private readonly Stack<GameObject> _inactive = new Stack<GameObject>();
            private readonly HashSet<GameObject> _active = new HashSet<GameObject>();

            private GameObject _prefab;
            private Transform _parent;
            private int _maxSize;

            public bool IsConfigured => _prefab != null;

            public void Configure(GameObject prefab, Transform parent, int maxSize, int prewarmCount)
            {
                _prefab = prefab;
                _parent = parent;
                _maxSize = Mathf.Max(1, maxSize);

                var count = Mathf.Max(0, prewarmCount);
                for (var i = 0; i < count; i++)
                {
                    var go = UnityEngine.Object.Instantiate(_prefab, _parent);
                    go.SetActive(false);
                    _inactive.Push(go);
                }
            }

            public GameObject Get(Vector3 position, Quaternion rotation)
            {
                if (_prefab == null) throw new InvalidOperationException("Pool 未配置（prefab == null）");

                GameObject go = _inactive.Count > 0 ? _inactive.Pop() : UnityEngine.Object.Instantiate(_prefab, _parent);
                _active.Add(go);

                var t = go.transform;
                t.SetPositionAndRotation(position, rotation);
                go.SetActive(true);
                return go;
            }

            public void Release(GameObject go)
            {
                if (go == null) return;
                if (!_active.Remove(go))
                {
                    // 不是池里借出的，直接销毁，避免泄漏
                    UnityEngine.Object.Destroy(go);
                    return;
                }

                go.SetActive(false);
                go.transform.SetParent(_parent, worldPositionStays: false);

                if (_inactive.Count >= _maxSize)
                {
                    UnityEngine.Object.Destroy(go);
                    return;
                }

                _inactive.Push(go);
            }

            public void Clear(bool destroyActive)
            {
                while (_inactive.Count > 0)
                {
                    var go = _inactive.Pop();
                    if (go != null) UnityEngine.Object.Destroy(go);
                }

                if (destroyActive)
                {
                    foreach (var go in _active)
                    {
                        if (go != null) UnityEngine.Object.Destroy(go);
                    }
                }

                _active.Clear();
                _prefab = null;
                _parent = null;
                _maxSize = 0;
            }
        }
    }
}
