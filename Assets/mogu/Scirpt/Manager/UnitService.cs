using System;
using System.Collections.Generic;
using System.Linq;
using Tools.Core;
using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Manager
{
    //
    [Serializable]
    public class UnitData
    {
        public string Id;//单位的ID
        public MushroomSO so;//单位的SO数据
    }
    //用于管理单位数据，，提供生成运行时单位（背包/实战）
    public class UnitService : MonoBehaviour
    {
        public List<UnitData> units = new List<UnitData>();
        public GameObject unitPrefab;

        private TilemapWorld tw;
        private EventBus eventBus;
        //建立以ID为索引的字典，方便查询
        private Dictionary<string, MushroomSO> unitDict = new Dictionary<string, MushroomSO>();
        //友方单位集合
        private List<string> PlayerMushrooms = new List<string>();
        private List<string> EnemyMushrooms = new List<string>();
        public List<string> RemainingMushrooms = new List<string>();
        
        private void Awake()
        {
            //注册自己
            Services.Register(this);
            
            //建立字典
            foreach (var unit in units)
            {
                ///unit.Id = unit.so.id;
                if (!unitDict.ContainsKey(unit.Id))
                {
                    unitDict.Add(unit.Id, unit.so);
                    if (unit.so.camp==camp.player)
                    {
                        PlayerMushrooms.Add(unit.Id);
                        RemainingMushrooms.Add(unit.Id);
                    }
                    else if (unit.so.camp == camp.enemy)
                    {
                        EnemyMushrooms.Add(unit.Id);
                    }
                }
                else
                {
                    Debug.LogWarning($"存在重复的UnitID，请检查Id唯一性.");
                }
            }
        }

        private void Start()
        {
            tw = Services.Get<TilemapWorld>();
            eventBus=Services.Get<EventBus>();
        }

        //根据ID获取对应单位的数据
        public MushroomSO GetMushroom(string id)
        {
            return unitDict[id];
        }

        //强制生成(先检查目标格并清理单位)，生成在指定坐标
        public UnitController ForceCreateUnit(string id, GridVector position)
        {
            //检查目标格是否有单位，如果有则销毁
            var grid = tw.GetGridAt(position);
            if (grid != null && grid.Entities.Count > 0)
            {
                for(int i = grid.Entities.Count - 1; i >= 0; i--)
                {
                    var entity= grid.Entities[i];
                    if (entity is UnitController unit)
                    {
                        unit.stats.Die();
                    }
                }
            }
            
           return CreateUnit(id, position);
        }
        //单位生成方法(基于网格地图底层，生成在指定坐标)
        public UnitController CreateUnit(string id, GridVector position)
        {
            if (!unitDict.ContainsKey(id))
            {
                Debug.LogError($"UnitService: 无法创建单位，未找到ID '{id}' 的数据。");
                return null;
            }

            var so = GetMushroom(id);
            // 生成单位,获取单位控制组件引用
            var entity = tw.Spawn(unitPrefab, position);
            //转化为 UnitController
            var unit = entity as UnitController;
            //执行初始化
            unit.Init(so);

            return unit;
        }
        public UnitController CreateUnit(MushroomSO so, GridVector position ,Dir dir = Dir.right)
        {
            
            // 生成单位,获取单位控制组件引用
            var entity = tw.Spawn(unitPrefab, position);
            //转化为 UnitController
            var unit = entity as UnitController;
            unit.dir = dir;
            //执行初始化
            unit.Init(so);
            //发布事件
            eventBus.OnUnitSpawn?.Invoke(unit);
            return unit;
        }


        //
        public List<string> GetRewards()
        {
            //从剩余蘑菇列表中随机抽取不同的3个（不足则全部抽取）
            var count = Mathf.Min(3, RemainingMushrooms.Count);
            var selected = new List<string>();
            var tempList = new List<string>(RemainingMushrooms);
            for (int i = 0; i < count; i++)
            {
                var index = UnityEngine.Random.Range(0, tempList.Count);
                selected.Add(tempList[index]);
                tempList.RemoveAt(index);
            }
            return selected;
        }

        public void Remove(string id)
        {
            RemainingMushrooms.Remove(id);
        }

        public void LoadRemaining()
        {
            var t = Services.Get<RuntimeData>().team;
            foreach (var s in t)
            {
                Remove(s);
            }
            Remove("M009");
        }
        public void reInit()
        {
            RemainingMushrooms.Clear();
            foreach (var unit in PlayerMushrooms)
            {
                RemainingMushrooms.Add(unit);
            }
        }
    }
}