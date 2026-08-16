using Tools.Runtime.Gameplay;
using UnityEditor;
using UnityEngine;

namespace tools.runtime.gameplay.Buff
{
    /// <summary>
    /// `LevelEnemyMapSO` 的可视化编辑器。
    /// 说明：这里不修改原始 `LevelEnemyMapSO.cs`，而是单独提供一个 Editor，
    /// 这样结构体 `EnemyData` 也能直接在填充矩形、单格绘制时被编辑。
    /// </summary>
    [CustomEditor(typeof(LevelEnemyMapSO))]
    public sealed class LevelEnemyMapSOEditor : Editor
    {
        private const int CellSize = 22;

        // 视图滚动位置
        private Vector2 _scroll;

        // 网格逻辑原点
        private int _originX;
        private int _originY;

        // 当前画笔值
        private EnemyData _paintValue;

        // 是否进入擦除模式
        private bool _eraseMode;

        // 是否自动把原点居中到 (0,0)
        private bool _centerAtZero;

        public override void OnInspectorGUI()
        {
            var map = (LevelEnemyMapSO)target;

            EditorGUILayout.LabelField("Level Enemy Map", EditorStyles.boldLabel);

            // 基础参数区：宽高提示 + defaultValue
            using (var cc = new EditorGUI.ChangeCheckScope())
            {
                map.widthHint = Mathf.Max(1, EditorGUILayout.IntField("Width Hint", map.widthHint));
                map.heightHint = Mathf.Max(1, EditorGUILayout.IntField("Height Hint", map.heightHint));
                map.defaultValue = DrawEnemyDataField("Default Value", map.defaultValue);

                if (cc.changed)
                    EditorUtility.SetDirty(map);
            }

            EditorGUILayout.Space(6);
            DrawToolbar(map);
            EditorGUILayout.Space(6);
            DrawGrid(map);
            EditorGUILayout.Space(6);
            DrawEntriesDebug(map);
        }

        /// <summary>
        /// 工具栏：画笔、擦除、清空、原点、FillRect。
        /// </summary>
        private void DrawToolbar(LevelEnemyMapSO map)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                _paintValue = DrawEnemyDataField("Paint", _paintValue);
                _eraseMode = GUILayout.Toggle(_eraseMode, "Erase", "Button", GUILayout.Width(60));

                // 清空整个网格
                if (GUILayout.Button("Clear All", GUILayout.Width(80)))
                {
                    Undo.RecordObject(map, "Clear Grid Map");
                    map.Clear();
                    EditorUtility.SetDirty(map);
                }
            }

            // 原点模式：居中到 (0,0) 或手动输入
            _centerAtZero = EditorGUILayout.ToggleLeft("Center at (0,0)", _centerAtZero);

