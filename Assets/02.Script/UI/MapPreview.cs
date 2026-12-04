using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 이미지(텍스처)를 만들지 않고 UI 메쉬로 맵 구조를 직접 그린다.
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class MapPreview : MaskableGraphic
{
    private static readonly Color FloorColor = new(0.16f, 0.16f, 0.18f);
    private static readonly Color WallColor = new(0.55f, 0.55f, 0.6f);
    private static readonly Color BoxColor = new(0.85f, 0.55f, 0.2f);
    private static readonly Color GoalColor = new(0.3f, 0.8f, 0.4f);
    private static readonly Color PlayerColor = new(0.3f, 0.6f, 1f);

    private MapData data;
    private Property[,] cells;

    public void SetMap(MapData mapData)
    {
        data = mapData;
        cells = null;

        if (data != null && !string.IsNullOrEmpty(data.Map))
        {
            var parsed = new Property[data.Row, data.Column];
            if (MapHasher.TryParseToMap(data.Map, parsed, out _, out _))
                cells = parsed;
        }

        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (cells == null) return;

        int rows = data.Row, cols = data.Column;
        Rect rect = GetPixelAdjustedRect();
        // 왼쪽(반시계)으로 90도 회전: 표시용 행/열은 서로 바뀐다
        int dispRows = cols, dispCols = rows;
        float cell = Mathf.Min(rect.width / dispCols, rect.height / dispRows);
        if (cell <= 0f) return;

        // 영역 중앙에 맞춰 배치, 첫 행이 위쪽
        float originX = rect.center.x - cell * dispCols * 0.5f;
        float originY = rect.center.y + cell * dispRows * 0.5f;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Property p = cells[i, j];
                float x = originX + i * cell;
                float y = originY - (cols - j) * cell;

                if ((p & Property.Wall) != 0)
                {
                    AddQuad(vh, x, y, cell, WallColor);
                    continue;
                }

                AddQuad(vh, x, y, cell, FloorColor);

                if ((p & Property.Goal) != 0)
                    AddQuad(vh, x + cell * 0.3f, y + cell * 0.3f, cell * 0.4f, GoalColor);
                if ((p & Property.Box) != 0)
                    AddQuad(vh, x + cell * 0.15f, y + cell * 0.15f, cell * 0.7f, BoxColor);
            }
        }

        // 플레이어 위치는 (Row, Column) = (x, y)
        Vector2Int pp = data.PlayerPosition;
        if (pp.x >= 0 && pp.x < rows && pp.y >= 0 && pp.y < cols)
        {
            float x = originX + pp.x * cell;
            float y = originY - (cols - pp.y) * cell;
            AddQuad(vh, x + cell * 0.25f, y + cell * 0.25f, cell * 0.5f, PlayerColor);
        }
    }

    private void AddQuad(VertexHelper vh, float x, float y, float size, Color c)
    {
        int start = vh.currentVertCount;
        Color32 col = c * color;
        vh.AddVert(new Vector3(x, y), col, Vector2.zero);
        vh.AddVert(new Vector3(x, y + size), col, Vector2.zero);
        vh.AddVert(new Vector3(x + size, y + size), col, Vector2.zero);
        vh.AddVert(new Vector3(x + size, y), col, Vector2.zero);
        vh.AddTriangle(start, start + 1, start + 2);
        vh.AddTriangle(start + 2, start + 3, start);
    }
}
