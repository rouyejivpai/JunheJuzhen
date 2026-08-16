﻿using System;
using System.Collections.Generic;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using UnityEngine;
using tools.runtime.gameplay.mogu.Scirpt.Vfx;
using Tools.Runtime.Gameplay.Tilemap;
using Grid = UnityEngine.Grid;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "AttackAreaSkill", menuName = "Skills/AttackAreaSkill")]
    public  class AttackAreaSkillSO : AttackSkillSO
    {
        public GameObject ExplosionEffectPrefab;//爆炸特效预制体
        public AttackAreaSkillSO():base()
        {
           
        }
        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new AttackAreaSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private  class AttackAreaSkill : AttackSkill
        {
            public List<BuffData> buffsToApply;//攻击附带的buff列表
            public GameObject ExplosionEffectPrefab;//爆炸特效预制体
            public AttackAreaSkill(SkillSO so) : base(so)
            {
                var attackSkillSo =( AttackAreaSkillSO)so;
                ExplosionEffectPrefab = attackSkillSo.ExplosionEffectPrefab;
            }


            public override void ApplyDamageTo(SkillContext currentCtx)
            {
                base.ApplyDamageTo(currentCtx);
                
                //获取范围内的单位
                var targets = Services.Get<TilemapWorld>().GetGridsInRange(currentCtx.TargetUnit.CurrentGrid);
                foreach (var g in targets)
                {
                    //爆炸动画
                    Services.Get<AnimationService>().Play(g.Pos,ExplosionEffectPrefab);
                    //对范围内的单位造成伤害
                    if (g.Entities.Count > 0)
                    {
                        var t= (UnitController) g.Entities[0];
                        //如果阵营不同
                        if (t.stats.Camp != currentCtx.Caster.stats.Camp)
                        {
                            //造成伤害
                            t.stats.TakeDamage(new Demage(damage,t));
                        }
                        
                    }
                }
            }
        }

        
    }
}