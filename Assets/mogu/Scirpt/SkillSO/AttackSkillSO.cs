using System;
using System.Collections.Generic;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using UnityEngine;
using tools.runtime.gameplay.mogu.Scirpt.Vfx;

namespace Tools.Runtime.Gameplay
{
    public struct BuffData
    {
        public BuffId buffId;
        public int stack;
    }
    [CreateAssetMenu(fileName = "AttackSkill", menuName = "Skills/AttackSkill")]
    public  class AttackSkillSO : SkillSO
    {
        public List<BuffData> buffsToApply;//攻击附带的buff列表
        public int damage;
        public AttackSkillSO()
        {
            Id = "attack";
            Name = "攻击";
            cost = 50;
        }

        [Header("Projectile (Optional)")]
        [SerializeField] private bool useProjectile;

        [SerializeField] private AnimationClip animation;
        [SerializeField] private Sprite projectileSprite;
        [SerializeField, Min(0.01f)] private float projectileDuration = 0.25f;
        [SerializeField] private bool resolveDamageOnProjectileEnd = true;
        public AnimationService.PlayOptions PlayOptions;
        
        public Sprite GetProjectileSprite() => projectileSprite;

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new AttackSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        public class AttackSkill : SkillBase
        {
            public List<BuffData> buffsToApply;//攻击附带的buff列表
            public Buffable<Action<SkillContext>> onHit;
            public SkillContext ctx;
            public int damage;
            public AttackSkill(SkillSO so) : base(so)
            {
                var attackSkillSo = (AttackSkillSO)so;
                this.buffsToApply = attackSkillSo.buffsToApply;
                this.damage = attackSkillSo.damage;
            }

            public virtual void ApplyDamageTo(SkillContext currentCtx)
            {
                if (currentCtx.TargetUnit==null) return;
               
                currentCtx.TargetUnit.stats.onDamaged.CurrentValue?.Invoke(new Demage(damage, currentCtx.Caster));
                                
            }
            public override void Execute(SkillContext ctx)
            {
                if (ctx == null) throw new System.ArgumentNullException(nameof(ctx));
                if (ctx.Caster == null) throw new System.InvalidOperationException("SkillContext.Caster 不能为空");

                if ( ctx.Caster.animator.runtimeAnimatorController!=null )
                {
                    ctx.Caster.animator.SetTrigger("Attack");
                }
                

                var so = (AttackSkillSO)SkillSo;

                var ctxSnapshot = SkillContext.Copy(ctx);

                ///执行演出，并装载回调
                if (so.useProjectile)
                {
                    As.Play(ctx.Caster.Pos, ctx.TargetUnit.Pos, () => ApplyDamageTo(ctxSnapshot), so.projectileSprite, so.PlayOptions);
                }
                else
                {
                    // Animator 版本：AnimationService.Play(grid, onComplete, AnimationClip) 会用 clip.name 映射到 Animator stateName
                    As.Play(ctx.TargetUnit.Pos, () => ApplyDamageTo(ctxSnapshot), so.animation);
                }
            }
            
            
        }
    }
}