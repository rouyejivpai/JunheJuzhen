using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.Gameplay.Tilemap;
using System.Collections.Generic;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "AreaListenSkill", menuName = "Skills/AreaListenSkill")]
    public sealed class AreaListenSkillSO : SkillSO
    {
        public SparseGridIntMapRef Map;
        AreaListenSkillSO()
        {
            Id = "AreaListen";
            Name = "光环监听";
            cost = 0;
            Type = SkillType.Area;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new AreaListenSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class AreaListenSkill : AuraSkillBase
        {
            // 已订阅的格子（差量更新）
            private readonly HashSet<GridCell> _applied = new HashSet<GridCell>();
            private readonly HashSet<GridCell> _now = new HashSet<GridCell>();

            public AreaListenSkill(SkillSO so) : base(so)
            {
                Type = SkillType.Area;
                RefreshIntervalSeconds = 0.25f;
            }

            private void Subscribe(GridCell cell)
            {
                if (cell == null) return;
                cell.LocalUnitDead += Trigger;
                _applied.Add(cell);
            }

            private void Unsubscribe(GridCell cell)
            {
                if (cell == null) return;
                cell.LocalUnitDead -= Trigger;
                _applied.Remove(cell);
            }

            protected override void RefreshAura(SkillContext ctx)
            {
                // 光环：以施法者当前格子为中心
                var caster = ctx?.Caster;
                if (caster == null) return;

                var so = SkillSo as AreaListenSkillSO;
                if (so == null) return;

                var map = so.Map;
                if (map.inline == null) return;

                var world = Services.Get<TilemapWorld>();
                if (world == null) return;

                var casterGrid = caster.CurrentGrid;
                if (casterGrid == null) return;

                var casterpos = casterGrid.Pos;

                _now.Clear();

                // 计算当前应该监听的格子集合
                foreach (var entry in map.inline.Entries)
                {
                    var pos = new GridVector(entry.pos);
                    var g = world.GetGridAt(pos + casterpos);
                    if (g is not GridCell cell) continue;

                    _now.Add(cell);

                    if (_applied.Contains(cell)) continue;

                    Debug.Log("给格子 " + cell.name + " 施加监听Buff");
                    Subscribe(cell);
                }

                // 取消：离开覆盖集合 / 格子失效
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
                            Unsubscribe(toRemove[i]);
                    }
                }
            }

            protected override void OnDeactivated()
            {
                // 统一清理所有订阅
                if (_applied.Count == 0) return;

                foreach (var cell in _applied)
                {
                    if (cell == null) continue;
                    cell.LocalUnitDead -= Trigger;
                }
                _applied.Clear();
                _now.Clear();
            }

            private void Trigger(UnitStats stats)
            {
                Debug.Log($"格子死亡了，触发光环效果！");
                Services.Get<RuntimeData>().AddStore(20, stats.transform);
            }
            
        }
    }
}
