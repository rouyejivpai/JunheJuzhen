using UnityEditor;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 让 <see cref="SparseGridIntMapRef"/> 在被引用时可直接在 Inspector 内联编辑。
    /// 
    /// 用法：某个 MonoBehaviour/ScriptableObject 上有字段 SparseGridIntMapRef，
    /// 则该字段在 Inspector 中会出现 Foldout +（asset/inline 二选一）+ 网格绘制 UI。
    /// </summary>
    [CustomPropertyDrawer(typeof(SparseGridIntMapRef))]
    public sealed class SparseGridIntMapRefDrawer : PropertyDrawer
    {
        private const float CellSize = 22f;
        private const float MaxGridViewHeight = 360f;

        // Drawer 级别的 UI 状态（每个字段实例用 propertyPath 区分，避免多个对象/字段互相串状态）
        private static readonly System.Collections.Generic.Dictionary<string, Vector2> ScrollByPath = new();
        private static readonly System.Collections.Generic.Dictionary<string, bool> CenterByPath = new();
        private static readonly System.Collections.Generic.Dictionary<string, int> PaintValueByPath = new();
        private static readonly System.Collections.Generic.Dictionary<string, bool> EraseByPath = new();

        /// <summary>
        /// Unity 在绘制属性前会先询问高度。
        /// 我们根据是否展开、以及 heightHint 来动态计算网格区域高度，保证 Inspector 布局正确。
        /// </summary>
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!property.isExpanded) return EditorGUIUtility.singleLineHeight;

            var inline = property.FindPropertyRelative("inline");
            var heightHint = inline.FindPropertyRelative("heightHint");
            var h = Mathf.Max(1, heightHint.intValue);

            // 工具条：asset + w/h/default + toolbar(2行) + grid
            var gridHeight = Mathf.Min(MaxGridViewHeight, h * CellSize + 10f);

            return EditorGUIUtility.singleLineHeight /* foldout */
                   + EditorGUIUtility.singleLineHeight /* asset */
                   + EditorGUIUtility.singleLineHeight * 3 /* width/height/default */
                   + EditorGUIUtility.singleLineHeight * 2 /* paint/erase + center/fill */
                   + gridHeight;
        }

        /// <summary>
        /// 绘制属性本体：Foldout、Asset 引用、Inline 数据，以及网格编辑 UI。
        /// </summary>
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var path = property.propertyPath;

            // 第一行：foldout
            var r = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            property.isExpanded = EditorGUI.Foldout(r, property.isExpanded, label, true);
            if (!property.isExpanded)
            {
                EditorGUI.EndProperty();
                return;
            }

            EditorGUI.indentLevel++;

            var assetProp = property.FindPropertyRelative("asset");
            var inlineProp = property.FindPropertyRelative("inline");

            // 第二行：asset（如果不为空，则使用 asset 数据；inline 区域仅作为备用不生效）
            r.y += r.height;
            EditorGUI.PropertyField(r, assetProp, new GUIContent("Asset"));

            var useInline = assetProp.objectReferenceValue == null;

            // inline 内部字段
            var widthHint = inlineProp.FindPropertyRelative("widthHint");
            var heightHint = inlineProp.FindPropertyRelative("heightHint");
            var defaultValue = inlineProp.FindPropertyRelative("defaultValue");
            var entries = inlineProp.FindPropertyRelative("entries");

            EnsureState(path);

            // 这几个“工具条状态”即使引用了 asset，也允许调整（方便切回 inline 时继续使用）
            r.y += r.height;
            DrawToolbarLine1(path, entries);

            r.y += r.height;
            DrawToolbarLine2(path, inlineProp);

            // inline 数据本体与网格编辑：只有 useInline 时才允许编辑
            using (new EditorGUI.DisabledScope(!useInline))
            {
                // w/h/default
                r.y += r.height;
                EditorGUI.PropertyField(r, widthHint);
                r.y += r.height;
                EditorGUI.PropertyField(r, heightHint);
                r.y += r.height;
                EditorGUI.PropertyField(r, defaultValue);

                // grid
                r.y += r.height;
                DrawGrid(path, r, widthHint.intValue, heightHint.intValue, defaultValue.intValue, entries);

                // 对 SerializedProperty 的修改需要 Apply 才会落地
                if (GUI.changed)
                    property.serializedObject.ApplyModifiedProperties();
            }

            // 如果正在使用 asset，给出提示说明 inline 不会生效
            if (!useInline)
            {
                r.y += r.height * 2;
                EditorGUILayout.HelpBox("已引用 Asset：将使用资产数据；Inline 仅作为备用不会生效。若要内联编辑请清空 Asset。", MessageType.Info);
            }

            EditorGUI.indentLevel--;
            EditorGUI.EndProperty();
        }

        /// <summary>
        /// 为某个 propertyPath 初始化 UI 状态，避免 KeyNotFound。
        /// </summary>
        private static void EnsureState(string path)
        {
            if (!ScrollByPath.ContainsKey(path)) ScrollByPath[path] = Vector2.zero;
            if (!CenterByPath.ContainsKey(path)) CenterByPath[path] = true;
            if (!PaintValueByPath.ContainsKey(path)) PaintValueByPath[path] = 1;
            if (!EraseByPath.ContainsKey(path)) EraseByPath[path] = false;
        }

        /// <summary>
        /// 工具条第一行：Paint 数值、Erase 按钮、Clear（清空 entries）。
        /// </summary>
        private static void DrawToolbarLine1(string path, SerializedProperty entries)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                // PaintValue：即时输入（不需要回车/失焦提交）
                var paint = PaintValueByPath[path];
                paint = EditorGUILayout.IntField("Paint", paint, GUILayout.Width(160));
                // 允许负数：某些 map 可能用负数表达特殊含义
                PaintValueByPath[path] = paint;


                EraseByPath[path] = GUILayout.Toggle(EraseByPath[path], "Erase", "Button", GUILayout.Width(60));

                // Clear：直接清空 entries 数组
                if (GUILayout.Button("Clear", GUILayout.Width(60)))
                {
                    entries.ClearArray();
                    entries.serializedObject.ApplyModifiedProperties();
                }
            }
        }

        /// <summary>
        /// 工具条第二行：Center at (0,0) 开关 + FillRect 弹窗入口。
        /// </summary>
        private static void DrawToolbarLine2(string path, SerializedProperty inlineProp)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                CenterByPath[path] = EditorGUILayout.ToggleLeft("Center at (0,0)", CenterByPath[path], GUILayout.Width(140));

                if (GUILayout.Button("Fill Rect...", GUILayout.Width(90)))
                {
                    // 这里传入 serializedObject/inlineProp：弹窗内部直接批量写 entries（SerializedProperty）
                    SparseGridInlineFillRectPopup.Show(inlineProp.serializedObject, inlineProp, PaintValueByPath[path]);
                }

                GUILayout.FlexibleSpace();
            }
        }

        /// <summary>
        /// 绘制网格与交互：
        /// - 读取 entries 数组，判断某格是否存在 entry
        /// - 左键点击/拖拽写入 paint 值，或在 Erase 模式下删除 entry
        /// 
        /// 注意：这里操作的是 SerializedProperty(entries)，不是直接操作运行时对象。
        /// </summary>
        private static void DrawGrid(
            string path,
            Rect startRect,
            int width,
            int height,
            int defaultValue,
            SerializedProperty entries)
        {
            width = Mathf.Max(1, width);
            height = Mathf.Max(1, height);

            var totalW = width * CellSize;
            var totalH = height * CellSize;
            var viewH = Mathf.Min(MaxGridViewHeight, totalH + 10f);

            // ScrollView（IMGUI 版本）
            ScrollByPath[path] = GUI.BeginScrollView(
                new Rect(startRect.x, startRect.y, startRect.width, viewH),
                ScrollByPath[path],
                new Rect(0, 0, totalW + 4, totalH + 4));

            var rect = new Rect(0, 0, totalW, totalH);
            EditorGUI.DrawRect(rect, new Color(0.12f, 0.12f, 0.12f, 1f));

            // origin：决定网格显示坐标的起点
            int originX, originY;
            if (CenterByPath[path])
            {
                originX = -(width / 2);
                originY = -(height / 2);
            }
            else
            {
                // 非居中模式：默认 origin = (0,0) 左下角
                originX = 0;
                originY = 0;
            }

            var evt = Event.current;
            var mouseDown = (evt.type == EventType.MouseDown || evt.type == EventType.MouseDrag) && evt.button == 0;

            // 在 entries 数组中查找特定坐标的索引；不存在返回 -1。
            //（这里是 O(n) 查找，网格较大时会偏慢，但编辑器里通常可接受）
            int FindIndex(int x, int y)
            {
                for (int i = 0; i < entries.arraySize; i++)
                {
                    var e = entries.GetArrayElementAtIndex(i);
                    var pos = e.FindPropertyRelative("pos");
                    if (!TryReadGridVectorXY(pos, out var px, out var py))
                        continue;

                    if (px == x && py == y) return i;
                }
                return -1;
            }

            for (int gy = 0; gy < height; gy++)
            for (int gx = 0; gx < width; gx++)
            {
                var cellRect = new Rect(gx * CellSize, gy * CellSize, CellSize - 1f, CellSize - 1f);

                // y 轴从下往上更符合坐标直觉
                var x = originX + gx;
                var y = originY + (height - 1 - gy);

                var idx = FindIndex(x, y);
                var has = idx >= 0;

                // 读取显示值：有 entry 显示 entry.value，否则显示 defaultValue（但 label 只在 has 时显示）
                int val;
                if (has)
                {
                    var vProp = entries.GetArrayElementAtIndex(idx).FindPropertyRelative("value");
                    val = vProp != null ? vProp.intValue : defaultValue;
                }
                else
                {
                    val = defaultValue;
                }

                EditorGUI.DrawRect(cellRect, new Color(0.18f, 0.18f, 0.18f, 1f));
                if (has) EditorGUI.DrawRect(cellRect, new Color(0.2f, 0.6f, 0.2f, 0.35f));

                var label = has ? val.ToString() : string.Empty;
                GUI.Label(cellRect, label, EditorStyles.centeredGreyMiniLabel);

                // 交互：命中单元格后修改 entries
                if (mouseDown && cellRect.Contains(evt.mousePosition))
                {
                    if (EraseByPath[path])
                    {
                        // 擦除：存在则删除 entry
                        if (has)
                            entries.DeleteArrayElementAtIndex(idx);
                    }
                    else
                    {
                        // 绘制：不存在则插入新 entry，存在则覆盖 value
                        var paint = PaintValueByPath[path];
                        if (!has)
                        {
                            entries.InsertArrayElementAtIndex(entries.arraySize);
                            var e = entries.GetArrayElementAtIndex(entries.arraySize - 1);
                            var pos = e.FindPropertyRelative("pos");

                            // 如果 GridVector 子属性不可写（例如序列化异常/字段名不匹配），则撤销本次插入，避免留下脏数据
                            if (!TryWriteGridVectorXY(pos, x, y))
                            {
                                entries.DeleteArrayElementAtIndex(entries.arraySize - 1);
                            }
                            else
                            {
                                var vProp = e.FindPropertyRelative("value");
                                if (vProp != null) vProp.intValue = paint;
                            }
                        }
                        else
                        {
                            var vProp = entries.GetArrayElementAtIndex(idx).FindPropertyRelative("value");
                            if (vProp != null) vProp.intValue = paint;
                        }
                    }

                    // 让修改落地并刷新 Inspector
                    entries.serializedObject.ApplyModifiedProperties();
                    evt.Use();
                }
            }

            GUI.EndScrollView();
        }

        /// <summary>
        /// 从 SerializedProperty(pos) 中读取 x/y。
        /// 当前 SparseGridIntMapData.Entry.pos 是 Vector2Int，因此用 FindPropertyRelative("x"/"y") 读取。
        /// </summary>
        private static bool TryReadGridVectorXY(SerializedProperty posProp, out int x, out int y)
        {
            x = 0;
            y = 0;
            if (posProp == null) return false;

            // SparseGridIntMapData.Entry.pos 现在是 Vector2Int
            var px = posProp.FindPropertyRelative("x");
            var py = posProp.FindPropertyRelative("y");
            if (px == null || py == null) return false;

            x = px.intValue;
            y = py.intValue;
            return true;
        }

        /// <summary>
        /// 往 SerializedProperty(pos) 写入 x/y。
        /// 写入失败时返回 false（调用方应清理掉刚插入的 entry）。
        /// </summary>
        private static bool TryWriteGridVectorXY(SerializedProperty posProp, int x, int y)
        {
            if (posProp == null) return false;

            var px = posProp.FindPropertyRelative("x");
            var py = posProp.FindPropertyRelative("y");
            if (px == null || py == null) return false;

            px.intValue = x;
            py.intValue = y;
            return true;
        }

        /// <summary>
        /// Inline FillRect 弹窗：直接操作 SerializedProperty(entries) 批量写矩形区域。
        /// </summary>
        private sealed class SparseGridInlineFillRectPopup : EditorWindow
        {
            private SerializedObject _so;
            private SerializedProperty _inline;

            private int _x;
            private int _y;
            private int _w = 4;
            private int _h = 4;
            private int _value;
            private bool _overwrite = true;

            /// <summary>
            /// 打开弹窗。
            /// </summary>
            /// <param name="so">宿主对象 SerializedObject</param>
            /// <param name="inline">SparseGridIntMapRef.inline 对应的属性（会 Copy 一份）</param>
            /// <param name="value">默认填充的值</param>
            public static void Show(SerializedObject so, SerializedProperty inline, int value)
            {
                var win = CreateInstance<SparseGridInlineFillRectPopup>();
                win.titleContent = new GUIContent("Fill Rect");
                win._so = so;
                win._inline = inline.Copy();
                win._value = value;
                win.minSize = new Vector2(260, 160);
                win.ShowUtility();
            }

            /// <summary>
            /// 弹窗的 GUI 主循环。
            /// </summary>
            private void OnGUI()
            {
                if (_so == null || _inline == null)
                {
                    Close();
                    return;
                }

                // Update：读入最新序列化数据（否则可能写到旧快照）
                _so.Update();

                EditorGUILayout.LabelField("Fill Rect (Inline)", EditorStyles.boldLabel);
                _x = EditorGUILayout.IntField("X Min", _x);
                _y = EditorGUILayout.IntField("Y Min", _y);
                _w = Mathf.Max(1, EditorGUILayout.IntField("Width", _w));
                _h = Mathf.Max(1, EditorGUILayout.IntField("Height", _h));
                _value = EditorGUILayout.IntField("Value", _value);
                _overwrite = EditorGUILayout.Toggle("Overwrite", _overwrite);

                EditorGUILayout.Space(8);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Apply"))
                    {
                        var entries = _inline.FindPropertyRelative("entries");

                        // 遍历矩形区域，将每个格子写入指定 value
                        for (int yy = _y; yy < _y + _h; yy++)
                        for (int xx = _x; xx < _x + _w; xx++)
                        {
                            // overwrite=false 时：如果已存在 entry，则跳过
                            if (!_overwrite)
                            {
                                bool exists = false;
                                for (int i = 0; i < entries.arraySize; i++)
                                {
                                    var e = entries.GetArrayElementAtIndex(i);
                                    var pos = e.FindPropertyRelative("pos");
                                    if (TryReadGridVectorXY(pos, out var px, out var py) && px == xx && py == yy)
                                    {
                                        exists = true;
                                        break;
                                    }
                                }

                                if (exists) continue;
                            }

                            // 找到已有 entry（用于覆盖）
                            int idx = -1;
                            for (int i = 0; i < entries.arraySize; i++)
                            {
                                var e = entries.GetArrayElementAtIndex(i);
                                var pos = e.FindPropertyRelative("pos");
                                if (TryReadGridVectorXY(pos, out var px, out var py) && px == xx && py == yy)
                                {
                                    idx = i;
                                    break;
                                }
                            }

                            if (idx < 0)
                            {
                                // 不存在则插入新 entry
                                entries.InsertArrayElementAtIndex(entries.arraySize);
                                var e = entries.GetArrayElementAtIndex(entries.arraySize - 1);
                                var pos = e.FindPropertyRelative("pos");
                                if (!TryWriteGridVectorXY(pos, xx, yy))
                                {
                                    // 写不进去就撤销
                                    entries.DeleteArrayElementAtIndex(entries.arraySize - 1);
                                    continue;
                                }

                                var vProp = e.FindPropertyRelative("value");
                                if (vProp != null) vProp.intValue = _value;
                            }
                            else
                            {
                                // 已存在则覆盖 value
                                var vProp = entries.GetArrayElementAtIndex(idx).FindPropertyRelative("value");
                                if (vProp != null) vProp.intValue = _value;
                            }
                        }

                        // Apply：把修改写回宿主对象
                        _so.ApplyModifiedProperties();
                        Close();
                    }

                    if (GUILayout.Button("Cancel"))
                        Close();
                }
            }
        }
    }
}
