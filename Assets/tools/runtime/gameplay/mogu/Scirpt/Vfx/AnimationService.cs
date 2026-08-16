using System;
using UnityEngine;
using DG.Tweening;
using Tools.Core;
using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine.Serialization;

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

        private void Awake()
        {
            Services.Register(this);
        }

        private void Start()
        {
            _tw = Services.Get<TilemapWorld>();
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
            var ease = options.ease;

            // 实例化投射物
            var projectile = Instantiate(projectilePrefab, startPos, Quaternion.identity);

            var sr = projectile.GetComponent<SpriteRenderer>();
            if (sr == null) throw new MissingComponentException("ProjectilePrefab 上缺少 SpriteRenderer");
            sr.sprite = sprite;

            Tween tween;
            if (options.mode == TrajectoryMode.Arc)
            {
                Debug.Log("执行抛射动画");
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

            tween.OnComplete(() =>
            {
                Destroy(projectile);
                onComplete?.Invoke();
            });
        }
    }
}
