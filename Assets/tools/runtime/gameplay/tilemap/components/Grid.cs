using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    public class Grid:MonoBehaviour
    {
        //坐标
        public GridVector Pos;
        //所承载的实体
        public List<GridEntity> Entities = new List<GridEntity>();
        //格子是否阻碍（对Entities中的每个GridEntity.isfull析取）
        public bool isfull => Entities.Any(entity => entity.isfull);
        //缓存相邻格(字典
        public readonly Dictionary<Dir, Grid> neighbors = new Dictionary<Dir, Grid>();
        public IEnumerable<Grid> Neighbors => neighbors.Values;
        /// <summary>
        /// 某实体走进此格的逻辑引用更新
        /// </summary>
        public void into(GridEntity gridEntity)
        {
            Entities.Add(gridEntity);
        }
        
        /// <summary>
        /// 某实体离开此格的逻辑引用更新
        /// </summary>
        public void outto(GridEntity gridEntity)
        {
            Entities.Remove(gridEntity);
        }
    }
    
}