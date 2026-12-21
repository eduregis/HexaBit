using UnityEngine;
using UnityEngine.UI;

namespace HexaBit.Core {
    [AddComponentMenu("Layout/Honeycomb Layout Group")]
    public class HoneycombLayoutGroup : LayoutGroup {
        [Header("Honeycomb Settings")]
        [Tooltip("Number of columns in the grid.")]
        [SerializeField] private int columns = 3;

        [Tooltip("Size of each cell (width, height).")]
        [SerializeField] private Vector2 cellSize = new Vector2(71f, 65f);

        [Tooltip("Horizontal spacing between columns.")]
        [SerializeField] private float horizontalSpacing = 0f;

        [Tooltip("Vertical spacing between rows.")]
        [SerializeField] private float verticalSpacing = 0f;

        [Tooltip("If true, odd columns are shifted by half a cell (classic honeycomb).")]
        [SerializeField] private bool offsetOddColumns = true;

        [Tooltip("If true, the offset is applied horizontally instead of vertically.")]
        [SerializeField] private bool useHorizontalOffset = false;

        public override void CalculateLayoutInputHorizontal() {
            base.CalculateLayoutInputHorizontal();
            int count = rectChildren.Count;
            int rows = Mathf.CeilToInt((float)count / columns);
            float totalWidth = padding.horizontal + columns * cellSize.x + Mathf.Max(0, columns - 1) * horizontalSpacing;
            SetLayoutInputForAxis(totalWidth, totalWidth, -1, 0);
        }

        public override void CalculateLayoutInputVertical() {
            int count = rectChildren.Count;
            int rows = Mathf.CeilToInt((float)count / columns);
            float totalHeight = padding.vertical + rows * cellSize.y + Mathf.Max(0, rows - 1) * verticalSpacing;
            if (offsetOddColumns) {
                totalHeight += useHorizontalOffset ? 0f : (cellSize.y + verticalSpacing) * 0.5f;
            }
            SetLayoutInputForAxis(totalHeight, totalHeight, -1, 1);
        }

        public override void SetLayoutHorizontal() {
            SetCellsAlongAxis(0);
        }

        public override void SetLayoutVertical() {
            SetCellsAlongAxis(1);
        }

        private void SetCellsAlongAxis(int axis) {
            int count = rectChildren.Count;
            int rows = Mathf.CeilToInt((float)count / columns);
            int i = 0;

            for (int y = 0; y < rows; y++) {
                for (int x = 0; x < columns; x++) {
                    if (i >= count) break;

                    RectTransform child = rectChildren[i];
                    float posX = padding.left + x * (cellSize.x + horizontalSpacing);
                    float posY = padding.top + y * (cellSize.y + verticalSpacing);

                    if (offsetOddColumns && (x % 2 == 1)) {
                        if (useHorizontalOffset) {
                            posX += (cellSize.x + horizontalSpacing) * 0.5f;
                        } else {
                            posY += (cellSize.y + verticalSpacing) * 0.5f;
                        }
                    }

                    if (axis == 0) {
                        SetChildAlongAxis(child, 0, posX, cellSize.x);
                    } else {
                        SetChildAlongAxis(child, 1, posY, cellSize.y);
                    }

                    i++;
                }
            }
        }
    }
}