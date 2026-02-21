namespace Tools.Runtime.Gameplay.Pushbox.Domain
{
    /// <summary>
    /// 推箱子核心规则（纯逻辑，不依赖 Unity）。
    /// </summary>
    public static class PushboxRules
    {
        public static StepResult Step(LevelState s, Dir dir)
        {
            var delta = GridPos.Offset(dir);
            var next = s.player + delta;

            // 墙：不能走
            if (!s.InBounds(next) || s.GetCell(next) == Cell.Wall)
                return new StepResult(false, false, s.IsCompleted());

            // 前方无箱子：直接走
            if (!s.HasBox(next))
            {
                s.player = next;
                s.steps++;
                return new StepResult(true, false, s.IsCompleted());
            }

            // 前方有箱子：尝试推
            var beyond = next + delta;
            if (!s.IsFreeFloor(beyond))
                return new StepResult(false, false, s.IsCompleted());

            // 推动箱子
            s.boxes.Remove(next);
            s.boxes.Add(beyond);

            // 玩家前进
            s.player = next;
            s.steps++;

            return new StepResult(true, true, s.IsCompleted());
        }
    }
}

