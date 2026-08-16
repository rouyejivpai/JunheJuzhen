using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.Gameplay.Tilemap;
using System.Collections.Generic;

namespace Tools.Runtime.Gameplay.mogu
{
    /// <summary>
    /// 光环型能力：对施法者所在格子周围 N 格范围内的格子施加 GridoutputBuff。
    /// 
    /// 设计：
    /// - 这是一个 SkillSO，挂到 MushroomSO.Skills 中即可。
    /// - 执行方式：你可以在单位出生/进入战斗时 Cast 一次，让光环常驻；
    ///   或者做成持续时间，在外部定时结束后调用 Stop()。
    /// - 施加/移除都通过格子上的 BuffManager（IBuffTarget 约定）来管理。
    /// </summary>
    [CreateAssetMenu(fileName = "AuraOutputBuff", menuName = "Skills/AuraOutputBuff")]
    public sealed class AuraOutputBuffSO : SkillSO
    {
        [Min(0)]
        public int range = 2;

        //public SparseGridIntMapRef Map;

        
        // 一个稳定的 id，避免重复施加（同单位同光环只存在一份）
        public string buffId = "aura.grid.output";


        public override SkillBase CreateSkill(UnitCombat owner)
        {

            var skill = new AuraOutputBuffSkill(range, buffId+"_"+owner.UnitId,this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class AuraOutputBuffSkill : AuraSkillBase
        {
            private readonly int _range;
            private readonly string _buffId;

            // 已施加过 buff 的格子集合（用于差量更新/退出时清理）
            private readonly HashSet<GridCell> _applied = new HashSet<GridCell>();

            // 复用一个集合，避免每次 tick new HashSet 导致 GC
            private readonly HashSet<GridCell> _now = new HashSet<GridCell>();

            public AuraOutputBuffSkill(int range, string buffId,SkillSO so):base(so)
            {
                Type = SkillType.Area;
                _range = range;
                _buffId = string.IsNullOrWhiteSpace(buffId) ? "aura.grid.output" : buffId;
                this.Type = SkillType.Area;

                // 输出型光环通常不需要太高频率刷新（位置变化/目标变化），给个默认节流。
                RefreshIntervalSeconds = 0.25f;
            }

            private void ApplyToCell(UnitController caster, GridCell cell, int value)
            {
                if (caster == null || cell == null) return;

                // 让格子自己的 BuffManager 管理 Buff；source 用 skill 自身便于统一移除。
                cell.BuffManager.Add(cell.output, new FloatBuff(_buffId + "_" + cell.Id, value),
                    sourceOverride: this);
            }

            protected override void RefreshAura(SkillContext ctx)
            {
                var caster = ctx?.Caster;
                if (caster == null) return;

                var center = caster.CurrentGrid;
                if (center == null) return;

                var world = Services.Get<TilemapWorld>();
                if (world == null) return;

                // 先求出范围内格子，用于“离开范围”的清理
                var gridsInRange = world.GetGridsInRange(center, _range);
                if (gridsInRange == null) return;

                var so = SkillSo as AuraOutputBuffSO;
                if (so == null) return;

                var map = so.Map;
                var casterpos = caster.CurrentGrid.Pos;

                _now.Clear();

                // 计算“当前应该被施加的格子集合”，并对新增格子施加 buff
                foreach (var entry in map.inline.Entries)
                {
                    var pos = new GridVector(entry.pos);
                    var g = world.GetGridAt(pos + casterpos);
                    if (g is not GridCell cell) continue;

                    _now.Add(cell);
                    if (_applied.Contains(cell)) continue;

                    ApplyToCell(caster, cell, entry.value);
                    _applied.Add(cell);
                }

                // 移除：离开覆盖集合 / 格子失效（被销毁）
                if (_applied.Count > 0)
                {
                    List<GridCell> toRemove = null;
                    foreach (var old in _applied)
                    {
                        if (old == null || !_now.Contains(old))
                        {
                            toRemove ??= new List<GridCell>();
                            toRemove.Add(old);
                        }
                    }

                    if (toRemove != null)
                    {
                        for (int i = 0; i < toRemove.Count; i++)
                        {
                            var cell = toRemove[i];
                            if (cell != null)
                                cell.BuffManager.RemoveBySource(this);
                            _applied.Remove(cell);
                        }
                    }
                }
            }

            protected override void OnDeactivated()
            {
                
                // 清理所有已施加的 buff
                if (_applied.Count == 0) return;

                foreach (var cell in _applied)
                {
                    if (cell == null) continue;
                    cell.BuffManager.RemoveBySource(this);
                }
                _applied.Clear();
                _now.Clear();
            }

            /// <summary>
            /// 兼容旧接口：外部想主动停止时可调用。
            /// </summary>
            public void Stop(SkillContext ctx)
            {
                SetActive(false);
            }
        }
    }
}
