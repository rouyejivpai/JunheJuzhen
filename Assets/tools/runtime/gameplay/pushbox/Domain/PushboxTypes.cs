namespace Tools.Runtime.Gameplay.Pushbox.Domain
{
    /// <summary>
    /// 四方向移动。
    /// </summary>
    public enum Dir
    {
        Up,
        Down,
        Left,
        Right,
    }

    /// <summary>
    /// 地形层。
    /// </summary>
    public enum Cell
    {
        Empty, // 可走
        Wall,  // 不可走
        Goal,  // 目标点（可走）
    }

    /// <summary>
    /// 规则层：推箱子一格移动的结果。
    /// </summary>
    public readonly struct StepResult
    {
        public bool moved { get; }
        public bool pushed { get; }
        public bool completed { get; }

        public StepResult(bool moved, bool pushed, bool completed)
        {
            this.moved = moved;
            this.pushed = pushed;
            this.completed = completed;
        }
    }
}

