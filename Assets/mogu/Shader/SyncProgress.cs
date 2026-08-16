using System;
using DG.Tweening;
using Tools.Runtime.Gameplay;
using UniRx;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SyncProgress : MonoBehaviour
{
    [Range(0f, 1f)]
    public float currentProgress = 1f;

    [Header("Buffering Settings")]
    public float lerpSpeed = 5f;
    private float targetProgress = 1f;

    private SpriteRenderer sr;
    private MaterialPropertyBlock propBlock;

    public UnitStats unitStats;
    public UnitAI unitAI;
    // 统一管理所有订阅：切换目标/隐藏界面时 Clear，销毁时 Dispose
    private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

    private static readonly int ProgressPropertyId = Shader.PropertyToID("_Progress");

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        propBlock = new MaterialPropertyBlock();
        
        unitStats = GetComponent<UnitStats>();
        unitAI = GetComponent<UnitAI>();

        //阵营区分示例
        if (unitStats.controller.camp == camp.player)
        {
            if (unitStats.currentStore != null && unitStats.maxStore != null)
            {
                unitStats.currentStore
                    .CombineLatest(unitStats.maxStore, (store, maxStore) => new { store, maxStore })
                    .StartWith(new { store = unitStats.currentStore.Value, maxStore = unitStats.maxStore.Value })
                    .Subscribe(x => targetProgress = x.maxStore > 0 ? x.store / x.maxStore : 0f)
                    .AddTo(_subscriptions);
                
                // Initialize currentProgress to avoid initial jump animation if desired
                currentProgress = unitStats.maxStore.Value > 0 ? unitStats.currentStore.Value / unitStats.maxStore.Value : 0f;
            }
        }
        else
        {
            if (unitAI != null && unitAI.accruetime != null && unitAI.targetTime != null)
            {
                unitAI.accruetime
                    .CombineLatest(unitAI.targetTime, (accrue, target) => new { accrue, target })
                    .StartWith(new { accrue = unitAI.accruetime.Value, target = unitAI.targetTime.Value })
                    .Subscribe(x => targetProgress = x.target > 0 ? x.accrue / x.target : 0f)
                    .AddTo(_subscriptions);

                currentProgress = unitAI.targetTime.Value > 0 ? unitAI.accruetime.Value / unitAI.targetTime.Value : 0f;
            }
        }
    }

    void Update()
    {
        currentProgress = Mathf.Lerp(currentProgress, targetProgress, Time.deltaTime * lerpSpeed);

        // 从 Renderer 获取当前的属性块
        sr.GetPropertyBlock(propBlock);
        // 修改 _Progress 属性
        propBlock.SetFloat(ProgressPropertyId, currentProgress);
        // 应用回 Renderer
        sr.SetPropertyBlock(propBlock);
    }

    private void OnDisable()
    {
        // 界面隐藏后不应继续接收回调
        _subscriptions.Clear();
    }

    private void OnDestroy()
    {
        // 物体销毁时自动停止所有动画
                 transform.DOKill();
        // 彻底释放托管对象
        _subscriptions.Dispose();
       
            
        
    }
}