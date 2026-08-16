using System;
using System.Collections.Generic;
using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Vfx;
using Tools.Runtime.Gameplay.Tilemap;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "PiercingAttackSkill", menuName = "Skills/PiercingAttackSkill")]
    public sealed class PiercingAttackSkillSO : AttackSkillSO
    {
        PiercingAttackSkillSO()
        {
            Id = " PiercingAttack";
            Name = "穿刺攻击";
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new PiercingAttackSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class PiercingAttackSkill : AttackSkill
        {


            public PiercingAttackSkill(SkillSO so) : base(so)
            {

            }

            public override void Execute(SkillContext ctx)
            {
                var tw = Services.Get<TilemapWorld>();
                var currentCtxSnapshot = SkillContext.Copy(ctx);
                
                var start = currentCtxSnapshot.Caster.CurrentGrid.Pos;
                var end = currentCtxSnapshot.TargetUnit.CurrentGrid.Pos;
                var dir = (end - start).Normalized();
                
                var so = (PiercingAttackSkillSO)SkillSo;
                
                // 计算途径点，向dir方向延伸2格
                var waypoints = new List<GridVector>();
                waypoints.Add(start);
                
                var p1 = start + dir;
                var g1 = tw.GetGridAt(p1);
                
                var p2 = p1 + dir;
                var g2 = tw.GetGridAt(p2);
                
                var callbacks = new List<System.Action>();
                Action onComplete = () => {};
                
                if (g1 != null)
                {
                    waypoints.Add(p1);
                    if (g2 != null)
                    {
                        waypoints.Add(p2);
                        callbacks.Add(() => {
                            if (g1 != null && g1.Entities.Count > 0)
                            {
                                foreach(var ent in g1.Entities)
                                {
                                    if(ent is UnitController targetUnit && targetUnit.stats.Camp != currentCtxSnapshot.Caster.stats.Camp)
                                    {
                                        targetUnit.stats.TakeDamage(new Demage(damage, currentCtxSnapshot.Caster));
                                    }
                                }
                            }
                        });
                        
                        onComplete = () => {
                            if (g2 != null && g2.Entities.Count > 0)
                            {
                                foreach(var ent in g2.Entities)
                                {
                                    if(ent is UnitController targetUnit && targetUnit.stats.Camp != currentCtxSnapshot.Caster.stats.Camp)
                                    {
                                        targetUnit.stats.TakeDamage(new Demage(damage, currentCtxSnapshot.Caster));
                                    }
                                }
                            }
                        };
                    }
                    else
                    {
                        onComplete = () => {
                            if (g1 != null && g1.Entities.Count > 0)
                            {
                                foreach(var ent in g1.Entities)
                                {
                                    if(ent is UnitController targetUnit && targetUnit.stats.Camp != currentCtxSnapshot.Caster.stats.Camp)
                                    {
                                        targetUnit.stats.TakeDamage(new Demage(damage, currentCtxSnapshot.Caster));
                                    }
                                }
                            }
                        };
                    }
                }
                
                if (waypoints.Count < 2) return;
                
                // 终点不视为途经点，可以放在最后回调，也可以放在投射物完成回调
                
                //ctx.Caster.animator.SetTrigger("Attack");
                
                // 使用AnimationService的多段路径重载
                var asc = Services.Get<global::tools.runtime.gameplay.mogu.Scirpt.Vfx.AnimationService>();

                asc.Play(waypoints, callbacks, onComplete, so.GetProjectileSprite(), so.PlayOptions);
            }

        }
    }
}

