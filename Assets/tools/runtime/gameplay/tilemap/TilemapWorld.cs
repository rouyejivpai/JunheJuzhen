using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Tools.Core;
using Tools.Runtime.Gameplay.Manager;
using Unity.VisualScripting;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    [Serializable]
    public enum MapType
    {
        Orthogonal,
        Isometric,
        Hexagonal
    }
    [Serializable]
    public struct MapConfig
    {
        public int width;
        public int height;
        public Vector2 tileSize;
        public bool center;
        public MapType maptype;

    }
    /// <summary>
    /// TilemapWorld：场景入口组件。
    /// 
    /// 目标：
    /// - 场景里放一个根物体即可。
    /// - 维护两层：Tiles（Tilemap）+ Entities（Transform）。
    /// - 提供通用 API：Spawn / Move / Despawn。
    /// - 阻挡判定与格子占用由该类统一维护。
    /// - 移动动画使用 DOTween。
    /// 
    /// 典型层级（推荐）：
    /// TilemapWorld
    ///   - Tiles (包含 Grid + Tilemaps)
    ///   - Entities (所有 GridEntity 都放这里)
    /// </summary>
    public sealed class TilemapWorld : MonoBehaviour
    {
        [Header("根节点引用")]
        public GameObject gridRoot;
        public GameObject entityRoot;
        [Header("Tiles")]

        [Header("预制体")]
        public GameObject girdPrefab;
        [SerializeField] public MapConfig mapconfig;

        [Header("单元格与实体")]
        //坐标到单元格对象的映射
        [SerializeField] public Dictionary<GridVector,Grid> Gridmaps = new Dictionary<GridVector, Grid>();
        //实体集合
        [SerializeField] public List<GridEntity> Entities = new List<GridEntity>();


        [Header("动画设置")]
        [Min(0.001f)]
        [SerializeField] private float secondsPerCell = 0.12f;
        [SerializeField] private Ease moveEase = Ease.OutQuad;
        [Tooltip("移动时将实体对齐到 cell 的中心（默认为 cell 中心）。")]
        [SerializeField] private Vector3 cellCenterOffset = new Vector3(0.5f, 0.5f, 0f);

        // cell -> entity
        private readonly Dictionary<GridVector, GridEntity> _occupancy = new Dictionary<GridVector, GridEntity>();

        private void Awake()
        {
            Services.Register(this);
            Init();
            
        }
        /// <summary>
        /// 初始化两层根节点
        /// </summary>
        public void Init()
        {
            if (gridRoot == null)
            {
                gridRoot = new GameObject();
                gridRoot.name = "gridRoot";
                gridRoot.transform.parent = transform;
            }

            if (entityRoot == null)
            {
                entityRoot = new GameObject();
                entityRoot.name = "entityRoot";
                entityRoot.transform.parent = transform;
                
            }
        }

        /// <summary>
        /// 根据单元格位置计算Z轴深度
        /// </summary>
        private float CalculateZDepth(int x, int y)
        {
            return (x + y) * 0.1f; // 0.1f 是深度间隔，避免Z-fighting
        }

        /// <summary>
        /// 初始化地图
        /// </summary>
        public void LoadMapConfig(MapConfig config)
        {
            mapconfig = config;
            //单元格大小预处理
            SpriteRenderer sr = girdPrefab.GetComponent<SpriteRenderer>();
            if (sr == null) return;
            Sprite sprite = sr.sprite;
            Vector2 pixelSize = sprite.rect.size; 
            float ppu = sprite.pixelsPerUnit; 
            Vector2 worldSize = pixelSize / ppu;
            Vector2 targetSize= config.tileSize;
            Vector3 scale = new Vector3( targetSize.x / worldSize.x, targetSize.y / worldSize.y, 1f );
            girdPrefab.transform.localScale = scale;

            //生成地图网格
            for (int i = 0; i < config.width; i++)
            {
                for (int j = 0; j < config.height; j++)
                {
                    GameObject grid = Instantiate(girdPrefab, gridRoot.transform);
                    grid.name = $"Grid_{i}_{j}";
                    Vector3 worldPos = Vector3.zero;
                    if (config.maptype == MapType.Orthogonal)
                    {
                        worldPos = new Vector3(i * config.tileSize.x, j * config.tileSize.y, CalculateZDepth(i, j));
                        //整体居中处理
                        if (config.center)
                        {
                            worldPos.x -= (config.width * config.tileSize.x) / 2 - config.tileSize.x / 2;
                            worldPos.y -= (config.height * config.tileSize.y) / 2 - config.tileSize.y / 2;
                        }
                    }
                    else if (config.maptype == MapType.Isometric)
                    {
                        worldPos = new Vector3(
                            (i - j) * (config.tileSize.x / 2),
                            (i + j) * (config.tileSize.y / 4),
                            CalculateZDepth(i, j)
                        );
                        //整体居中处理
                        if (config.center)
                        {
                            worldPos.y -= (config.height * config.tileSize.y) / 4 - config.tileSize.y / 4;
                        }
                    }

                    
                    grid.transform.localPosition = worldPos;

                    // 进入单元格字典映射
                    Gridmaps[new GridVector(i, j)] = grid.GetComponent<Grid>();
                    grid.GetComponent<Grid>().Pos = new GridVector(i, j);
                }
            }
            //初始化每个单元格的邻居关系
            InitializeNeighbors();
        }
        
        
        
        /// <summary>
        /// 初始化每个单元格的邻居关系
        /// </summary>
        private void InitializeNeighbors()
        {
            foreach (var grid in Gridmaps.Values)
            {
                foreach (Dir direction in Enum.GetValues(typeof(Dir)))
                {
                    GridVector neighborPos = direction switch
                    {
                        Dir.up => new GridVector(grid.Pos.X, grid.Pos.Y + 1),
                        Dir.right => new GridVector(grid.Pos.X + 1, grid.Pos.Y),
                        Dir.down => new GridVector(grid.Pos.X, grid.Pos.Y - 1),
                        Dir.left => new GridVector(grid.Pos.X - 1, grid.Pos.Y),
                        _ => grid.Pos
                    };

                    if (Gridmaps.TryGetValue(neighborPos, out var neighborGrid))
                    {
                        grid.neighbors[direction] = neighborGrid;
                    }
                }
            }
        }
        
        /// <summary>
        /// 生成实体
        /// </summary>
        public GridEntity Spawn(GameObject pre, GridVector cellPos)
        {
            //检查是否包含GridEntity组件
           if(!pre.TryGetComponent<GridEntity>(out var ge))
           {
               ge = pre.AddComponent<GridEntity>();
           }
           //获取单元格
           Grid grid = Gridmaps[cellPos];
           if (grid == null) {
               Debug.LogError($"不存在此单元格{cellPos}");
               return null;
           }

           //单位大小预处理
           SpriteRenderer sr = pre.GetComponent<SpriteRenderer>();
           
           Sprite sprite = sr.sprite;
           Vector2 pixelSize = sprite.rect.size; 
           float ppu = sprite.pixelsPerUnit; 
           Vector2 worldSize = pixelSize / ppu;
           Vector2 targetSize= mapconfig.tileSize;
           Vector3 scale = new Vector3( targetSize.x / worldSize.x, targetSize.y / worldSize.y, 1f );
           girdPrefab.transform.localScale = scale;
           
           
           //生成物体
           GameObject entityGo = Instantiate(pre, entityRoot.transform);
           entityGo.transform.SetParent(entityRoot.transform);
           entityGo.transform.position= grid.transform.position;

           //执行逻辑初始化
           GridEntity entity= entityGo.GetComponent<GridEntity>();
           Entities.Add(entity);//加入集合
            //与单元格互相获取引用
           entity.CurrentGrid = grid;
           grid.into(entity);
           return entityGo.GetComponent<GridEntity>();
        }

        /// <summary>
        /// 移动实体
        /// </summary>
        public void MoveEntity(GridEntity entity, GridVector targetPos, Action onComplete = null)
        {
            //逻辑更新
            Grid oldgrid = entity.CurrentGrid;
            Grid targrid = Gridmaps[targetPos];
            
            oldgrid.outto(entity);
            entity.Moveto(targrid);
            targrid.into(entity);
            //实体动画
            GameObject go = entity.gameObject; // 获取物体
            go.transform.DOMove(targrid.transform.position, secondsPerCell).SetEase(moveEase);
            
        }

        ///<summary>
        /// 移除实体
        ///</summary>
        public void Despawn(GridEntity entity)
        {           
            
            //逻辑更新
            Grid grid = entity.CurrentGrid;
            grid.outto(entity);
            Entities.Remove(entity);
            //销毁物体
           // Destroy(entity.gameObject);
        }   
        
        /// <summary>
        /// 获取范围单元格表（宽度搜索）
        /// </summary>
        public List<Grid> GetGridsInRange(Grid center, int range = 1,int leastRange = 0,Boolean outAir = true)
        {
            var result = new List<Grid>();
            if (center == null) return result;

            var queue = new Queue<Grid>();
            var visited = new HashSet<Grid>();

            queue.Enqueue(center);
            visited.Add(center);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (current == null) continue;

                result.Add(current);

                // 防御：neighbors 可能尚未初始化或被意外置空
                var neighbors = current.Neighbors;
                if (neighbors == null) continue;

                foreach (var neighbor in neighbors)
                {
                    if (neighbor == null) continue;
                    if (visited.Contains(neighbor)) continue;
                    if (GetDistance(center, neighbor) > range||GetDistance(center, neighbor)<leastRange) continue;

                    queue.Enqueue(neighbor);
                    visited.Add(neighbor);
                }
            }

            return result.Where(gird=> !outAir || !gird.isAir).ToList();
        }

        //获取范围单位表
        public List<GridEntity> GetEntitiesInRange(Grid center, int range = 1,int leastRange = 0)
        {
            var girdList = GetGridsInRange(center, range, leastRange);
            var result = new List<GridEntity>();
            foreach (var grid in girdList)
            {
                if (grid.Entities == null) continue;
                foreach (var entity in grid.Entities)
                {
                    if (entity == null) continue;
                    result.Add(entity);
                }
            }
            return result;
        }
        
        //根据自定义规则获取单元格表
        //参数是一个函数，输入一个单元格，输出一个bool，表示是否满足条件
        public List<Grid> GetGridBy(Func<Grid, bool> predicate, int maxCount = int.MaxValue)
        {
            var result = new List<Grid>();
            if (predicate == null) return result;
            if (Gridmaps == null) return result;

            if (maxCount <= 0) return result;

            foreach (var grid in Gridmaps.Values)
            {
                if (grid == null) continue;

                if (!predicate(grid))
                    continue;

                result.Add(grid);
                if (result.Count >= maxCount)
                    break;
            }

            return result;
        }

        //根据自定义规则排序单元格表
        // 默认按坐标（y 再 x）排序；也可传入自定义比较器。
        public List<Grid> SortBy(List<Grid> grids = null, Comparison<Grid> comparison = null)
        {
            // 如果未传入 grids，则默认对当前世界的所有格子排序
            List<Grid> list;
            if (grids != null) return null;
            if (Gridmaps != null) return null;
            
            list = new List<Grid>();
            

            // 移除空引用，避免排序时 NRE
            list.RemoveAll(g => g == null);

            

            list.Sort(comparison);
            return list;
        }
        /// <summary>
        /// 获取两点距离（曼哈顿距离）
        /// </summary> <param name="a"></param>
        /// <param name="b"></param>
        public int GetDistance(Grid a, Grid b)
        {
            return Mathf.Abs(a.Pos.X - b.Pos.X) + Mathf.Abs(a.Pos.Y - b.Pos.Y);
        }
        
        
        
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="center"></param>
        /// <param name="map"></param>
        /// <param name="outAir"></param>
        /// <returns></returns>
        //获取根据映射表获取单元格列表
        public List<Grid> GetGridsInMap(Grid center, SparseGridIntMapRef map,Boolean outAir = true)
        {
           var pos = center.Pos;
           var result = new List<Grid>();
           foreach (var entry in map.inline.Entries)
           {
               var grid = GetGridAt(pos+new GridVector(entry.pos));
               if (grid != null)
               {
                     result.Add(grid);
               }
           }
           
           return result.Where(gird=> !outAir || !gird.isAir).ToList();
        }
        
        //安全的获取目标单元格
        public Grid GetGridAt(GridVector pos)
        {
            if (Gridmaps == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning("TilemapWorld.GetGridAt: Gridmaps 未初始化");
#endif
                return null;
            }

            if (Gridmaps.TryGetValue(pos, out var grid))
                return grid;

            return null;
        }
        
        /// <summary>
        /// 将格子坐标映射到世界坐标（使用 Gridmaps 中对应 Grid 的 transform.position）。
        /// 取不到时返回 false。
        /// </summary>
        public bool TryGetWorldPosition(GridVector pos, out Vector3 worldPos)
        {
            worldPos = default;
            var g = GetGridAt(pos);
            if (g == null) return false;
            worldPos = g.transform.position;
            return true;
        }

        public void Clear()
        {
            //清除所有东西
                foreach (var entity in Entities)
                {
                    if (entity != null)
                        Destroy(entity.gameObject);
                }
                Entities.Clear();
                
                foreach (var grid in Gridmaps.Values)
                {
                    if (grid != null)
                        Destroy(grid.gameObject);
                }
                Gridmaps.Clear();
        }
    }
}
