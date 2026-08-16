using System;
using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Buff;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "StoreBuffSkill", menuName = "Skills/StoreBuffSkill")]
    public sealed class StoreBuffSkillSO : SkillSO
    {
        [SerializeField] private float buffvalue = 100;
        StoreBuffSkillSO()
        {
            Id = "store_buff";
            Name = "储存Buff";
            cost = 0;
            Type = SkillType.Area;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new StoreBuffSkill(this,buffvalue);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class StoreBuffSkill : SkillBase
        {

            private float buffvalue = 100;
            public StoreBuffSkill(SkillSO so,float value) : base(so)
            {
                Type = SkillType.Area;
                buffvalue = value;
            }

            public override void Execute(SkillContext ctx)
            {
                var caster = ctx?.Caster;
                if (caster == null) return;
                //获取储存上限属性
                var maxStore = Services.Get<RuntimeData>().MaxStore;
                
                //施加Buff
                caster.BuffManager.Add(maxStore,new FloatBuff("storebuff"+caster.UnitId,buffvalue),caster);
            }

        }
    }
}

