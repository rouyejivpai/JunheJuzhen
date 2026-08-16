using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "DeathwordSkill", menuName = "Skills/DeathwordSkill")]
    public sealed class DeathwordSkillSO : SkillSO
    {
        DeathwordSkillSO()
        {
            Id = "attack";
            Name = "攻击";
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new DeathwordSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class DeathwordSkill : SkillBase
        {


            public DeathwordSkill(SkillSO so) : base(so)
            {

            }

            public override void Init(UnitCombat combat)
            {
                combat.Controller.OnDeathWord.BaseValue += OnDeathWord;
            }
            
             private void OnDeathWord(UnitStats stats)
             {
                 if (stats.killer.camp == camp.player )
                 {
                     //如果是玩家杀死的
                     Services.Get<RuntimeData>().AddStore(50,stats.transform);
                     
                 }
             }
            public override void Execute(SkillContext ctx)
            {

            }

        }
    }
}