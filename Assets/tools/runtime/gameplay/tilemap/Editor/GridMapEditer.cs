using UnityEditor;
using UnityEngine;

namespace Tools.Runtime.Gameplay.Tilemap
{
    /// <summary>
    /// 通用网格编辑器基类：
    /// - 负责绘制公共 UI（工具条、网格、调试、FillRect 弹窗）
    /// - 通过抽象方法把“值类型相关逻辑”交给子类
    /// 这样后续支持 int/string/Prefab 等值类型时，只需新增一个轻量子类。
    /// </summary>
    public abstract class GridMapEditorBase<TMap, TValue> : Editor where TMap : ScriptableObject
    {
        protected const int CellSize = 22;

        protected Vector2 Scroll;
        protected int OriginX;
        protected int OriginY;
        protected TValue PaintValue;
        protected bool EraseMode;
        protected bool CenterAtZero;

        public override void OnInspectorGUI()
        {
            var map = (TMap)target;

            DrawHeader(map);
            EditorGUILayout.Space(6);
            DrawToolbar(map);
            EditorGUILayout.Space(6);
            DrawGrid(map);
            EditorGUILayout.Space(6);
            DrawEntriesDebug(map);
        }

        /// <summary>标题和基础参数区（宽高/defaultValue 等）。</summary>
        protected abstract void DrawHeader(TMap map);

        /// <summary>Map 宽度提示（至少 1）。</summary>
        protected abstract int GetWidthHint(TMap map);

        /// <summary>Map 高度提示（至少 1）。</summary>
        protected abstract int GetHeightHint(TMap map);

        /// <summary>尝试获取格子值。</summary>
        protected abstract bool TryGetCell(TMap map, GridVector pos, out TValue value);

        /// <summary>设置格子值。</summary>
        protected abstract void SetCell(TMap map, GridVector pos, TValue value);

        /// <summary>移除格子值。</summary>
        protected abstract void RemoveCell(TMap map, GridVector pos);

        /// <summary>清空整个 Map。</summary>
        protected abstract void ClearMap(TMap map);

        /// <summary>绘制 FillRect 逻辑。</summary>
        protected abstract void FillRect(TMap map, int x, int y, int w, int h, TValue value, bool overwrite);

        /// <summary>绘制“画笔值”输入控件。</summary>
        protected abstract TValue DrawPaintField(string label, TValue value);

        /// <summary>把值转成格子标签文本。</summary>
        protected abstract string GetValueLabel(TValue value);

        /// <summary>条目数量（用于 debug 文本）。</summary>
        protected abstract int GetEntriesCount(TMap map);

        /// <summary>输出所有条目到 Console。</summary>
        protected abstract void PrintEntries(TMap map);

        /// <summary>
        /// 工具条：画笔、擦除、清空、原点模式、FillRect 弹窗。
        /// </summary>
        protected virtual void DrawToolbar(TMap map)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                PaintValue = DrawPaintField("Paint", PaintValue);
                EraseMode = GUILayout.Toggle(EraseMode, "Erase", "Button", GUILayout.Width(60));

                if (GUILayout.Button("Clear All", GUILayout.Width(80)))
                {
                    Undo.RecordObject(map, "Clear Grid Map");
                    ClearMap(map);
                    EditorUtility.SetDirty(map);
                }
            }

            CenterAtZero = EditorGUILayout.ToggleLeft("Center at (0,0)", CenterAtZero);

