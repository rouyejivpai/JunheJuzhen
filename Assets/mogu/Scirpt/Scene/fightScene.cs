using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.Gameplay.Tilemap;
using Tools.Runtime.SceneFlow;

namespace Tools.Runtime.Gameplay.Scene
{
    public class fightScene:baseScene
    {
        private TilemapWorld tw;
        private SceneController _sceneController;
        private levelConfig LevelConfig;
        public fightScene(levelConfig levelConfig)
        {
            this.LevelConfig = levelConfig;
        }
        public override void OnEnter()
        {
            //确保不处于暂停状态
            Services.Get<FightManager>().ChangeStop(false);
            _sceneController = Services.Get<SceneController>();
            tw = Services.Get<TilemapWorld>();
            //监听死亡事件
            Services.Get<SpawnbuttunPanel>().GenerateSpawnButton();
            
            Services.Get<EventBus>().OnUnitDied += Judgment;
            Services.Get<LevelManager>().LoadLevel(LevelConfig);
            Services.Get<SceneController>().Switchto("battleScene");
            //放音乐
            if (LevelConfig.level<=3)
            {
                Services.Get<AudioManager>().play("fight1");
            }
            else
            {
                Services.Get<AudioManager>().play("fight2");
            }
             
        }
    
        public override void OnStart()
        {
            Services.Get<LevelManager>().fightStart();
        }
        public override void OnUpdate()
        {
           
        }

        public override void OnExit()
        {
            Services.Get<EventBus>().OnUnitDied -= Judgment;
            //清理战场
            Services.Get<TilemapWorld>().Clear();
            //UnityEngine.Time.timeScale = 0;
            Services.Get<StateMachine>().ChangeState(new IdleState());
            Services.Get<FightManager>().ChangeStop(false);
        }
        
        //胜负判决
        private void Judgment(UnitStats unitStats)
        {
             tw = Services.Get<TilemapWorld>();
            var hasplayer = false;
            var hasenemy = false;
            //遍历所有单位，判断是否全灭
            foreach (var e in tw.Entities)
            {
                var unit = (UnitController)e;
                if (unit.camp == camp.enemy)
                {
                    hasenemy = true;
                }
                else if (unit.camp == camp.player)
                {
                    hasplayer = true;
                }

                //如果双方都有，继续游戏
                if (hasenemy&&hasplayer)
                {
                    return;
                }
            }
        
            //如果敌人全灭，进入胜利界面
            if (!hasenemy)
            {
                win();
            }

            if (!hasplayer)
            {
                lose();
            }
        }
        private void win()
        {
            //获取当前序号
            var currentIndex = Services.Get<LevelManager>().currentLevelConfig.level;
            
            if (currentIndex >= Services.Get<RuntimeData>().level)
            {
                Services.Get<RuntimeData>().level = currentIndex + 1;
            }

            
            //进入胜利界面
            _sceneController.open("win");
            _sceneController.Switchto(new WinScene());
        }
        private void lose()
        {
            Services.Get<RuntimeData>().PLAYING = false;
            _sceneController.open("lose");
            _sceneController.Switchto(new LoseScene());
            Services.Get<TilemapWorld>().Clear();
        }
    }
}