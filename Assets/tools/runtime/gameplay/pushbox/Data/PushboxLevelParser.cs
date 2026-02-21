using System;
using Tools.Runtime.Gameplay.Pushbox.Domain;

namespace Tools.Runtime.Gameplay.Pushbox.Data
{
    public static class PushboxLevelParser
    {
        /// <summary>
        /// 从 ASCII 解析 LevelState。
        /// 说明：为了极简 demo，这里使用最常见的 Sokoban 字符集。
        /// </summary>
        public static LevelState Parse(string ascii)
        {
            if (string.IsNullOrEmpty(ascii)) throw new ArgumentException("Level ascii is empty");

            var lines = ascii.Replace("\r", "").Split('\n');
            int height = lines.Length;
            int width = 0;
            for (int i = 0; i < lines.Length; i++) width = Math.Max(width, lines[i].Length);

            var state = new LevelState(width, height);

            bool hasPlayer = false;

            // y：让第一行在上方（更符合文本直觉）
            for (int y = 0; y < height; y++)
            {
                string line = lines[y];
                for (int x = 0; x < width; x++)
                {
                    char c = x < line.Length ? line[x] : ' ';
                    var p = new GridPos(x, height - 1 - y);

                    switch (c)
                    {
                        case '#':
                            state.SetCell(p, Cell.Wall);
                            break;
                        case '.':
                            state.SetCell(p, Cell.Goal);
                            break;
                        case '@':
                            state.SetCell(p, Cell.Empty);
                            state.player = p;
                            hasPlayer = true;
                            break;
                        case '+':
                            state.SetCell(p, Cell.Goal);
                            state.player = p;
                            hasPlayer = true;
                            break;
                        case '$':
                            state.SetCell(p, Cell.Empty);
                            state.boxes.Add(p);
                            break;
                        case '*':
                            state.SetCell(p, Cell.Goal);
                            state.boxes.Add(p);
                            break;
                        default:
                            state.SetCell(p, Cell.Empty);
                            break;
                    }
                }
            }

            if (!hasPlayer)
                throw new InvalidOperationException("Level has no player (@ or +)");

            return state;
        }
    }
}

