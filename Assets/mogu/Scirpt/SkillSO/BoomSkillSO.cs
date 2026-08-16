using System.Linq;
using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Vfx;
using Tools.Runtime.Gameplay.Tilemap;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "BoomSkill", menuName = "Skills/BoomSkill")]
    public sealed class BoomSkillSO : SkillSO
    {
        public int range;
        public int damage;
        public float targetTime;
        public GameObject EffectPrefab;
        BoomSkillSO()
        {
            Id = "boom";
            Name = "爆炸";
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new BoomSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class BoomSkill : SkillBase
        {
            public int range;
            public int damage;
            public float targetTime;
            public  GameObject EffectPrefab;
            public BoomSkill(SkillSO so) : base(so)
            {
                    var boomSo = (BoomSkillSO)so;
                    damage = boomSo.damage;
                    range = boomSo.range;
                    targetTime = boomSo.targetTime;
                    EffectPrefab = boomSo.EffectPrefab;
            }

            public override void Execute(SkillContext ctx)
            {

                if (targetTime>durationSeconds)
                {
                    return;
                }
                //释放动画
                Services.Get<AnimationService>().Play(ctx.Caster.Pos,EffectPrefab);
                //获取范围内的单位
                var targets = Services.Get<TilemapWorld>().GetGridsInMap(ctx.Caster.CurrentGrid, Map,true);
                
                //遍历造成伤害
                foreach (var target in targets)
                {
                    if (target.Entities != null )
                    {
                        //遍历单位施加伤害
                        foreach (var entity in target.Entities.ToList())
                        {
                            var c = (UnitController)entity;
                            if (c.combat != null && entity != ctx.Caster&&c.camp!=ctx.Caster.camp)
                            {
                                c.stats.onDamaged.CurrentValue?.Invoke(new Demage(damage, ctx.Caster));
                            }
                        }
                    }
                }
                //杀死自身
                ctx.Caster.stats.Die();
            }

        }
    }
}

