# Pushbox (Sokoban) 极简 Demo

目标：为 GameJam 准备一份“开箱即用”的推箱子玩法最小闭环，并作为后续通用工具包的验证场。

> 当前实现是 **Sprite Prefab 堆格子版**（最快跑通闭环）。
> 如果你想要“更专业/更优雅”的 Unity 写法（Tilemap / 分层 / 局部刷新），下面也给了升级路线。

## 目录
- `Domain/`：规则与状态（目前是纯 C#；你也可以选择把状态与 Unity Tilemap 更紧密耦合）
- `Data/`：关卡数据与解析（ASCII）
- `Presentation/`：Unity 侧控制器与渲染

## ASCII 关卡字符集
- `#` Wall
- ` ` Floor
- `.` Goal
- `@` Player
- `+` Player on Goal
- `$` Box
- `*` Box on Goal

## 最小上手（当前 Sprite 版）
1. 场景里放一个 `ToolsRoot`（Tools/Core/ToolsRoot.cs）保证 Services 初始化。
2. 创建一个 `PushboxLevelAsset`，把 ASCII 关卡粘进去。
3. 场景里放一个空物体挂 `PushboxGameController`，并引用：
   - `level`：上一步创建的关卡 Asset
   - `view`：场景里的 `PushboxGridView`
4. `PushboxGridView` 绑定几个简单的 SpriteRenderer 预制体（floor/wall/goal/player/box）。
5. Play，用方向键或 WASD 单步移动。

---

## 升级路线：Tilemap（更专业/更优雅的做法）
如果你准备在 GameJam 里长期复用推箱子框架，推荐升级成 Tilemap 渲染，优点是：
- 地形/目标点的编辑体验更好（可视化绘制）
- 性能更好（Tilemap 批处理；不必每步 Instantiate/Destroy）
- 渲染结构更清晰（底层 Tilemap + 动态物体 Tilemap/Prefab）

### 推荐的“专业结构”（经典分层）
- `Tilemap (Ground)`：地板（可选，只是美术）
- `Tilemap (Walls)`：墙
- `Tilemap (Goals)`：目标点（或和 Ground 合并）
- `Tilemap (Actors)`：动态层（玩家/箱子）

### 关键实现要点（编码风格）
- 关卡数据仍然可以用 ASCII 或 ScriptableObject，加载后写入 Tilemap。
- 逻辑层仍用格子坐标（`GridPos` / `Vector3Int`）驱动。
- **每一步只更新变化格**（玩家旧位置、玩家新位置、箱子旧位置、箱子新位置），不要整盘重绘。
- 用 `GridLayout.CellToWorld / WorldToCell` 统一坐标换算。
- 动态层建议用 `Tilemap.SetTile(Vector3Int, TileBase)` 实现玩家/箱子，或只让箱子用 Tilemap，玩家用一个 Sprite 走格动画。

> 如果你希望我下一步直接把当前 demo 升级为 Tilemap 版本：
> 我可以在 `pushbox/Presentation` 下新增 `PushboxTilemapView`（不破坏现有 Sprite 版），并把 Controller 改为可切换 View。

---

## 开源项目参考（如何找到“值得学”的 Unity 推箱子实现）
我在当前环境无法联网检索并确认 URL（因此不直接贴可能失效/不准确的链接），但你可以按下面关键词在 GitHub 搜索，命中率很高：
- `unity sokoban tilemap`
- `unity sokoban level parser`
- `unity sokoban undo`
- `sokoban ascii levels`

### 筛选标准（推荐你重点看这些特征）
- 使用 Tilemap 分层（Wall/Goal/Actor 分离）
- 有 Undo（一步撤销）
- 关卡数据采用标准 Sokoban 字符集（# . @ $ + *）
- 逻辑与渲染解耦：规则不直接依赖 Tilemap（或依赖很薄的一层 Adapter）

如果你把你搜到的 2~5 个仓库链接发我，我可以帮你：
- 快速读结构，指出哪些文件最值得学
- 总结它的架构优缺点
- 给出如何迁移到你当前 tools 工具包里的建议

## 下一步（可扩展但建议后做）
- Undo/Restart
- UI（步数、胜利）接入 `IWindowService`
- Tilemap 渲染与关卡编辑器
