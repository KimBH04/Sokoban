using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WorldController : MonoBehaviour
{
    public static MapData Data;

    [SerializeField] private MapData data;

    private World world;
    private Property[,] cache;
    private Vector2Int moved;

    private Coroutine coroutine;
    private Coroutine hintCoroutine;

    private const int HintLength = 10;
    private const float HintHoldSeconds = 1f;
    // WorldRenderer 타일의 sortingOrder(최대 3)보다 크게 둔다.
    private const int HintLineOrder = 10;

    [Header("Hint")]
    [SerializeField] private LineRenderer hintLine;
    [SerializeField] private WorldRenderer worldRenderer;

    private void Start()
    {
        if (Data == null)
            Data = data;

        cache = new Property[Data.Row, Data.Column];
        if (!MapHasher.TryParseToMap(Data.Map, cache, out _, out _))
        {
            Debug.LogError("잘못된 데이터");
            return;
        }

        world = new(
            Data.Row,
            Data.Column,
            Data.PlayerPosition,
            (Property[,])cache.Clone()
        );
    }

    public Property[,] GetMap(out int row, out int column)
    {
        row = world.Row;
        column = world.Column;
        return world.CloneMap();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (world == null)
            return;

        var v = Vector2Int.RoundToInt(context.ReadValue<Vector2>());
        if (moved != v)
        {
            Vector2Int move = new(
                moved.x == v.x ? 0 : v.x,
                moved.y == v.y ? 0 : v.y
            );
            if (move != Vector2Int.zero)
                world.TryMove(move);
            moved = v;
        }
    }

    public void Undo(InputAction.CallbackContext context)
    {
        if (coroutine != null || !context.started)
            return;
        
        world.Undo();
    }

    public void ResetWorld(InputAction.CallbackContext context)
    {
        if (coroutine != null || !context.started)
            return;
        
        world = new(
            Data.Row,
            Data.Column,
            Data.PlayerPosition,
            (Property[,])cache.Clone()
        );
    }

    public void Hint(InputAction.CallbackContext context)
    {
        if (coroutine != null || !context.started)
            return;
        
        if (world == null || hintCoroutine != null)
            return;

        hintCoroutine = StartCoroutine(ShowHint());
    }

    private IEnumerator ShowHint()
    {
        var path = PathFinder.SolvePath(world);
        if (path == null || path.Count == 0)
        {
            Debug.Log("해법 없음!");
            hintCoroutine = null;
            yield break;
        }

        var wait100ms = new WaitForSeconds(0.1f);

        hintLine.useWorldSpace = true;
        hintLine.sortingOrder = HintLineOrder;
        hintLine.positionCount = 1;
        hintLine.SetPosition(0, worldRenderer.GridToWorld(world.PlayerPosition));

        int cnt = Mathf.Min(HintLength, path.Count);
        for (int i = 0; i < cnt; i++)
        {
            yield return wait100ms;
            hintLine.positionCount = i + 2;
            hintLine.SetPosition(i + 1, worldRenderer.GridToWorld(path[i]));
        }

        yield return new WaitForSeconds(HintHoldSeconds);
        hintLine.positionCount = 0;
        hintCoroutine = null;
    }

    public void AutoPlay(InputAction.CallbackContext context)
    {
        if (!context.started)
            return;
        
        coroutine ??= StartCoroutine(StartAutoPlay());
    }

    private IEnumerator StartAutoPlay()
    {
        var path = PathFinder.SolvePath(world);
        if (path == null)
        {
            Debug.Log("해법 없음!");
            goto End;
        }

        var wait100ms = new WaitForSeconds(0.1f);

        int cnt = path.Count;
        for (int i = 0; i < cnt; i++)
        {
            var to = path[i] - world.PlayerPosition;
            world.TryMove(to);
            yield return wait100ms;
        }
    End:
        coroutine = null;
    }
}
