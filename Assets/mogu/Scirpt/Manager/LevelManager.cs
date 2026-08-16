using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using tools.runtime.gameplay.mogu.Scirpt.Buff;
using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Manager
{
    [Serializable]
    public struct levelConfig
    {
        public int level;
       public LevelConfigSO So;
       public bool isok=>state==LevelStateEnum.Unlocked;//是否已解锁
       public LevelStateEnum state;
       public GameObject buttun;//对应的UI按钮
    }
    public class LevelManager:MonoBehaviour
    {
        private TilemapWorld tw;
        public float sleeptime=30f;
        public LevelEnemyMapSO LevelEnemyMapSo;
        public GridSoMap gridTypeSoMap;
        public List<levelConfig> levelConfigs;
        public levelConfig  currentLevelConfig;
        public TextMeshProUGUI countdownText;
        [Header("教学关设置")]
        public levelConfig TestlevelConfig;
        
        private void Awake()
        {
            Services.Register(this);
           
        }

        private void Start()
        {
            tw = Services.Get<TilemapWorld>();
            for(int i = 0; i < levelConfigs.Count; i++)
            {
                //初始化·关卡按钮的属性
                var levelConfig = levelConfigs[i];
                var button = levelConfig.buttun.GetComponent<LevelBtnController>();
                button.setState(levelConfig);
            }
        }
        public void UpateLevelUI()
        {
            int l = Services.Get<RuntimeData>().level;
            for (int i = 0; i < levelConfigs.Count; i++)
            {
                var levelConfig = levelConfigs[i];
                if (levelConfig.level==l)
                {
                    levelConfig.state = LevelStateEnum.Unlocked;
                    levelConfig.buttun.GetComponent<LevelBtnController>().setState(levelConfig);
                    
                }
                else
                {
                    if (levelConfig.level<l)
                    {
                        levelConfig.state = LevelStateEnum.Completed;
                        levelConfig.buttun.GetComponent<LevelBtnController>().setState(levelConfig);

                    }
                    else
                    {
                        levelConfig.state = LevelStateEnum.Locked;
                        levelConfig.buttun.GetComponent<LevelBtnController>().setState(levelConfig);

                    }
                }
            }
        }
        
        
        
        //加载关卡
        public void LoadLevel(levelConfig level)
        {
            Services.Get<RuntimeData>().currentStore = 200;
            currentLevelConfig = level;
            tw.LoadMapConfig(level.So.MapConfig);
           LoadMap(level.So.girdTypeMapSo);
           LoadMapEntity(level.So.enemyMapSo);
           //fightStart();
        }
        
        //根据配置初始化地形
        private void LoadMap(GirdTypeMapSO map)
        {
            foreach (var entry in map.Entries)
            {
                //获取类型
                var t= entry.value;
                
                //获取位置
                var pos = new GridVector(entry.pos);
                 var grid =tw.GetGridAt(pos) as GridCell;
                 
                //设置地形
                grid.type = t;
            }
        }
        //根据SO配置初始化实体
        private void LoadMapEntity( LevelEnemyMapSO LevelEnemyMapSo)
        {
            this.LevelEnemyMapSo = LevelEnemyMapSo;
            foreach (var config in this.LevelEnemyMapSo.Entries)
            {
               // var so = config.value.So as MushroomSO;
                var id = config.value.id;
                var pos =new GridVector( config.pos);

                var  unitController= Services.Get<UnitService>().CreateUnit(id , pos);
                //施加睡眠buff
                if (unitController.camp==camp.enemy)
                {
                    var buff = new SleepBuff("sleep"+unitController.UnitId,durationSeconds:30f);
                                    buff = (SleepBuff)Services.Get<BuffService>().CreateRuntime(BuffId.Sleep);
                                    //给睡眠时间加一个随机数
                                    var random = new System.Random();
                                    var randomSleepTime = sleeptime + (float)(random.NextDouble() * 6f - 3f); // 随机数在 -5 到 +5 之间
                                    buff.DurationSeconds = randomSleepTime;
                                    unitController.BuffManager.Add(unitController.ai.canAction, buff, null);
                }
                

            }
        }
        
        public void fightStart()
        {
            StartCoroutine(CountdownCoroutine());
        }
        IEnumerator CountdownCoroutine()
        {
            countdownText.gameObject.SetActive(true);
            UnityEngine.Time.timeScale = 0f;
            
    
            // 为每个数字创建带缩放效果的序列
            yield return ShowNumberWithPop("3");
            yield return ShowNumberWithPop("2");
            yield return ShowNumberWithPop("1");
            yield return ShowNumberWithPop("开战！", 0.5f, 1.5f);
    
            countdownText.gameObject.SetActive(false);
            UnityEngine.Time.timeScale = 1f;
        }

        IEnumerator ShowNumberWithPop(string text, float duration = 1f, float popScale = 1.3f)
        {
            countdownText.text = text;
            countdownText.transform.localScale = Vector3.one;
    
            // 弹跳效果：快速放大再回弹
            countdownText.transform.DOScale(popScale, 0.2f).SetUpdate(true);  // SetUpdate(true)是关键
            yield return new WaitForSecondsRealtime(0.2f);
            countdownText.transform.DOScale(1f, 0.1f).SetUpdate(true);
    
            // 剩余时间等待
            float remainingTime = duration - 0.3f;
            if (remainingTime > 0)
                yield return new WaitForSecondsRealtime(remainingTime);
        }
        
        //勇于测试的快速胜利
        public void LevelEnd()
        {
            //直接清除所有敌人
            var units = tw.Entities;
            foreach (var unit in units.ToList())
            {
                var u = unit as UnitController;
                if (u.stats.Camp == camp.enemy)
                {
                    u.stats.TakeDamage(new Demage(999));
                }
            }
        }
    }
}