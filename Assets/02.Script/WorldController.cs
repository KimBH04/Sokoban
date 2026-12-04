using UnityEngine;
using UnityEngine.InputSystem;

public class WorldController : MonoBehaviour
{
    public static MapData Data;

    [SerializeField] private MapData data;

    private World world;
    private Property[,] cache;
    private Vector2Int moved;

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
        if (!context.started)
            return;
        
        world.Undo();
    }

    public void ResetWorld(InputAction.CallbackContext context)
    {
        if (!context.started)
            return;
        
        world = new(
            Data.Row,
            Data.Column,
            Data.PlayerPosition,
            (Property[,])cache.Clone()
        );
    }
}
