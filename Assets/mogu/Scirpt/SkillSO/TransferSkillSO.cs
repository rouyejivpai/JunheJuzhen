using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.Gameplay.Tilemap;
using tools.runtime.gameplay.mogu.Scirpt.Vfx;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "TransferSkill", menuName = "Skills/TransferSkill")]
    public sealed class TransferSkillSO : SkillSO
    {
       // public SparseGridIntMapRef Map;
        
        [Header("Projectile (Optional)")]
        [SerializeField] private bool useProjectile;

        [SerializeField] private AnimationClip animation;
        [SerializeField] private Sprite projectileSprite;
        [SerializeField, Min(0.01f)] private float projectileDuration = 0.25f;
        [SerializeField] private bool resolveEffectOnProjectileEnd = true;
        public AnimationService.PlayOptions PlayOptions;
        
        public Sprite GetProjectileSprite() => projectileSprite;
        
        TransferSkillSO()
        {
            Id = "transfer";
            Name = "转运";
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new TransferSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        public sealed class TransferSkill : SkillBase
        {

            public SparseGridIntMapRef Map;
            public TransferSkill(SkillSO so) : base(so)
            {
                var tso = (TransferSkillSO)so;
                this.Map = tso.Map;
            }

            public override void Init(UnitCombat combat)
            {
                base.Init(combat);
                
            }

            public override void Execute(SkillContext ctx)
            {
                if (ctx == null) throw new System.ArgumentNullException(nameof(ctx));
                if (ctx.Caster == null) throw new System.InvalidOperationException("SkillContext.Caster 不能为空");

                Debug.Log($"[转运技能] {ctx.Caster.name} 触发了Execute");

                if (ctx.Caster.animator.runtimeAnimatorController != null)
                {
                    ctx.Caster.animator.SetTrigger("Attack");
                }

                var tw = Services.Get<TilemapWorld>();
                var currentPos = ctx.Caster.CurrentGrid.Pos;

                if (Map == null || Map.inline == null)
                {
                    Debug.LogWarning("[转运技能] Map 或 Map.inline 为空！");
                    return;
                }
                
                var so = (TransferSkillSO)SkillSo;
                Debug.Log($"[转运技能] Map包含 {Map.inline.Entries.Count} 个条目。");

                // 根据施法者朝向旋转地图，再遍历旋转后的条目
                var rotatedMap = ctx.Caster.dir.TransposeMap(Map.inline);
                foreach (var entry in rotatedMap.Entries)
                {
                    var pos = new GridVector(entry.pos);
                    var targetPos = pos + currentPos;
                    var g = tw.GetGridAt(targetPos);
                    
                    Debug.Log($"[转运技能] 检查偏移 {pos}，目标位置 {targetPos}，格子是否为空？{g == null}");

                    if (g is GridCell cell)
                    {
                        Debug.Log($"[转运技能] 目标格子包含 {cell.Entities.Count} 个实体。");
                       //检查格子上是否有单位,,如果有且是友方单位，则增加资源储存
                       if (cell.Entities.Count > 0 && cell.Entities[0] is UnitController targetUnit)
                       {
                           Debug.Log($"[转运技能] 找到合法的UnitController：{targetUnit.name}，阵营：{targetUnit.camp}，施法者阵营：{ctx.Caster.camp}");
                           if (targetUnit != ctx.Caster && targetUnit.camp == ctx.Caster.camp)
                           {
                               Debug.Log($"[转运技能] 对 {targetUnit.name} 应用效果，数值为 {entry.value}");
                               void ApplyEffect()
                               {
                                   Debug.Log($"[转运技能] 添加资源 {entry.value} 到 {targetUnit.name}");
                                   targetUnit.stats.AddStore(entry.value);
                               }

                               if (so.useProjectile)
                               {
                                   As.Play(ctx.Caster.Pos, targetUnit.Pos, ApplyEffect, so.projectileSprite, so.PlayOptions);
                               }
                               else
                               {
                                   As.Play(targetUnit.Pos, ApplyEffect, so.animation);
                               }
                           }
                           else
                           {
                               Debug.Log("[转运技能] 验证失败：目标单位为施法者，或阵营不匹配。");
                           }
                       }
                    }
                }
            }

        }
    }
}
