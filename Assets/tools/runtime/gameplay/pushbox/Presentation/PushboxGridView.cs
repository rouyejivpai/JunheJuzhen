using System;
using System.Collections.Generic;
using Tools.Runtime.Gameplay.Pushbox.Domain;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Pushbox.Presentation
{
    /// <summary>
    /// 极简“用预制体堆格子”的 View。
    /// 
    /// 约定：
    /// - 使用 world grid：每格 1 个单位
    /// - (0,0) 在左下角
    /// - 只用 SpriteRenderer 画面（不依赖 Tilemap）
    /// </summary>
    public sealed class PushboxGridView : MonoBehaviour
    {
        [Header("Prefabs (SpriteRenderer)")]
        public GameObject floorPrefab;
        public GameObject wallPrefab;
        public GameObject goalPrefab;
        public GameObject playerPrefab;
        public GameObject boxPrefab;

        [Header("Layout")]
        public float cellSize = 1f;

        private readonly List<GameObject> spawned = new List<GameObject>();

        public void Render(LevelState state)
        {
            if (state == null) return;

            Clear();

            // 1) 地形层
            for (int x = 0; x < state.width; x++)
            for (int y = 0; y < state.height; y++)
            {
                var p = new GridPos(x, y);
                var cell = state.cells[x, y];

                // floor
                Spawn(floorPrefab, p);

                if (cell == Cell.Wall) Spawn(wallPrefab, p);
                else if (cell == Cell.Goal) Spawn(goalPrefab, p);
            }

            // 2) 箱子
            foreach (var b in state.boxes)
                Spawn(boxPrefab, b);

            // 3) 玩家
            Spawn(playerPrefab, state.player);
        }

        private void Spawn(GameObject prefab, GridPos p)
        {
            if (prefab == null) return;
            var go = Instantiate(prefab, ToWorld(p), Quaternion.identity, transform);
            spawned.Add(go);
        }

        private Vector3 ToWorld(GridPos p) => new Vector3(p.x * cellSize, p.y * cellSize, 0f);

        private void Clear()
        {
            for (int i = 0; i < spawned.Count; i++)
            {
                if (spawned[i] != null) Destroy(spawned[i]);
            }
            spawned.Clear();
        }
    }
}