            if (CenterAtZero)
            {
                var width = Mathf.Max(1, GetWidthHint(map));
                var height = Mathf.Max(1, GetHeightHint(map));

                OriginX = -(width / 2);
                OriginY = -(height / 2);

                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUILayout.IntField("Origin X", OriginX);
                    EditorGUILayout.IntField("Origin Y", OriginY);
                }
            }
            else
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    OriginX = EditorGUILayout.IntField("Origin X", OriginX);
                    OriginY = EditorGUILayout.IntField("Origin Y", OriginY);
                }
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Fill Rect...", GUILayout.Width(90)))
                {
                    GenericFillRectPopup<TMap, TValue>.Show(
                        map,
                        OriginX,
                        OriginY,
                        PaintValue,
                        FillRect,
                        DrawPaintField
                    );
                }

                GUILayout.FlexibleSpace();
            }
        }

        /// <summary>
        /// 网格绘制与鼠标涂抹：
        /// - 左键按下/拖拽：Set 或 Remove
        /// - y 轴显示为“从下往上”的坐标直觉
        /// </summary>
        protected virtual void DrawGrid(TMap map)
        {
            var width = Mathf.Max(1, GetWidthHint(map));
            var height = Mathf.Max(1, GetHeightHint(map));

            var totalW = width * CellSize;
            var totalH = height * CellSize;

            Scroll = EditorGUILayout.BeginScrollView(Scroll, GUILayout.Height(Mathf.Min(360, totalH + 10)));

            var rect = GUILayoutUtility.GetRect(totalW, totalH);
            EditorGUI.DrawRect(rect, new Color(0.12f, 0.12f, 0.12f, 1f));

            var evt = Event.current;
            var mouseDown = (evt.type == EventType.MouseDown || evt.type == EventType.MouseDrag) && evt.button == 0;

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var cellRect = new Rect(rect.x + x * CellSize, rect.y + y * CellSize, CellSize - 1, CellSize - 1);
                    var pos = new GridVector(OriginX + x, OriginY + (height - 1 - y));

                    var has = TryGetCell(map, pos, out var value);

                    EditorGUI.DrawRect(cellRect, new Color(0.18f, 0.18f, 0.18f, 1f));
                    if (has) EditorGUI.DrawRect(cellRect, new Color(0.2f, 0.6f, 0.2f, 0.35f));

                    if (has)
                    {
                        GUI.Label(cellRect, GetValueLabel(value), EditorStyles.centeredGreyMiniLabel);
                    }

                    if (mouseDown && cellRect.Contains(evt.mousePosition))
                    {
                        Undo.RecordObject(map, "Paint Grid Cell");
                        if (EraseMode) RemoveCell(map, pos);
                        else SetCell(map, pos, PaintValue);

                        EditorUtility.SetDirty(map);
                        evt.Use();
                    }
                }
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.HelpBox("左键拖拽绘制/擦除。Origin 用于控制网格坐标起点。", MessageType.Info);
        }

        protected virtual void DrawEntriesDebug(TMap map)
        {
            EditorGUILayout.LabelField("Entries: " + GetEntriesCount(map));
            if (GUILayout.Button("Print Entries To Console"))
            {
                PrintEntries(map);
            }
        }

        /// <summary>
        /// 通用 FillRect 弹窗（通过委托适配不同值类型）。
        /// </summary>
        private sealed class GenericFillRectPopup<TPopupMap, TPopupValue> : EditorWindow where TPopupMap : ScriptableObject
        {
            private TPopupMap _map;
            private int _x;
            private int _y;
            private int _w = 4;
            private int _h = 4;
            private TPopupValue _value;
            private bool _overwrite = true;

            private System.Action<TPopupMap, int, int, int, int, TPopupValue, bool> _fillAction;
            private System.Func<string, TPopupValue, TPopupValue> _drawValueField;

            public static void Show(
                TPopupMap map,
                int originX,
                int originY,
                TPopupValue value,
                System.Action<TPopupMap, int, int, int, int, TPopupValue, bool> fillAction,
                System.Func<string, TPopupValue, TPopupValue> drawValueField)
            {
                var win = CreateInstance<GenericFillRectPopup<TPopupMap, TPopupValue>>();
                win.titleContent = new GUIContent("Fill Rect");
                win._map = map;
                win._x = originX;
                win._y = originY;
                win._value = value;
                win._fillAction = fillAction;
                win._drawValueField = drawValueField;
                win.minSize = new Vector2(300, 180);
                win.ShowUtility();
            }

            private void OnGUI()
            {
                if (_map == null || _fillAction == null || _drawValueField == null)
                {
                    Close();
                    return;
                }

                EditorGUILayout.LabelField("Fill Rect", EditorStyles.boldLabel);
                _x = EditorGUILayout.IntField("X Min", _x);
                _y = EditorGUILayout.IntField("Y Min", _y);
                _w = Mathf.Max(1, EditorGUILayout.IntField("Width", _w));
                _h = Mathf.Max(1, EditorGUILayout.IntField("Height", _h));
                _value = _drawValueField("Value", _value);
                _overwrite = EditorGUILayout.Toggle("Overwrite", _overwrite);

                EditorGUILayout.Space(8);

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Apply"))
                    {
                        Undo.RecordObject(_map, "Fill Rect");
                        _fillAction(_map, _x, _y, _w, _h, _value, _overwrite);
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

    /// <summary>
    /// GridSoMap 的适配实现：
    /// 仅处理 ScriptableObject 类型细节，公共逻辑由基类复用。
    /// </summary>
    [CustomEditor(typeof(GridSoMap))]
    public sealed class GridMapEditorForSo : GridMapEditorBase<GridSoMap, ScriptableObject>
    {
        protected override void DrawHeader(GridSoMap map)
        {
            EditorGUILayout.LabelField("Grid SO Map (Generic Editor)", EditorStyles.boldLabel);

            using (var cc = new EditorGUI.ChangeCheckScope())
            {
                map.widthHint = Mathf.Max(1, EditorGUILayout.IntField("Width Hint", map.widthHint));
                map.heightHint = Mathf.Max(1, EditorGUILayout.IntField("Height Hint", map.heightHint));
                map.defaultValue = (ScriptableObject)EditorGUILayout.ObjectField(
                    "Default Value",
                    map.defaultValue,
                    typeof(ScriptableObject),
                    false
                );

                if (cc.changed) EditorUtility.SetDirty(map);
            }
        }

        protected override int GetWidthHint(GridSoMap map) => map.widthHint;
        protected override int GetHeightHint(GridSoMap map) => map.heightHint;

        protected override bool TryGetCell(GridSoMap map, GridVector pos, out ScriptableObject value) => map.TryGet(pos, out value);
        protected override void SetCell(GridSoMap map, GridVector pos, ScriptableObject value) => map.Set(pos, value);
        protected override void RemoveCell(GridSoMap map, GridVector pos) => map.Remove(pos);
        protected override void ClearMap(GridSoMap map) => map.Clear();
        protected override void FillRect(GridSoMap map, int x, int y, int w, int h, ScriptableObject value, bool overwrite)
            => map.FillRect(x, y, w, h, value, overwrite);

        protected override ScriptableObject DrawPaintField(string label, ScriptableObject value)
            => (ScriptableObject)EditorGUILayout.ObjectField(label, value, typeof(ScriptableObject), false);

        protected override string GetValueLabel(ScriptableObject value) => value != null ? value.name : "(None)";
        protected override int GetEntriesCount(GridSoMap map) => map.Entries.Count;

        protected override void PrintEntries(GridSoMap map)
        {
            foreach (var e in map.Entries)
            {
                Debug.Log("(" + e.pos.x + "," + e.pos.y + ") => " + (e.value != null ? e.value.name : "(None)"), map);
            }
        }
    }
}
