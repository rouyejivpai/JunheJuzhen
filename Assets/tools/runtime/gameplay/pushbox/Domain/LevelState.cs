using System;
using System.Collections.Generic;

namespace Tools.Runtime.Gameplay.Pushbox.Domain
{
    /// <summary>
    /// 推箱子关卡运行时状态（纯数据）：
    /// - 地形：Cell[,]（墙/地/目标）
    /// - 动态：玩家位置、箱子位置集合
    /// </summary>
    [Serializable]
    public sealed class LevelState
    {
        public int width { get; }
        public int height { get; }

        public Cell[,] cells { get; }
        public GridPos player { get; set; }
        public HashSet<GridPos> boxes { get; }

        public int steps { get; set; }

        public LevelState(int width, int height)
        {
            this.width = width;
            this.height = height;
            cells = new Cell[width, height];
            boxes = new HashSet<GridPos>();
        }

        public bool InBounds(GridPos p) => p.x >= 0 && p.y >= 0 && p.x < width && p.y < height;

        public Cell GetCell(GridPos p) => cells[p.x, p.y];
        public void SetCell(GridPos p, Cell c) => cells[p.x, p.y] = c;

        public bool IsWall(GridPos p) => !InBounds(p) || GetCell(p) == Cell.Wall;
        public bool HasBox(GridPos p) => boxes.Contains(p);

        public bool IsFreeFloor(GridPos p)
        {
            if (!InBounds(p)) return false;
            if (GetCell(p) == Cell.Wall) return false;
            if (HasBox(p)) return false;
            return true;
        }

        public bool IsCompleted()
        {
            foreach (var b in boxes)
            {
                if (GetCell(b) != Cell.Goal) return false;
            }
            return true;
        }

        public LevelState Clone()
        {
            var copy = new LevelState(width, height)
            {
                player = player,
                steps = steps,
            };

            // 复制地形
            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                copy.cells[x, y] = cells[x, y];

            // 复制箱子
            foreach (var b in boxes) copy.boxes.Add(b);

            return copy;
        }
    }
}

