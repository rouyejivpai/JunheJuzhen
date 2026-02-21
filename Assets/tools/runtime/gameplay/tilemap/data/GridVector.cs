

using System;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 2D 网格坐标（方格）。
    /// 
    /// 设计目标：
    /// - 纯数据、可当作 Dictionary Key。
    /// - 与 Unity Tilemap 的 Vector3Int(cell) 互转（默认 z=0）。
    /// </summary>
    [Serializable]
    public readonly struct GridVector : IEquatable<GridVector>
    {
        public readonly int X;
        public readonly int Y;

        public GridVector(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Vector3Int ToCell() => new Vector3Int(X, Y, 0);

        public static GridVector FromCell(Vector3Int cell) => new GridVector(cell.x, cell.y);

        public bool Equals(GridVector other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is GridVector other && Equals(other);
        public override int GetHashCode() => (X * 397) ^ Y;

        public static bool operator ==(GridVector left, GridVector right) => left.Equals(right);
        public static bool operator !=(GridVector left, GridVector right) => !left.Equals(right);

        public override string ToString() => $"({X},{Y})";
    }
}
