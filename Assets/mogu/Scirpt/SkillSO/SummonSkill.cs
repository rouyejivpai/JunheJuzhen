using UnityEngine;
using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.Gameplay.Tilemap;

namespace Tools.Runtime.Gameplay
{

    [CreateAssetMenu(fileName = "SummonSkill", menuName = "Skills/SummonSkill")]
    public sealed class SummonSkillSO : SkillSO
    {
        public int distance; // 召唤物与施法者的距离
        public string summonId; // 需要在编辑器中指定召唤物的ID
        SummonSkillSO()
        {
            Id = "summon";
            Name = "召唤";
            cost = 0;
        }

        public override SkillBase CreateSkill(UnitCombat owner)
        {
            var skill = new SummonSkill(this);
            skill.summonId = summonId;
            skill.BindOwner(owner);
            return skill;
        }

        public class SummonSkill : SkillBase
        {
            public string summonId; // 需要在编辑器中指定召唤物的预制体
            public int distance; // 召唤物与施法者的距离

            public SummonSkill(SkillSO so) : base(so)
            {
                    var summonSkillSO = so as SummonSkillSO;
                    this.summonId = summonSkillSO.summonId;
                this.distance = summonSkillSO.distance;
            }

            public override void Execute(SkillContext ctx)
            {
                //召唤
                Services.Get<UnitService>().CreateUnit(summonId,ctx.TargetGrid.Pos);
                
            }

        }
    }
}