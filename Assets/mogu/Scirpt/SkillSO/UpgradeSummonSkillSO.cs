using UnityEngine;
using Tools.Core;
using tools.runtime.gameplay.mogu.Scirpt.Buff;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "UpgradeSummonSkill", menuName = "Skills/UpgradeSummonSkill")]
    public sealed class UpgradeSummonSkillSO : SkillSO
    {
        public int up = 1;//每次升级增加的距离
        UpgradeSummonSkillSO()
        {
            Id = "UpgradeSummon";
            Name = "扩张召唤";
            
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new UpgradeSummonSkill(this);
            skill.BindOwner(owner);
            return skill;
        }

        private sealed class UpgradeSummonSkill : SkillBase
        {
            public int up = 1;//每次升级增加的距离

            public UpgradeSummonSkill(SkillSO so) : base(so)
            {
                var upgradeSo = (UpgradeSummonSkillSO)so;
                up = upgradeSo.up;
            }

            public override void Execute(SkillContext ctx)
            {
                //获取当前单位的召唤技能
                var summonSkill =(SummonSkillSO.SummonSkill) ctx.Owner.GetSkill("summon");
                if (summonSkill==null)
                {
                    Debug.LogError("当前单位没有召唤技能，无法升级");
                    return;
                }
                summonSkill.distance += up;
             
            }

        }
    }
}

