using System;
using System.Collections.Generic;
using System.Linq;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using UnityEngine;
using Tools.Runtime.Gameplay.Tilemap;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using Grid = Tools.Runtime.Gameplay.Tilemap.Grid;

namespace Tools.Runtime.Gameplay
{
    public class UnitCombat : MonoBehaviour
    {
        private UnitStats stats;
        private MushroomSO data;
        private UnitController controller;
        public  string UnitId => controller.UnitId;
        public UnitStats Stats => stats;
        public UnitController Controller => controller;
        public MushroomSO Data => data;

        //可buff的能力接口
        public Buffable<Action<float>> Mine ;
        public Buffable<SkillBase> AttackSkill = new Buffable<SkillBase>(null);//传参是目标格子
        public Buffable<Action<SkillContext>> Attack = new Buffable<Action<SkillContext>>(null);
        
        
        //采集计时器
        private float mineTime=0;
        public float MineInterval = 1f;//采集间隔时间
        public void mine(float deltaTime)
        {
            mineTime += deltaTime;
            if (mineTime >= MineInterval)
            {
                mineTime = 0;
                stats.AddStore(controller.CurrentGridCell.Output);
            }
        }
        //技能列表
        [SerializeField] public List<SkillBase> skills = new List<SkillBase>();
        // 技能索引（查找用）：SkillId -> SkillBase
        private readonly Dictionary<string, SkillBase> _skillsById = new Dictionary<string, SkillBase>();

        //技能字典
         public SkillBase GetSkill(string id) => _skillsById.TryGetValue(id, out var skill) ? skill : null;

        public void Init()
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
                            if (!string.IsNullOrEmpty(skill.Id))
                            {
                                _skillsById[skill.Id] = runtimeSkill;
                            }
            
                        }

                        foreach (var skill in skills)
                        {
                            skill.Init(this);
                        }
                        Attack.SetBaseValue(UseAttack);
                        Mine = new Buffable<Action<float>>(mine);
                        
                        
                        //初始化光环能力
                        foreach (var skill in skills)
                        {
                            // if (skill.Type == SkillType.Area)
                            // {
                            //     //修改成选择性buff来启用光环
                            //
                            //     skill.Execute(new SkillContext(this){});
                            //     Debug.Log("设置光环技能："+skill.Name );
                            // }
                             if (skill.Type == SkillType.Attack)
                            {
                                AttackSkill.SetBaseValue(skill);
                                Debug.Log("设置攻击技能：" );
                            }
                        }
                        
        }
        private void Start()
        {
            
        }

        public void UseAttack(SkillContext target)
        {
            //触发攻击动画
            
            var ok=TryCastSkill(AttackSkill.BaseValue, target); 
                if (ok)
                {
                    if (controller.animator.runtimeAnimatorController != null)
                    {
                        controller.animator.SetTrigger("Attack"); 
                    }
                    
                                
                }
              
        }


        //释放自动技能
        public void UseSecondarySkills(float deltaTime)
        {
            foreach (var skill in skills.ToList())
            {
                //如果技能是自动执行的则尝试释放
                if (skill.auto)
                {
                    skill.durationSeconds += deltaTime;
                    TryCastSkill(skill, new SkillContext(this));
                }
            }
        }

        //一个重载：通过技能id尝试施法
        public bool TryCastSkill(string skill,SkillContext context)
        {
                return  TryCastSkill(_skillsById[skill], context);
        }
        //尝试使用技能：可以在这里添加公共的施法前检查（例如：资源、冷却等），成功后调用 CastSkill。
        public bool TryCastSkill(SkillBase skill,SkillContext context)
        {
            //检查资源数量
            if (skill.cost<=stats.currentStore.Value&&skill.isReady)
            {
                //扣减资源
                stats.currentStore.Value -= skill.cost;
                //释放法术
                CastSkill(skill, context);
                skill.isReady = false;
                skill.cdAcc = 0;
                return true;
            }
            else
            {
                return false;
            }
        }
        //释放技能
        public void CastSkill(SkillBase skill, SkillContext context)
        {
            if (skill == null) return;
            skill.Execute(context);
        }
        



        private void OnDestroy()
        {
            //执行所以技能的清理逻辑（例如：退订事件、移除buff等）
            foreach (var skill in skills)
            {
                skill.Destroy();
            }
        }
        
        
    }
}