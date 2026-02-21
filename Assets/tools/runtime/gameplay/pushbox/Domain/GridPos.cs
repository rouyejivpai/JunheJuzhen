using System;

namespace Tools.Runtime.Gameplay.Pushbox.Domain
{
    /// <summary>
    /// 2D 整格坐标（推箱子只在格子上移动）。
    /// </summary>
    [Serializable]
    public readonly struct GridPos : IEquatable<GridPos>
    {
        public int x { get; }
        public int y { get; }

        public GridPos(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public bool Equals(GridPos other) => x == other.x && y == other.y;
        public override bool Equals(object obj) => obj is GridPos other && Equals(other);
        public override int GetHashCode() => (x * 397) ^ y;
        public override string ToString() => $"({x},{y})";

        public static GridPos operator +(GridPos a, GridPos b) => new GridPos(a.x + b.x, a.y + b.y);

        public static GridPos Offset(Dir dir)
        {
            return dir switch
            {
                Dir.Up => new GridPos(0, 1),
                Dir.Down => new GridPos(0, -1),
                Dir.Left => new GridPos(-1, 0),
                Dir.Right => new GridPos(1, 0),
                _ => default,
            };
        }
    }
}

