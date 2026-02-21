using System.Collections.Generic;
using Tools.Core;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

namespace Tools.Runtime.Gameplay
{
    public class UnitCombat : MonoBehaviour
    {
        private UnitStats stats;
        private MushroomSO data;
        private UnitController controller;

        public UnitStats Stats => stats;
        public UnitController Controller => controller;
        public MushroomSO Data => data;

        //技能列表
        [SerializeField] private List<SkillBase> skills = new List<SkillBase>();

        void Awake()
        {
            stats = GetComponent<UnitStats>();
            controller = GetComponent<UnitController>();
            data = controller.data;

            //初始化能力
            skills.Clear();
            foreach (SkillSO skill in data.Skills)
            {
                var runtimeSkill = skill.CreateSkill(this);
                if (runtimeSkill == null) continue;

                runtimeSkill.BindOwner(this);
                skills.Add(runtimeSkill);
            }
        }

        public void Attack(UnitController target)
        {
            //触发攻击动画
            controller.animator.SetTrigger("Attack");
            target.stats.TakeDamage(data.attackDamage);
        }

        public void Summon(GameObject prefab, Grid targetGrid)
        {
            Services.Get<TilemapWorld>().Spawn(prefab, targetGrid.Pos);
        }

        /// <summary>
        /// 通用施法入口：把目标与额外参数打包成 SkillContext，让技能实现不再依赖 Execute 重载。
        /// 目前 target 使用 UnitStats 只是你现有签名；内部会尽量解析成 UnitController。
        /// </summary>
        public void CastSkill(SkillBase skill, UnitStats target)
        {
            if (skill == null) return;

            var ctx = new SkillContext(this);
            if (target != null)
            {
                ctx.TargetUnit = target.GetComponent<UnitController>();
            }

            skill.Execute(ctx);
        }

        /// <summary>
        /// 未来更通用的重载：直接传 UnitController。
        /// </summary>
        public void CastSkill(SkillBase skill, UnitController target)
        {
            if (skill == null) return;

            var ctx = new SkillContext(this) { TargetUnit = target };
            skill.Execute(ctx);
        }

        /// <summary>
        /// 未来更通用的重载：直接传 Grid。
        /// </summary>
        public void CastSkill(SkillBase skill, Grid target)
        {
            if (skill == null) return;

            var ctx = new SkillContext(this) { TargetGrid = target };
            skill.Execute(ctx);
        }
    }
}