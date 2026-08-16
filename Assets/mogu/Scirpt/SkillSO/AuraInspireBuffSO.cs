using System.Collections.Generic;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine;

namespace Tools.Runtime.Gameplay.mogu
{
    /// <summary>
    /// 能力[40]：持续 - 对距离 2 的所有我方蘑菇施加“鼓舞”
    /// “鼓舞”：每 2 秒，增加 2 资源。
    /// 
    /// 实现方式：
    /// - 与 AuraOutputBuffSO 一致：执行后扣一次 cost，用于激活光环
    /// - 激活后：协程周期刷新范围内单位集合，对新进入范围的单位施加 InspireBuff；离开范围移除
    /// - InspireBuff 作用于 UnitCombat.Mine（可 buff 的采集能力），通过包裹 Mine 回调实现“每 2s +2”
    /// </summary>
    [CreateAssetMenu(fileName = "AuraInspireBuff", menuName = "Skills/AuraInspireBuff")]
    public sealed class AuraInspireBuffSO : SkillSO
    {
        [Min(0)]
        public int range = 2;

        [Min(0.05f)]
        public float refreshInterval = 0.25f;

        // 一个稳定的 id（同单位同光环只存在一份）
        public string buffId = "aura.inspire";

        [Min(0.01f)]
        public float intervalSeconds = 2f;

        public float addAmount = 2f;

        public BuffId buff;
        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var id = string.IsNullOrWhiteSpace(buffId) ? "aura.inspire" : buffId;
            var skill = new AuraInspireBuffSkill(this, $"{id}_{owner.UnitId}");
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class AuraInspireBuffSkill : AuraSkillBase
        {
            private readonly AuraInspireBuffSO _so;
            private readonly string _id;
            public BuffId _buff;
            // 当前已经施加鼓舞的目标
            private readonly HashSet<UnitCombat> _applied = new HashSet<UnitCombat>();

            public AuraInspireBuffSkill(AuraInspireBuffSO so, string id) : base(so)
            {
                _so = so;
                _id = id;
                RefreshIntervalSeconds = _so.refreshInterval;
                _buff = _so.buff;
            }

            protected override void RefreshAura(SkillContext ctx)
            {
                var caster = ctx?.Caster;
                if (caster == null) return;

                var center = caster.CurrentGrid;
                if (center == null) return;

                var world = Services.Get<TilemapWorld>();
                if (world == null) return;

                var grids = world.GetGridsInRange(center, _so.range);
                if (grids == null) return;

                var now = new HashSet<UnitCombat>();

                foreach (var g in grids)
                {
                    if (g == null || g.Entities == null || g.Entities.Count == 0) continue;

                    for (int i = 0; i < g.Entities.Count; i++)
                    {
                        if (g.Entities[i] is not UnitController unit) continue;

                        // 我方：Camp 一致
                        if (unit.stats == null || caster.stats == null) continue;
                        if (unit.stats.Camp != caster.stats.Camp) continue;

                        var combat = unit.GetComponent<UnitCombat>();
                        if (combat == null) continue;

                        // 只对蘑菇
                        if (combat.Data == null) continue;

                        now.Add(combat);
                        if (_applied.Contains(combat)) continue;

                         var buff = Services.Get<BuffService>().CreateRuntime(_buff, combat) as InspireBuff;
                        // var buff = new InspireBuff(_id + "_" + combat.UnitId, combat, _so.intervalSeconds, _so.addAmount);
                        unit.BuffManager.Add(combat.Mine, buff, sourceOverride: this);
                        _applied.Add(combat);
                    }
                }

                // 移除离开范围/被销毁的
                if (_applied.Count > 0)
                {
                    List<UnitCombat> toRemove = null;
                    foreach (var old in _applied)
                    {
                        if (old == null || old.Controller == null || !now.Contains(old))
                        {
                            toRemove ??= new List<UnitCombat>();
                            toRemove.Add(old);
                        }
                    }

                    if (toRemove != null)
                    {
                        for (int i = 0; i < toRemove.Count; i++)
                        {
                            var t = toRemove[i];
                            if (t != null && t.Controller != null)
                                t.Controller.BuffManager.RemoveBySource(this);
                            _applied.Remove(t);
                        }
                    }
                }
            }

            protected override void OnDeactivated()
            {
                // 清理所有已施加的鼓舞
                if (_applied.Count > 0)
                {
                    foreach (var t in _applied)
                    {
                        if (t == null || t.Controller == null) continue;
                        t.Controller.BuffManager.RemoveBySource(this);
                    }
                    _applied.Clear();
                }
            }
        }
    }
}
