using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    public enum Dir
    {
        up = 0,
        right = 1,
        down = 2,
        left = 3,
    }

    public static class DirExtensions
    {
        /// <summary>
        /// 将方向枚举转换为对应的单位网格向量
        /// </summary>
        /// <param name="dir">方向枚举</param>
        /// <returns>返回对应方向的网格向量（上下左右对应特定的坐标变化）</returns>
        public static GridVector ToGridVector(this Dir dir)
        {
            switch (dir)
            {
                case Dir.up:
                    return new GridVector(0, 1);
                case Dir.right:
                    return new GridVector(1, 0);
                case Dir.down:
                    return new GridVector(0, -1);
                case Dir.left:
                    return new GridVector(-1, 0);
                default:
                    return new GridVector(0, 0);
            }
        }

        /// <summary>
        /// 将一个 Vector2Int 转换为近似的 Dir 方向。
        /// 主要是通过判断哪一个轴上的分量绝对值更大，来返回主要朝向的方向。
        /// </summary>
        /// <param name="vec">要进行转换的二维整数向量</param>
        /// <returns>返回最接近的方向枚举值</returns>
        public static Dir ToApproximateDir(this Vector2Int vec)
        {
            if (Mathf.Abs(vec.x) > Mathf.Abs(vec.y))
            {
                return vec.x > 0 ? Dir.right : Dir.left;
            }
            else
            {
                // In case of equality or y > x, prefer vertical axis
                return vec.y < 0 ? Dir.down : Dir.up;
            }
        }

        /// <summary>
        /// 根据指定的方向对稀疏矩阵地图数据进行旋转变换。
        /// 以向上（up）的映射为基准，将相应的坐标和对应的宽高尺寸随给定方向进行转换。
        /// </summary>
        /// <param name="dir">要变换的目标方向</param>
        /// <param name="map">需要变换的稀疏映射矩阵</param>
        /// <returns>返回经过旋转处理后生成的一份全新拷贝矩阵，原有矩阵保持不变，如果传入为null，则返回null</returns>
        public static SparseGridIntMapData TransposeMap(this Dir dir, SparseGridIntMapData map)
        {
            if (map == null) return null;

            var newMap = new SparseGridIntMapData
            {
                widthHint = (dir == Dir.up || dir == Dir.down) ? map.widthHint : map.heightHint,
                heightHint = (dir == Dir.up || dir == Dir.down) ? map.heightHint : map.widthHint,
                defaultValue = map.defaultValue
            };

            foreach (var entry in map.Entries)
            {
                int x = entry.pos.x;
                int y = entry.pos.y;
                int newX = x, newY = y;

                switch (dir)
                {
                    case Dir.up:
                        newX = x;
                        newY = y;
                        break;
                    case Dir.right:
                        newX = y;
                        newY = -x;
                        break;
                    case Dir.down:
                        newX = -x;
                        newY = -y;
                        break;
                    case Dir.left:
                        newX = -y;
                        newY = x;
                        break;
                }

                newMap.Set(new GridVector(newX, newY), entry.value);
            }

            return newMap;
        }

    }
}