            if (_centerAtZero)
            {
                var width = Mathf.Max(1, map.widthHint);
                var height = Mathf.Max(1, map.heightHint);

                _originX = -(width / 2);
                _originY = -(height / 2);

                // 居中模式下原点只读
                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUILayout.IntField("Origin X", _originX);
                    EditorGUILayout.IntField("Origin Y", _originY);
                }
            }
            else
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    _originX = EditorGUILayout.IntField("Origin X", _originX);
                    _originY = EditorGUILayout.IntField("Origin Y", _originY);
                }
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                // 批量填充矩形区域
                if (GUILayout.Button("Fill Rect...", GUILayout.Width(90)))
                    LevelEnemyMapFillRectPopup.Show(map, _originX, _originY, _paintValue);

                GUILayout.FlexibleSpace();
            }
        }

        /// <summary>
        /// 绘制网格，并处理鼠标左键涂抹/擦除。
        /// </summary>
        private void DrawGrid(LevelEnemyMapSO map)
        {
            var width = Mathf.Max(1, map.widthHint);
            var height = Mathf.Max(1, map.heightHint);

            var totalW = width * CellSize;
            var totalH = height * CellSize;

            _scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.Height(Mathf.Min(360, totalH + 10)));

            var rect = GUILayoutUtility.GetRect(totalW, totalH);
            EditorGUI.DrawRect(rect, new Color(0.12f, 0.12f, 0.12f, 1f));

            var evt = Event.current;
            var mouseDown = (evt.type == EventType.MouseDown || evt.type == EventType.MouseDrag) && evt.button == 0;

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var cellRect = new Rect(rect.x + x * CellSize, rect.y + y * CellSize, CellSize - 1, CellSize - 1);
                    var pos = new Tools.Runtime.Gameplay.Tilemap.GridVector(_originX + x, _originY + (height - 1 - y));

                    var has = map.TryGet(pos, out var value);

                    // 背景和高亮
                    EditorGUI.DrawRect(cellRect, new Color(0.18f, 0.18f, 0.18f, 1f));
                    if (has)
                        EditorGUI.DrawRect(cellRect, new Color(0.2f, 0.6f, 0.2f, 0.35f));

                    // 结构体标签：显示 id + 关联 SO 名称
                    if (has)
                    {
                        GUI.Label(cellRect, GetEnemyLabel(value), EditorStyles.centeredGreyMiniLabel);
                    }

                    // 命中单元格时直接写入/删除
                    if (mouseDown && cellRect.Contains(evt.mousePosition))
                    {
                        Undo.RecordObject(map, "Paint Grid Cell");
                        if (_eraseMode) map.Remove(pos);
                        else map.Set(pos, _paintValue);

                        EditorUtility.SetDirty(map);
                        evt.Use();
                    }
                }
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.HelpBox("左键拖拽绘制/擦除。EnemyData 会以 id + MushroomSO 方式显示。", MessageType.Info);
        }

        /// <summary>
        /// 调试区：显示 entry 数量，并打印到 Console。
        /// </summary>
        private void DrawEntriesDebug(LevelEnemyMapSO map)
        {
            EditorGUILayout.LabelField($"Entries: {map.Entries.Count}");
            if (!GUILayout.Button("Print Entries To Console")) return;

            foreach (var e in map.Entries)
                Debug.Log($"({e.pos.x},{e.pos.y}) => {GetEnemyLabel(e.value)}", map);
        }

        /// <summary>
        /// 画一个 `EnemyData` 编辑控件。
        /// 这里是“结构体兼容”的关键：把每个字段都画出来即可。
        /// </summary>
        private static EnemyData DrawEnemyDataField(string label, EnemyData value)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField(label, EditorStyles.miniBoldLabel);

            // 注意：结构体是值类型，修改字段后要重新赋回去
            value.id = EditorGUILayout.TextField("Id", value.id);
            value.So = (MushroomSO)EditorGUILayout.ObjectField("Mushroom SO", value.So, typeof(MushroomSO), false);

            EditorGUILayout.EndVertical();
            return value;
        }

        /// <summary>
        /// 把结构体显示成网格中的短标签，避免格子里太挤。
        /// </summary>
        private static string GetEnemyLabel(EnemyData value)
        {
            var id = string.IsNullOrEmpty(value.id) ? "(no id)" : value.id;
            var so = value.So != null ? value.So.name : "(None)";
            return id + "\n" + so;
        }

        /// <summary>
        /// 填充矩形的弹窗。
        /// </summary>
        private sealed class LevelEnemyMapFillRectPopup : EditorWindow
        {
            private LevelEnemyMapSO _map;
            private int _x;
            private int _y;
            private int _w = 4;
            private int _h = 4;
            private EnemyData _value;
            private bool _overwrite = true;

            public static void Show(LevelEnemyMapSO map, int originX, int originY, EnemyData value)
            {
                var win = CreateInstance<LevelEnemyMapFillRectPopup>();
                win.titleContent = new GUIContent("Fill Rect");
                win._map = map;
                win._x = originX;
                win._y = originY;
                win._value = value;
                win.minSize = new Vector2(360, 220);
                win.ShowUtility();
            }

            private void OnGUI()
            {
                if (_map == null)
                {
                    Close();
                    return;
                }

                EditorGUILayout.LabelField("Fill Rect", EditorStyles.boldLabel);
                _x = EditorGUILayout.IntField("X Min", _x);
                _y = EditorGUILayout.IntField("Y Min", _y);
                _w = Mathf.Max(1, EditorGUILayout.IntField("Width", _w));
                _h = Mathf.Max(1, EditorGUILayout.IntField("Height", _h));
                _value = DrawEnemyDataField("Value", _value);
                _overwrite = EditorGUILayout.Toggle("Overwrite", _overwrite);

                EditorGUILayout.Space(8);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Apply"))
                    {
                        Undo.RecordObject(_map, "Fill Rect");
                        _map.FillRect(_x, _y, _w, _h, _value, _overwrite);
                        EditorUtility.SetDirty(_map);
                        Close();
                    }

                    if (GUILayout.Button("Cancel"))
                    {
                        Close();
                    }
                }
            }
        }
    }
}
