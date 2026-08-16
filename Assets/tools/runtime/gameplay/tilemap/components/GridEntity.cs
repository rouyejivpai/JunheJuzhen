
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 网格实体：表示一个占据格子的可移动物体（棋子/玩家/箱子/墙体也可以是实体）。
    /// 
    /// 约定：
    /// - 该组件只记录“我在哪个格子”，不包含任何玩法规则。
    /// - 运动/占用的修改统一由 <see cref="Tools.Runtime.Gameplay.Tilemap.TilemapWorld"/> 管理。
    /// </summary>
    public class GridEntity : MonoBehaviour
    {
        //坐标
        [SerializeField] public GridVector Pos=>  CurrentGrid.Pos;
        //当前所在格子引用
        public Grid CurrentGrid;
        public GridCell CurrentGridCell=>(GridCell)CurrentGrid;
        //是否挤占整个格子 阻挡
        [SerializeField] public bool isfull = true;
        //方向
        [SerializeField] public Dir dir;
        /// <summary>
        /// 实体移动的逻辑更新
        /// </summary>
        /// <param name="tar"></param>
        public void Moveto(Grid tar)
        {
            CurrentGrid = tar;
        }
    }
}
