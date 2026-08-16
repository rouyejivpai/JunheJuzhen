using UnityEditor;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// GridSoMapRef 的可视化编辑器（SO 引用作为值）。
    /// 
    /// 使用方式：在任意对象上声明字段：
    /// public GridSoMapRef map;
    /// 然后在 Inspector 里用网格编辑 entries。
    /// </summary>
    [CustomPropertyDrawer(typeof(GridSoMapRef))]
    public sealed class GridSOMapRefDrawer : PropertyDrawer
    {
        private const float CellSize = 22f;
        private const float MaxGridViewHeight = 360f;

        private static readonly System.Collections.Generic.Dictionary<string, Vector2> ScrollByPath = new();
        private static readonly System.Collections.Generic.Dictionary<string, bool> CenterByPath = new();
        private static readonly System.Collections.Generic.Dictionary<string, bool> EraseByPath = new();
        private static readonly System.Collections.Generic.Dictionary<string, ScriptableObject> PaintByPath = new();

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!property.isExpanded) return EditorGUIUtility.singleLineHeight;

            var inline = property.FindPropertyRelative("inline");
            var heightHint = inline.FindPropertyRelative("heightHint");
            var h = Mathf.Max(1, heightHint.intValue);
            var gridHeight = Mathf.Min(MaxGridViewHeight, h * CellSize + 10f);

            return EditorGUIUtility.singleLineHeight /* foldout */
                   + EditorGUIUtility.singleLineHeight /* asset */
                   + EditorGUIUtility.singleLineHeight * 3 /* width/height/default */
                   + EditorGUIUtility.singleLineHeight * 2 /* toolbars */
                   + gridHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var path = property.propertyPath;
            EnsureState(path);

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

            // Asset
            r.y += r.height;
            EditorGUI.PropertyField(r, assetProp, new GUIContent("Asset"));

            bool useInline = assetProp.objectReferenceValue == null;

            // Toolbars（状态可调，即使引用了 asset）
            r.y += r.height;
            DrawToolbar1(path, inlineProp);

            r.y += r.height;
            DrawToolbar2(path, inlineProp);

            // Inline 真实可编辑区域
            using (new EditorGUI.DisabledScope(!useInline))
            {
                var widthHint = inlineProp.FindPropertyRelative("widthHint");
                var heightHint = inlineProp.FindPropertyRelative("heightHint");
                var defaultValue = inlineProp.FindPropertyRelative("defaultValue");
                var entries = inlineProp.FindPropertyRelative("entries");

                r.y += r.height;
                EditorGUI.PropertyField(r, widthHint);
                r.y += r.height;
                EditorGUI.PropertyField(r, heightHint);
                r.y += r.height;
                EditorGUI.PropertyField(r, defaultValue);

                r.y += r.height;
                DrawGrid(path, r, widthHint.intValue, heightHint.intValue, entries);

                if (GUI.changed)
                    property.serializedObject.ApplyModifiedProperties();
            }

            if (!useInline)
            {
                r.y += r.height * 2;
                EditorGUILayout.HelpBox("已引用 Asset：将使用资产数据；Inline 仅作为备用不会生效。若要内联编辑请清空 Asset。", MessageType.Info);
            }

            EditorGUI.indentLevel--;
            EditorGUI.EndProperty();
        }

        private static void EnsureState(string path)
        {
            if (!ScrollByPath.ContainsKey(path)) ScrollByPath[path] = Vector2.zero;
            if (!CenterByPath.ContainsKey(path)) CenterByPath[path] = true;
            if (!EraseByPath.ContainsKey(path)) EraseByPath[path] = false;
            if (!PaintByPath.ContainsKey(path)) PaintByPath[path] = null;
        }

        private static void DrawToolbar1(string path, SerializedProperty inlineProp)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                PaintByPath[path] = (ScriptableObject)EditorGUILayout.ObjectField(
                    "Paint",
                    PaintByPath[path],
                    typeof(ScriptableObject),
                    false,
                    GUILayout.MinWidth(200));

                EraseByPath[path] = GUILayout.Toggle(EraseByPath[path], "Erase", "Button", GUILayout.Width(60));

                var entries = inlineProp.FindPropertyRelative("entries");
                if (GUILayout.Button("Clear", GUILayout.Width(60)))
                {
                    entries.ClearArray();
                    entries.serializedObject.ApplyModifiedProperties();
                }
            }
        }

        private static void DrawToolbar2(string path, SerializedProperty inlineProp)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                CenterByPath[path] = EditorGUILayout.ToggleLeft("Center at (0,0)", CenterByPath[path], GUILayout.Width(140));

                if (GUILayout.Button("Fill Rect...", GUILayout.Width(90)))
                    GridSOFillRectPopup.Show(inlineProp.serializedObject, inlineProp, PaintByPath[path]);

                GUILayout.FlexibleSpace();
            }
        }

        private static void DrawGrid(string path, Rect startRect, int width, int height, SerializedProperty entries)
        {
            width = Mathf.Max(1, width);
            height = Mathf.Max(1, height);

            var totalW = width * CellSize;
            var totalH = height * CellSize;
            var viewH = Mathf.Min(MaxGridViewHeight, totalH + 10f);

            ScrollByPath[path] = GUI.BeginScrollView(
                new Rect(startRect.x, startRect.y, startRect.width, viewH),
                ScrollByPath[path],
                new Rect(0, 0, totalW + 4, totalH + 4));

            var bg = new Rect(0, 0, totalW, totalH);
            EditorGUI.DrawRect(bg, new Color(0.12f, 0.12f, 0.12f, 1f));

            int originX, originY;
            if (CenterByPath[path])
            {
                originX = -(width / 2);
                originY = -(height / 2);
            }
            else
            {
                originX = 0;
                originY = 0;
            }

            var evt = Event.current;
            bool mouseDown = (evt.type == EventType.MouseDown || evt.type == EventType.MouseDrag) && evt.button == 0;

            int FindIndex(int x, int y)
            {
                for (int i = 0; i < entries.arraySize; i++)
                {
                    var e = entries.GetArrayElementAtIndex(i);
                    var pos = e.FindPropertyRelative("pos");
                    var px = pos.FindPropertyRelative("x").intValue;
                    var py = pos.FindPropertyRelative("y").intValue;
                    if (px == x && py == y) return i;
                }
                return -1;
            }

            for (int gy = 0; gy < height; gy++)
            for (int gx = 0; gx < width; gx++)
            {
                var cellRect = new Rect(gx * CellSize, gy * CellSize, CellSize - 1f, CellSize - 1f);

                var x = originX + gx;
                var y = originY + (height - 1 - gy);

                var idx = FindIndex(x, y);
                var has = idx >= 0;

                EditorGUI.DrawRect(cellRect, new Color(0.18f, 0.18f, 0.18f, 1f));
                if (has) EditorGUI.DrawRect(cellRect, new Color(0.2f, 0.6f, 0.2f, 0.35f));

                if (has)
                {
                    var vProp = entries.GetArrayElementAtIndex(idx).FindPropertyRelative("value");
                    var obj = vProp.objectReferenceValue;
                    var label = obj != null ? obj.name : "(None)";
                    GUI.Label(cellRect, label, EditorStyles.centeredGreyMiniLabel);
                }

                if (mouseDown && cellRect.Contains(evt.mousePosition))
                {
                    if (EraseByPath[path])
                    {
                        if (has) entries.DeleteArrayElementAtIndex(idx);
                    }
                    else
                    {
                        var paint = PaintByPath[path];
                        if (!has)
                        {
                            entries.InsertArrayElementAtIndex(entries.arraySize);
                            var e = entries.GetArrayElementAtIndex(entries.arraySize - 1);
                            var pos = e.FindPropertyRelative("pos");
                            pos.FindPropertyRelative("x").intValue = x;
                            pos.FindPropertyRelative("y").intValue = y;
                            e.FindPropertyRelative("value").objectReferenceValue = paint;
                        }
                        else
                        {
                            entries.GetArrayElementAtIndex(idx).FindPropertyRelative("value").objectReferenceValue = paint;
                        }
                    }

                    entries.serializedObject.ApplyModifiedProperties();
                    evt.Use();
                }
            }

            GUI.EndScrollView();
        }

        private sealed class GridSOFillRectPopup : EditorWindow
        {
            private SerializedObject _so;
            private SerializedProperty _inline;

            private int _x;
            private int _y;
            private int _w = 4;
            private int _h = 4;
            private ScriptableObject _value;
            private bool _overwrite = true;

            public static void Show(SerializedObject so, SerializedProperty inlineProp, ScriptableObject value)
            {
                var win = CreateInstance<GridSOFillRectPopup>();
                win.titleContent = new GUIContent("Fill Rect");
                win._so = so;
                win._inline = inlineProp.Copy();
                win._value = value;
                win.minSize = new Vector2(280, 180);
                win.ShowUtility();
            }

            private void OnGUI()
            {
                if (_so == null || _inline == null)
                {
                    Close();
                    return;
                }

                _so.Update();

                EditorGUILayout.LabelField("Fill Rect (SO)", EditorStyles.boldLabel);
                _x = EditorGUILayout.IntField("X Min", _x);
                _y = EditorGUILayout.IntField("Y Min", _y);
                _w = Mathf.Max(1, EditorGUILayout.IntField("Width", _w));
                _h = Mathf.Max(1, EditorGUILayout.IntField("Height", _h));
                _value = (ScriptableObject)EditorGUILayout.ObjectField("Value", _value, typeof(ScriptableObject), false);
                _overwrite = EditorGUILayout.Toggle("Overwrite", _overwrite);

                EditorGUILayout.Space(8);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Apply"))
                    {
                        var entries = _inline.FindPropertyRelative("entries");

                        for (int yy = _y; yy < _y + _h; yy++)
                        for (int xx = _x; xx < _x + _w; xx++)
                        {
                            if (!_overwrite)
                            {
                                bool exists = false;
                                for (int i = 0; i < entries.arraySize; i++)
                                {
                                    var e = entries.GetArrayElementAtIndex(i);
                                    var pos = e.FindPropertyRelative("pos");
                                    if (pos.FindPropertyRelative("x").intValue == xx && pos.FindPropertyRelative("y").intValue == yy)
                                    {
                                        exists = true;
                                        break;
                                    }
                                }
                                if (exists) continue;
                            }

                            int idx = -1;
                            for (int i = 0; i < entries.arraySize; i++)
                            {
                                var e = entries.GetArrayElementAtIndex(i);
                                var pos = e.FindPropertyRelative("pos");
                                if (pos.FindPropertyRelative("x").intValue == xx && pos.FindPropertyRelative("y").intValue == yy)
                                {
                                    idx = i;
                                    break;
                                }
                            }

                            if (idx < 0)
                            {
                                entries.InsertArrayElementAtIndex(entries.arraySize);
                                var e = entries.GetArrayElementAtIndex(entries.arraySize - 1);
                                var pos = e.FindPropertyRelative("pos");
                                pos.FindPropertyRelative("x").intValue = xx;
                                pos.FindPropertyRelative("y").intValue = yy;
                                e.FindPropertyRelative("value").objectReferenceValue = _value;
                            }
                            else
                            {
                                entries.GetArrayElementAtIndex(idx).FindPropertyRelative("value").objectReferenceValue = _value;
                            }
                        }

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
