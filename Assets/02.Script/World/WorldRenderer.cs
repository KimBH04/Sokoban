using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// WorldController.GetMap()으로 맵을 읽어 SpriteRenderer 타일로 그린다.
/// 기존 코드는 수정하지 않고 읽기 전용으로만 접근한다.
/// 맵 좌표 (i, j) = (행, 열) → 월드 좌표 (i, j). (기본 배치 (j, -i)를 왼쪽 90° 회전한 결과)
/// </summary>
public class WorldRenderer : MonoBehaviour
{
    [SerializeField] private WorldController controller;
    [SerializeField] private float cellSize = 1f;
    [SerializeField, Tooltip("비워두면 Camera.main")] private Camera targetCamera;

    [Header("Sprites (비워두면 단색 사각형 사용)")]
    [SerializeField] private Sprite floorSprite;
    [SerializeField] private Sprite wallSprite;
    [SerializeField] private Sprite goalSprite;
    [SerializeField] private Sprite boxSprite;
    [SerializeField] private Sprite organizedSprite;
    [SerializeField] private Sprite playerSprite;

    [Header("Fallback Colors")]
    [SerializeField] private Color floorColor = new(0.85f, 0.85f, 0.85f);
    [SerializeField] private Color wallColor = new(0.25f, 0.25f, 0.3f);
    [SerializeField] private Color goalColor = new(1f, 0.85f, 0.2f);
    [SerializeField] private Color boxColor = new(0.7f, 0.45f, 0.2f);
    [SerializeField] private Color organizedColor = new(0.4f, 0.8f, 0.4f);
    [SerializeField] private Color playerColor = new(0.3f, 0.6f, 1f);

    private const int FloorOrder = 0;
    private const int GoalOrder = 1;
    private const int ObjectOrder = 2;
    private const int PlayerOrder = 3;

    private readonly List<SpriteRenderer> pool = new();
    private Sprite fallbackSprite;
    private Texture2D fallbackTexture;
    private Property[,] prev;
    private Vector3 offset;

    private void Awake()
    {
        fallbackTexture = new Texture2D(1, 1) { filterMode = FilterMode.Point };
        fallbackTexture.SetPixel(0, 0, Color.white);
        fallbackTexture.Apply();
        fallbackSprite = Sprite.Create(fallbackTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f / cellSize);
    }

    private void OnDestroy()
    {
        if (fallbackSprite != null) Destroy(fallbackSprite);
        if (fallbackTexture != null) Destroy(fallbackTexture);
    }

    private void LateUpdate()
    {
        if (controller == null)
            return;

        Property[,] map;
        int row, column;
        try
        {
            // WorldController.Start 이전에는 world가 null이다.
            map = controller.GetMap(out row, out column);
        }
        catch (System.NullReferenceException)
        {
            return;
        }

        if (!IsChanged(map, row, column))
            return;

        Draw(map, row, column);
        prev = map;
    }

    private bool IsChanged(Property[,] map, int row, int column)
    {
        if (prev == null || prev.GetLength(0) != row || prev.GetLength(1) != column)
            return true;

        for (int i = 0; i < row; i++)
            for (int j = 0; j < column; j++)
                if (prev[i, j] != map[i, j])
                    return true;

        return false;
    }

    private void Draw(Property[,] map, int row, int column)
    {
        int used = 0;

        // 맵 중심이 카메라 중심(xy)에 오도록 렌더러 위치를 맞추고, 타일은 중심 기준 오프셋으로 배치한다.
        var cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam != null)
        {
            var c = cam.transform.position;
            transform.position = new Vector3(c.x, c.y, transform.position.z);
        }
        offset = new Vector3((row - 1) * cellSize * 0.5f, (column - 1) * cellSize * 0.5f, 0f);

        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < column; j++)
            {
                var p = map[i, j];

                Put(ref used, i, j, floorSprite, floorColor, FloorOrder);

                if ((p & Property.Wall) != 0)
                {
                    Put(ref used, i, j, wallSprite, wallColor, ObjectOrder);
                    continue;
                }

                bool goal = (p & Property.Goal) != 0;
                bool box = (p & Property.Box) != 0;

                if (goal && box)
                    Put(ref used, i, j, organizedSprite, organizedColor, ObjectOrder);
                else if (goal)
                    Put(ref used, i, j, goalSprite, goalColor, GoalOrder);
                else if (box)
                    Put(ref used, i, j, boxSprite, boxColor, ObjectOrder);

                if ((p & Property.Player) != 0)
                    Put(ref used, i, j, playerSprite, playerColor, PlayerOrder);
            }
        }

        for (int k = used; k < pool.Count; k++)
            pool[k].gameObject.SetActive(false);
    }

    /// <summary>맵 좌표를 월드 좌표로 변환한다.</summary>
    public Vector3 GridToWorld(Vector2Int pos)
    {
        return transform.TransformPoint(new Vector3(pos.x * cellSize, pos.y * cellSize, 0f) - offset);
    }

    private void Put(ref int used, int i, int j, Sprite sprite, Color color, int order)
    {
        var sr = Acquire(used++);
        sr.sprite = sprite != null ? sprite : fallbackSprite;
        sr.color = sprite != null ? Color.white : color;
        sr.sortingOrder = order;
        sr.transform.localPosition = new Vector3(i * cellSize, j * cellSize, 0f) - offset;
        sr.gameObject.SetActive(true);
    }

    private SpriteRenderer Acquire(int index)
    {
        if (index < pool.Count)
            return pool[index];

        var go = new GameObject("Tile");
        go.transform.SetParent(transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        pool.Add(sr);
        return sr;
    }
}
