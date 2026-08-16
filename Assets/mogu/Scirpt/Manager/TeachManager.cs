using System;
using Tools.Core;
using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Tools.Runtime.Gameplay.Scene;
using Tools.Runtime.SceneFlow;
using Tools.Runtime.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Tools.Runtime.Gameplay.Manager
{
    public interface ITeachStep
    {
        void Enter();
        void Execute();
        void Exit();
        bool IsCompleted();
    } 
    public class TeachManager:MonoBehaviour
    {
           
        public MapConfig mapConfig; // 教学关卡配置
        public int currentStep = 0;
        public GameObject teacherPrefab;// 教学NPC预制体
        [Header("UI References")]
        public GameObject biomassCrystalUI;     // 生物质结晶UI
        public GameObject leftMushroomCardUI;   // 左侧蘑菇卡片UI
        public GameObject shovelContainer;      // 铲子容器
        public List<GameObject> messagePanel; // 消息面板
        
        private ITeachStep _currentTeachStep;
        public Dictionary<int, ITeachStep> steps = new Dictionary<int, ITeachStep>();
        
        private void Awake()
        {
            Services.Register(this);
        }

        private void Update()
        {
            if (_currentTeachStep != null && !_currentTeachStep.IsCompleted())
            {
                _currentTeachStep.Execute();
            }
            else if (_currentTeachStep != null && _currentTeachStep.IsCompleted())
            {
                NextStep();
            }
        }
        //退出教学关
        public void Exit()
        {
            Services.Get<SceneController>().Switchto(new RewardScene());
            
            Services.Get<RuntimeData>().level = 1;
            Services.Get<LevelManager>().UpateLevelUI();
            
            //退出当前步骤
            if (_currentTeachStep != null)
            {
                _currentTeachStep.Exit();
                _currentTeachStep = null;
                Debug.Log("退出教学关");
            }
        }
        public void switchto(int step)
        {
            for (int i = 0; i < messagePanel.Count; i++)
            {
                messagePanel[i].SetActive(step == i);
            }
        }
        public void Init()
        {
            Services.Get<RuntimeData>().currentStore = 300;
            currentStep = 0;
            leftMushroomCardUI.SetActive(false);
            var tw = Services.Get<TilemapWorld>();
            Services.Get<SceneController>().open("teach");
            tw.LoadMapConfig(mapConfig);
            
            // 初始化状态机
            steps.Clear();
            steps.Add(1, new TeachStep1(this));
            steps.Add(2, new TeachStep2(this));
            steps.Add(3, new TeachStep3(this));
            steps.Add(4, new TeachStep3_5(this));
            steps.Add(5, new TeachStep4(this));
            steps.Add(6, new TeachStep5(this));
            steps.Add(7, new TeachStep6(this));

            NextStep();
        }
        
        public void NextStep()
        {
            if (_currentTeachStep != null)
            {
                _currentTeachStep.Exit();
            }

            currentStep++;
            if (steps.TryGetValue(currentStep, out var nextStep))
            {
                _currentTeachStep = nextStep;
                _currentTeachStep.Enter();
            }
            else
            {
                EnterTeachLevel();
            }
        }

        //进入教学关
        public void EnterTeachLevel()
        {
            var levelConfig = Services.Get<LevelManager>().TestlevelConfig;
            Services.Get<SceneController>().Switchto(new fightScene(levelConfig),true);
        }
    }

    // Step1 初始化5*5地图，生成一个母菇等
    public class TeachStep1 : ITeachStep
    {
        private TeachManager _manager;
        private bool _isCompleted = false;
        public TeachStep1(TeachManager manager) { _manager = manager; }

        public void Enter()
        {
            //Debug.Log("“生物质是所有蘑菇赖以生存的物质” “地块时刻产生着生物质...”");
            //切换UI
            
            // TODO: 生成5*5地图，生成母菇
           
            Services.Get<UnitService>().CreateUnit("M009",new GridVector(0,0));
            _manager.switchto(0);
            Services.Get<EventBus>().OnTileShow+=check;
        }

        public void Execute()
        {
            // TODO: 检测玩家是否勾选显示所有地块产出并且鼠标悬停查看过
            // 如果满足条件： _isCompleted = true;
        }

        private void check()
        {
            _isCompleted = true;
        }

        public void Exit()
        {
            Services.Get<EventBus>().OnTileShow-=check;
        }
        public bool IsCompleted() => _isCompleted;
    }

    // Step2 种下一棵结晶菌体来收集地块产出的生物质
    public class TeachStep2 : ITeachStep
    {
        private TeachManager _manager;
        private bool _isCompleted = false;
        public TeachStep2(TeachManager manager) { _manager = manager; }

        public void Enter()
        {
           _manager.biomassCrystalUI.SetActive(true);     // 生物质结晶UI
        _manager.leftMushroomCardUI.SetActive(true);   // 左侧蘑菇卡片UI
            //Debug.Log("“强大的母菇已经用菌丝改造了附近的地块 现在种下一棵结晶菌体来收集地块产出的生物质”");
            _manager.switchto(1);

            Services.Get<EventBus>().OnPlant += check;
        }
        private void check(UnitController unit)
        {
            if (unit.data.id=="M014")
            {
                 _isCompleted = true;
            }
           
        }

        public void Execute()
        {
            // TODO: 检测是否点击选中结晶菌体并点击具有产出的地块种植
            // 如果满足条件： _isCompleted = true;
        }

        public void Exit()
        {
            Services.Get<EventBus>().OnPlant -= check;
        }
        public bool IsCompleted() => _isCompleted;
    }

    // Step3 鼠标悬停在蘑菇上以查看它的状态和能力
    public class TeachStep3 : ITeachStep
    {
        private TeachManager _manager;
        private bool _isCompleted = false;
        private bool _isChecking = false;
        private float _timer = 0f;

        public TeachStep3(TeachManager manager) { _manager = manager; }

        public void Enter()
        {
            Debug.Log("“结晶菌体具有将生物质转化为生物结晶的能力” “只有消耗生物结晶才能种下更多蘑菇”");
            _manager.switchto(2);
            Services.Get<EventBus>().OnUnitShow += check;
        }


        private void check()
        {
            //触发悬停后开始计时
            _isChecking = true;
        }

        public void Execute()
        {
            if (_isChecking && !_isCompleted)
            {
                _timer += UnityEngine.Time.deltaTime;
                if (_timer >= 2f)
                {
                    _isCompleted = true;
                }
            }
        }

        public void Exit() 
        { 
            Services.Get<EventBus>().OnUnitShow -= check;
        }
        public bool IsCompleted() => _isCompleted;
    }

    public class TeachStep3_5 : ITeachStep
    {
        private TeachManager _manager;
        private bool _isCompleted = false;
        private int count = 0;
        public TeachStep3_5(TeachManager manager)
        {
            _manager = manager;
        }

        public void Enter()
        {
           // Debug.Log("“放在错误位置的蘑菇可能会阻碍我们的发展\n左上角的铲子可以帮助我们\n\n使用铲子清理三个蘑菇");
            _manager.switchto(3);
                _manager.shovelContainer.SetActive(true);
                //在随机位置放置3个蘑菇
                Services.Get<UnitService>().ForceCreateUnit("M014",new GridVector(3,2));
                Services.Get<UnitService>().ForceCreateUnit("M014",new GridVector(4,1));
                Services.Get<UnitService>().ForceCreateUnit("M014",new GridVector(1,2));
            Services.Get<EventBus>().OnDelete += check;
        }
        private void check(UnitController unit)
        {
            count++;
            if (count>=3)
            {
                _isCompleted = true;
            }
        }
        public void Execute()
        {
            
        }

        public void Exit()
        {
            Services.Get<EventBus>().OnDelete -= check;
        }
        public bool IsCompleted() => _isCompleted;
        
    }

    // Step4 种下一颗供能菌体来提高附近的地块产出 (产出>=20)
    public class TeachStep4 : ITeachStep
    {
        private TeachManager _manager;
        private bool _isCompleted = false;
        public TeachStep4(TeachManager manager) { _manager = manager; }

        public void Enter()
        {
            Debug.Log("“母菇的能力终究有限，我们需要改造更多地块来开拓疆域” 现在种下一颗供能菌体来提高附近的地块产出");
            _manager.switchto(4);
            Services.Get<EventBus>().OnPlant+=check;
        }

        private void check(UnitController unit)
        {
            if (unit.data.id == "M003")
            {
                _isCompleted = true;
            }
        }

        public void Execute()
        {
            // TODO: 检测是否将供能菌体种在一个产出大于等于20的地块
            // 如果满足条件： _isCompleted = true;
        }

        public void Exit()
        {
            Services.Get<EventBus>().OnPlant -= check;
        }
        public bool IsCompleted() => _isCompleted;
    }

    // Step5 种下至少三棵供能菌体
    public class TeachStep5 : ITeachStep
    {
        private TeachManager _manager;
        private bool _isCompleted = false;
        public TeachStep5(TeachManager manager) { _manager = manager; }

        public void Enter()
        {
            //Debug.Log("“供能菌体像��菇一样，能提高附近的地块产出 这是一种持续生效的光环型能力，地块产出高于技能消耗时才能激活！”");
            _manager.switchto(5);
        }

        public void Execute()
        {
            //获取所有实体
            var tw = Services.Get<TilemapWorld>();
            var count = 0;
            foreach (var e in tw.Entities)
            {
                if (e is UnitController unit && unit.data.id == "M003")
                {
                    count++;
                }
            }

            if (count>=3)
            {
                _isCompleted = true;
            }
        }

        public void Exit() { }
        public bool IsCompleted() => _isCompleted;
    }

    // Step6 杀死所有敌人
    public class TeachStep6 : ITeachStep
    {
        private TeachManager _manager;
        private bool _isCompleted = false;
        public TeachStep6(TeachManager manager) { _manager = manager; }

        public void Enter()
        {
            Debug.Log("“出现了一些邪恶的蘑菇！它们会不断攻击你的蘑菇。 种下进攻型菌簇来杀死它们！ 别忘了它也需要生物质才能工作”");
            _manager.switchto(6);
            Services.Get<UnitService>().ForceCreateUnit("E004",new GridVector(4,3));
            Services.Get<UnitService>().ForceCreateUnit("E004",new GridVector(4,2));
            Services.Get<UnitService>().ForceCreateUnit("E004",new GridVector(3,2));
           Services.Get<EventBus>().OnUnitDied+=check;
        }

        public void check( UnitStats unitStats )
        {
            var tw = Services.Get<TilemapWorld>();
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
            }
            //如果敌人全灭，进入胜利界面
            if (!hasenemy)
            {
                _manager.switchto(7);
            }

            if (!hasplayer)
            {
                
            }
        }
        public void Execute()
        {
           
        }

        public void Exit()
        {
            Services.Get<SceneController>().Switchto("LevelPanel");
            Services.Get<RuntimeData>().level = 1;
        }
        public bool IsCompleted() => _isCompleted;
    }
    
    
    
}

