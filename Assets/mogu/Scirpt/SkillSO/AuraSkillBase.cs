using Tools.Core;
using tools.runtime.gameplay.Buff;
using Tools.Runtime.Gameplay.Manager;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.Time;
using UnityEngine;

namespace Tools.Runtime.Gameplay
{
    /// <summary>
    /// 光环类技能基类：
    /// - 监听 EventBus.OnAuraTick 作为统一更新节拍
    /// - 每次 Tick：先检查激活条件是否变化（EvaluateActive），再在激活时刷新光环效果（RefreshAura）
    /// 
    /// 继承者需要实现：
    /// - EvaluateActive：判断当前应该激活/关闭（可包含扣费、状态检查等）
    /// - RefreshAura：在激活状态下刷新施加/移除（范围、目标集合等）
    /// </summary>
    public abstract class AuraSkillBase : SkillBase
    {
        protected SkillContext Context { get; private set; }

        /// <summary>
        /// 刷新间隔（秒）。0 表示每个 AuraTick 都刷新。
        /// 说明：EventBus.OnAuraTick 本身可能也已按全局间隔触发，这里是每个光环自己的二次节流。
        /// </summary>
        protected float RefreshIntervalSeconds { get; set; } = 0.25f;

        private float _acc;
        //记录当前地块和消耗资源的buff
            private GridCell _currentGrid =null;
            private FloatBuff _costBuff=null;

            // 是否已经订阅了事件（避免重复订阅/重复退订）
            private bool _subscribed;

        protected AuraSkillBase(SkillSO skillSo) : base(skillSo)
        {
            Type = SkillType.Area;
        }

        public override void Init(UnitCombat combat)
        {
            base.Init(combat);
            Execute(new SkillContext(combat));
        }

        public override void Execute(SkillContext ctx)
        {
            Context = ctx;

            //监听光环更新事件（只订阅一次）
            if (!_subscribed)
            {
                //Services.Get<EventBus>().OnAuraTick += OnAuraTick;
                Services.Get<TimeManager>().OnTick+= OnAuraTick;
                _subscribed = true;
            }

            //触发光环更新
            Services.Get<EventBus>().OnAuraTick?.Invoke();
        }

        public override void SetActive(bool active)
        {
            if (active == IsActive) return;

            if (active)
            {
                IsActive = true;
            }
            else
            {
                IsActive = false;

                // 关闭时清理光环效果
                try { OnDeactivated(); }
                finally
                {
                    // 关闭时也退订，避免单位死亡后仍残留回调
                    //UnsubscribeAuraTick();

                    // 同时移除用于激活的“消耗/条件 buff”，否则光环虽关但消耗仍可能残留
                    //CleanupCostBuff();
                }
            }
        }

        private void OnAuraTick(float deltaTime)
        {
            OnAuraTick();
        }
        private void OnAuraTick()
        {
            var ctx = Context;
            if (ctx == null) return;

            // caster 被销毁/移除时，主动收尾（否则会继续占用事件回调）
            if (ctx.Caster == null || ctx.Caster.gameObject == null)
            {
                ForceCleanup();
                return;
            }

            // 1) 检查激活条件（例如：跟随移动重新挂载消耗buff）
            EvaluateActive(ctx);

            if (!IsActive) return;

            // 2) 刷新光环效果
            RefreshAura(ctx);
        }

        /// <summary>
        /// 评估当前是否应该处于激活状态。
        /// 注意：如果这里进行“扣费”，请确保不会在每个 tick 重复扣费（可以用标记位）。
        /// </summary>
        protected virtual void EvaluateActive(SkillContext ctx)
        {
            //获取当前施法者所在格子
            var currentGrid = ctx.Caster.CurrentGrid as GridCell;
            //检查当前所处的格子是否发生变化，保证条件消耗buff始终在当前所在的格子上
            if (currentGrid!=_currentGrid)
            {
                //如果有之前的buff，先移除
                if (_currentGrid!=null&&_costBuff!=null)
                {
                    _currentGrid.BuffManager.RemoveBySource(this);
                }
                //在新的格子上添加buff
                if (currentGrid != null)
                {
                    //buff的id可以用技能id+施法者id保证唯一性，数值为负表示扣资源，回调函数是记录激活状态
                    var buff= new FloatBuff(ctx.Caster.UnitId+this.Id, -this.cost,0); 
                    currentGrid.BuffManager.Add(currentGrid.Output,buff, this);
                    _currentGrid = currentGrid;
                    _costBuff = buff;
                }
            }

            //Debug.Log(currentGrid.Output.ToString());
            //评估激活状态是否需要改变
            //实际产出大于等于0或资源存量大于0
            if (currentGrid.Output >= 0 || ctx.Caster.stats.currentStore.Value > 0)
            {
                SetActive(true);
            }
            else
            {
                SetActive(false);
            }
        }

        /// <summary>
        /// 刷新光环效果：施加/移除 Buff、同步覆盖范围等。
        /// 仅在激活状态下调用。
        /// </summary>
        protected abstract void RefreshAura(SkillContext ctx);

        /// <summary>
        /// 从激活切到关闭时调用：用于清理已施加的 Buff。
        /// 默认不做任何事。
        /// </summary>
        protected virtual void OnDeactivated() { }

        private void CleanupCostBuff()
        {
            if (_currentGrid != null)
            {
                // 用 source 移除即可（只会移除本 skill 挂上去的 cost buff）
                _currentGrid.BuffManager.RemoveBySource(this);
            }
            _currentGrid = null;
            _costBuff = null;
        }

        private void UnsubscribeAuraTick()
        {
            if (!_subscribed) return;

            if (Services.IsRegistered<EventBus>())
            {
                var bus = Services.Get<EventBus>();
                //bus.OnAuraTick -= OnAuraTick;
                Services.Get<TimeManager>().OnTick -= OnAuraTick;
            }

            _subscribed = false;
        }

        /// <summary>
        /// 强制清理：用于 caster 已销毁/上下文失效时。
        /// </summary>
        private void ForceCleanup()
        {
            // 先清理效果再退订
            try
            {
                if (IsActive)
                    OnDeactivated();
            }
            finally
            {
                IsActive = false;
                CleanupCostBuff();
                UnsubscribeAuraTick();
                Context = null;
            }
        }
        
        //销毁生命周期
        public override void Destroy()
        {
            Debug.Log("销毁光环技能 " + Id);
            ForceCleanup();
        }
    }
}
