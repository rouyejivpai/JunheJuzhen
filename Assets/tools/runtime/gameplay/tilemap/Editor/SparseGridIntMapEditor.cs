using UnityEditor;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 不使用 asmdef 的版本：把编辑器脚本放在任意 Editor 文件夹下即可被 Unity 识别为 Editor-only。
    /// 选中 <see cref="global::Tools.Runtime.Gameplay.Tilemap.GridIntMap"/> 资产后，在 Inspector 里显示一个“网格绘制”编辑器。
    /// </summary>
    [CustomEditor(typeof(global::Tools.Runtime.Gameplay.Tilemap.GridIntMap))]
    public sealed class SparseGridIntMapEditor : Editor
    {
        private const int CellSize = 22;
        private Vector2 _scroll;

        // 网格左下角（或显示起点）的世界坐标原点：cell(0,0) 对应的逻辑坐标
        private int _originX;
        private int _originY;

        // 当前笔刷的写入值
        private int _paintValue = 1;
        // 是否擦除模式（true=Remove，false=Set）
        private bool _eraseMode;

        // 是否让网格“尽量居中到 (0,0)”（会自动推导 origin）
        private bool _centerAtZero;

        /// <summary>
        /// Unity Inspector 主入口：绘制自定义 Inspector。
        /// </summary>
        public override void OnInspectorGUI()
        {
            var map = (global::Tools.Runtime.Gameplay.Tilemap.GridIntMap)target;

            EditorGUILayout.LabelField("Sparse Grid Int Map", EditorStyles.boldLabel);

            // 基础参数区：宽高提示 + defaultValue
            // ChangeCheckScope：只有值变化时才 SetDirty，避免无意义的脏标记。
            using (var cc = new EditorGUI.ChangeCheckScope())
            {
                map.widthHint = System.Math.Max(1, EditorGUILayout.IntField("Width Hint", map.widthHint));
                map.heightHint = System.Math.Max(1, EditorGUILayout.IntField("Height Hint", map.heightHint));
                map.defaultValue = EditorGUILayout.IntField("Default Value", map.defaultValue);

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
        /// 绘制工具条：笔刷值、擦除开关、清空、居中/原点，以及 Fill Rect 弹窗入口。
        /// </summary>
        private void DrawToolbar(global::Tools.Runtime.Gameplay.Tilemap.GridIntMap map)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                _paintValue = EditorGUILayout.IntField("Paint Value", _paintValue);
                _eraseMode = GUILayout.Toggle(_eraseMode, "Erase", "Button", GUILayout.Width(60));

                // 清空整个 Map（entries 全清）
                if (GUILayout.Button("Clear All", GUILayout.Width(80)))
                {
                    Undo.RecordObject(map, "Clear Grid Map");
                    map.Clear();
                    EditorUtility.SetDirty(map);
                }
            }

            // 原点模式：居中到 (0,0) 或手动输入 origin
            _centerAtZero = EditorGUILayout.ToggleLeft("Center at (0,0)", _centerAtZero);

            // 开启居中时，Origin 由 width/height 自动推导；关闭时保留手动输入
            if (_centerAtZero)
            {
                // 对齐规则：让显示区域的“中心格”尽量落在 (0,0)。
                // 这里用 floor(width/2) / floor(height/2) 来处理奇偶数。
                var width = System.Math.Max(1, map.widthHint);
                var height = System.Math.Max(1, map.heightHint);

                _originX = -(width / 2);
                _originY = -(height / 2);

                // 只读显示（避免用户误以为可编辑）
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
                    SparseGridFillRectPopup.Show(map, _originX, _originY, _paintValue);

                GUILayout.FlexibleSpace();
            }
        }

        /// <summary>
        /// 绘制网格视图，并处理鼠标左键按下/拖拽的“涂抹/擦除”。
        /// </summary>
        private void DrawGrid(global::Tools.Runtime.Gameplay.Tilemap.GridIntMap map)
        {
            var width = System.Math.Max(1, map.widthHint);
            var height = System.Math.Max(1, map.heightHint);

            var totalW = width * CellSize;
            var totalH = height * CellSize;

            // ScrollView：当网格过大时允许滚动（最大高度 360）
            _scroll = EditorGUILayout.BeginScrollView(_scroll, GUILayout.Height(System.Math.Min(360, totalH + 10)));

            var rect = GUILayoutUtility.GetRect(totalW, totalH);
            EditorGUI.DrawRect(rect, new Color(0.12f, 0.12f, 0.12f, 1f));

            var evt = Event.current;
            // 鼠标左键点击/拖拽：用于绘制
            bool mouseDown = (evt.type == EventType.MouseDown || evt.type == EventType.MouseDrag) && evt.button == 0;

            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var cellRect = new Rect(rect.x + x * CellSize, rect.y + y * CellSize, CellSize - 1, CellSize - 1);

                // y 轴从下往上更符合坐标直觉
                var pos = new global::Tools.Runtime.Gameplay.Tilemap.GridVector(_originX + x, _originY + (height - 1 - y));
                var has = map.TryGet(pos, out var v);
                var val = has ? v : map.defaultValue;

                // 背景 + 高亮（有 entry 的格子用绿色浅高亮）
                EditorGUI.DrawRect(cellRect, new Color(0.18f, 0.18f, 0.18f, 1f));
                if (has)
                    EditorGUI.DrawRect(cellRect, new Color(0.2f, 0.6f, 0.2f, 0.35f));

                // 只有显式 entry 才显示数字；否则留空（defaultValue 不显示）
                var label = has ? val.ToString() : string.Empty;
                GUI.Label(cellRect, label, EditorStyles.centeredGreyMiniLabel);

                // 绘制/擦除：命中单元格后立刻应用并消费事件
                if (mouseDown && cellRect.Contains(evt.mousePosition))
                {
                    Undo.RecordObject(map, "Paint Grid Cell");
                    if (_eraseMode) map.Remove(pos);
                    else map.Set(pos, _paintValue);

                    EditorUtility.SetDirty(map);
                    evt.Use();
                }
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.HelpBox("左键拖拽绘制/擦除。Origin 用于控制网格坐标起点。", MessageType.Info);
        }

        /// <summary>
        /// Debug 区：显示当前 entry 数量，并可打印所有 entry 到 Console。
        /// </summary>
        private void DrawEntriesDebug(global::Tools.Runtime.Gameplay.Tilemap.GridIntMap map)
        {
            EditorGUILayout.LabelField($"Entries: {map.Entries.Count}");
            if (!GUILayout.Button("Print Entries To Console")) return;

            foreach (var e in map.Entries)
                Debug.Log($"{e.pos} => {e.value}", map);
        }

        /// <summary>
        /// “填充矩形”工具弹窗：一次性往网格里写入一个矩形范围。
        /// </summary>
        private sealed class SparseGridFillRectPopup : EditorWindow
        {
            private global::Tools.Runtime.Gameplay.Tilemap.GridIntMap _map;
            private int _x;
            private int _y;
            private int _w = 4;
            private int _h = 4;
            private int _value;
            private bool _overwrite = true;

            /// <summary>
            /// 打开弹窗。
            /// </summary>
            /// <param name="map">目标 Map 资产</param>
            /// <param name="originX">当前编辑器 originX（作为默认 XMin）</param>
            /// <param name="originY">当前编辑器 originY（作为默认 YMin）</param>
            /// <param name="value">当前笔刷值（作为默认填充值）</param>
            public static void Show(global::Tools.Runtime.Gameplay.Tilemap.GridIntMap map, int originX, int originY, int value)
            {
                var win = CreateInstance<SparseGridFillRectPopup>();
                win.titleContent = new GUIContent("Fill Rect");
                win._map = map;
                win._x = originX;
                win._y = originY;
                win._value = value;
                win.minSize = new Vector2(260, 160);
                win.ShowUtility();
            }

            /// <summary>
            /// 弹窗的 GUI 主循环。
            /// </summary>
            private void OnGUI()
            {
                // 如果目标对象被销毁/丢失，直接关闭窗口防止 NRE
                if (_map == null)
                {
                    Close();
                    return;
                }

                EditorGUILayout.LabelField("Fill Rect", EditorStyles.boldLabel);
                _x = EditorGUILayout.IntField("X Min", _x);
                _y = EditorGUILayout.IntField("Y Min", _y);
                _w = System.Math.Max(1, EditorGUILayout.IntField("Width", _w));
                _h = System.Math.Max(1, EditorGUILayout.IntField("Height", _h));
                _value = EditorGUILayout.IntField("Value", _value);
                _overwrite = EditorGUILayout.Toggle("Overwrite", _overwrite);

                EditorGUILayout.Space(8);

                using (new EditorGUILayout.HorizontalScope())
                {
                    // Apply：调用 Map 的 FillRect 实际写入
                    if (GUILayout.Button("Apply"))
                    {
                        Undo.RecordObject(_map, "Fill Rect");
                        _map.FillRect(_x, _y, _w, _h, _value, _overwrite);
                        EditorUtility.SetDirty(_map);
                        Close();
                    }

                    // Cancel：不做任何修改
                    if (GUILayout.Button("Cancel"))
                        Close();
                }
            }
        }
    }
}
