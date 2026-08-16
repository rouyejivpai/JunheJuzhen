using System;
using System.Collections.Generic;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using UnityEngine;
using tools.runtime.gameplay.mogu.Scirpt.Vfx;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "AttackColdSkill", menuName = "Skills/AttackColdSkill")]
    public  class AttackColdSkillSO : AttackSkillSO
    {
        
       public AttackColdSkillSO():base()
        {
           
        }
        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new AttackColdSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private  class AttackColdSkill : AttackSkill
        {
            public List<BuffData> buffsToApply;//攻击附带的buff列表

            public AttackColdSkill(SkillSO so) : base(so)
            {
                var attackSkillSo =( AttackColdSkillSO)so;
                this.buffsToApply = attackSkillSo.buffsToApply;
            }


            public override void ApplyDamageTo(SkillContext currentCtx)
            {
                base.ApplyDamageTo(currentCtx);
                
                
                Debug.Log("攻击造成伤害后附加冰冻buff");
                //在造成伤害后附加buff
                var buff = (ColdBuff) Services.Get<BuffService>().CreateRuntime(BuffId.Cold,currentCtx.Caster.stats);
                Debug.Log(buff);
                currentCtx.TargetUnit.BuffManager.Add(buff,currentCtx.Caster);
            }
        }

        
    }
}