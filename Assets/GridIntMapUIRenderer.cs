using System.Collections.Generic;
using Tools.Runtime.Gameplay.Tilemap;
using UnityEngine;
using UnityEngine.UI;

namespace Tools.Runtime.UI
{
    public class GridIntMapUIRenderer : MonoBehaviour
    {
        [Header("Settings")]
        public Vector2 cellSize = new Vector2(32, 32);
        public Vector2 spacing = new Vector2(2, 2);
        public GameObject cellPrefab;
        public RectTransform container;

        [Header("Colors Mapping")]
        public Color defaultColor = Color.gray;
        public Color valueColor = Color.green;

        private List<GameObject> _spawnedCells = new List<GameObject>();

        public void Render(SparseGridIntMapRef mapRef)
        {
            Clear();

            //清空子物体
            foreach (Transform child in container.transform)
            {
                Destroy(child.gameObject);
            }

            if (mapRef == null) return;

            SparseGridIntMapData data = mapRef.HasAsset ? null : mapRef.inline;
            // For now only inline data supports getting entries and width/height hints directly,
            // to support general case better, we could iterate from -width..width 
            // but let's assume we render based on inline's entries if possible or a bounded area.
            
            if (data != null)
            {
                int width = data.widthHint;
                int height = data.heightHint;

                if (width <= 0 || height <= 0) return;

                Vector2 containerSize = container.rect.size;
                float totalSpacingX = spacing.x * Mathf.Max(0, width - 1);
                float totalSpacingY = spacing.y * Mathf.Max(0, height - 1);

                Vector2 computedCellSize = new Vector2(
                    (containerSize.x - totalSpacingX) / width,
                    (containerSize.y - totalSpacingY) / height
                );

                Vector2 startPos = new Vector2(
                    container.rect.center.x - containerSize.x / 2f + computedCellSize.x / 2f, 
                    container.rect.center.y - containerSize.y / 2f + computedCellSize.y / 2f
                );

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        var cell = Instantiate(cellPrefab, container);
                        _spawnedCells.Add(cell);

                        var rect = cell.GetComponent<RectTransform>();
                        rect.localPosition = new Vector3(
                            startPos.x + x * (computedCellSize.x + spacing.x), 
                            startPos.y + y * (computedCellSize.y + spacing.y), 
                            0
                        );
                        rect.sizeDelta = computedCellSize;

                        GridVector gridPos = new GridVector(x - width / 2, y - height / 2); // Center aligned
                        
                        var img = cell.GetComponent<Image>();
                        var tmp = cell.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                        
                        if (mapRef.TryGet(gridPos, out int val) && val > 0)
                        {
                            if (img != null) img.color = valueColor;
                            if (tmp != null) tmp.text = val.ToString();
                        }
                        else
                        {
                            if (img != null) img.color = defaultColor;
                            if (tmp != null) tmp.text = "";
                        }
                    }
                }
            }
        }

        public void Clear()
        {
            foreach (var cell in _spawnedCells)
            {
                if (cell != null) Destroy(cell);
            }
            _spawnedCells.Clear();
        }
    }
}
