using System;
using System.Collections.Generic;
using TMPro;
using Tools.Core;
using tools.runtime.gameplay.Buff;
using Tools.Runtime.Gameplay.Manager;
using Tools.Runtime.UI.ReactUI;
using UnityEngine;
namespace Tools.Runtime.Gameplay
{
    public class RuntimeData:MonoBehaviour
    {
        public bool PLAYING=false;//有正在玩的存档
        public bool isteached=false;
        public float currentStore;//当前储存量
        [Header("储存量增加跳字")] public GameObject Jumpprefab;
        public Buffable<float>  MaxStore= new Buffable<float>(0);//最大储存量
        public int level;
        //配队列表
        public List<string> team = new List<string>();
        //初始队伍
        public List<string> initteam = new List<string>();
       public List<MushroomSO> mushrooms = new List<MushroomSO>();
       [UIBind("Store")]
       public TextMeshProUGUI StoreUI;
        [BindUI("Store")]
        public string storeui
        {
            get
            {
                
                return $"{currentStore}";
            }
        }
        private void Awake()
        {
            Services.Register(this);
            PropertyBinder.Bind(this);

            MaxStore.SetBaseValue(currentStore);
        }

        public void Init()
        {
            currentStore = 200;
            if (isteached)
            {
                level = 1;
            }
            else
            {
                level = 0;
                isteached = true;
            }
             //初始配队
             team.Clear();
            Services.Get<UnitService>().reInit();
            Services.Get<UnitService>().Remove("M009");
            foreach (var id in initteam)
            {
                AddMushroom(id);
            }
       
        }

        public void load()
        {
            
            Services.Get<UnitService>().LoadRemaining();
        }
        //库存增长
        public void AddStore(float amount,Transform source=null)
        {
            currentStore += amount;
            var pos =source.position;

            if (source!=null)
            {
                //播放动画
                var jump= Instantiate(Jumpprefab, pos, Quaternion.identity);
                jump.GetComponentInChildren<TextMeshProUGUI>().text = $"+{amount}";
                //一秒后销毁jump
                Destroy(jump, 1f);
            }
        }

        public void AddMushroom(string id)
        {
            team.Add(id);
            Services.Get<UnitService>().Remove(id);
            Services.Get<SpawnbuttunPanel>().GenerateSpawnButton();
        }
    }
}