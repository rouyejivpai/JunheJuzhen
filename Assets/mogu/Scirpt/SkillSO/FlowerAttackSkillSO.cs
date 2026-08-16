using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using UnityEngine;
using tools.runtime.gameplay.mogu.Scirpt.Vfx;

namespace Tools.Runtime.Gameplay
{
    [CreateAssetMenu(fileName = "AttackSkill", menuName = "Skills/FlowerAttackSkill")]
    public sealed class FlowerAttackSkillSO : SkillSO
    {
        public int AttackDamage;//造成的伤害数值
        public int AttackRange;//攻击范围
        public string sonId;//生成物体的id
        FlowerAttackSkillSO()
        {
            Id = "flower_attack";
            Name = "花粉攻击";
            cost = 50;
        }

        [Header("Projectile (Optional)")]
        [SerializeField] private bool useProjectile;

        [SerializeField] private AnimationClip animation;
        [SerializeField] private Sprite projectileSprite;
        [SerializeField, Min(0.01f)] private float projectileDuration = 0.25f;
        [SerializeField] private bool resolveDamageOnProjectileEnd = true;
        public AnimationService.PlayOptions PlayOptions;
        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new FlowerAttackSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        public sealed class FlowerAttackSkill : SkillBase
        {
            public int AttackDamage;//造成的伤害数值
            public int AttackRange;//攻击范围
            
            public string sonId;//生成物体的id

            public FlowerAttackSkill(SkillSO so) : base(so)
            {
                var So = (FlowerAttackSkillSO)so;
                this.AttackDamage = So.AttackDamage;
                this.sonId = So.sonId;
                this.AttackRange = So.AttackRange;
            }

            public override void Execute(SkillContext ctx)
            {
                if (ctx == null) throw new System.ArgumentNullException(nameof(ctx));
                if (ctx.Caster == null) throw new System.InvalidOperationException("SkillContext.Caster 不能为空");

                var targetGrid = ctx.TargetGrid;
                if (targetGrid == null) throw new System.InvalidOperationException("SkillContext.TargetGrid 不能为空");
                var caster = ctx.Caster;
                var summonId = sonId;

                caster.animator.SetTrigger("Attack");

                var so = (FlowerAttackSkillSO)SkillSo;

                //命中后执行方法
                void ApplyDamageTo()
                {
                    //判断命中位置是否有单位
                    if (targetGrid.Entities.Count > 0)
                    {
                        //如果已有单位
                        var tarunit = targetGrid.Entities[0] as UnitController;
                        if (tarunit != null && tarunit.stats.Camp != caster.stats.Camp)
                        {
                            //如果阵营不同，造成伤害
                            tarunit.stats.onDamaged.CurrentValue?.Invoke(new Demage(AttackDamage, caster));
                            Debug.Log("造成了"+AttackDamage);
                        }
                    }
                    else
                    {
                        //如果没有单位则生成物体
                        Services.Get<UnitService>().CreateUnit(summonId, targetGrid.Pos);
                        //Debug.Log("ctx.TargetGrid.Pos" + targetGrid.Pos);
                    }
                }


                if (so.useProjectile)
                {
                    //Debug.Log(targetGrid.Pos);
                    As.Play(caster.Pos, targetGrid.Pos, ApplyDamageTo, so.projectileSprite, so.PlayOptions);
                }
                else
                {
                    // Animator 版本：AnimationService.Play(grid, onComplete, AnimationClip) 会用 clip.name 映射到 Animator stateName
                    As.Play(targetGrid.Pos, ApplyDamageTo, so.animation);
                }
            }

        }
    }
}