using UnityEngine;
using UnityEngine.InputSystem;

public class WorldController : MonoBehaviour
{
    public static MapData Data;

    [SerializeField] private MapData data;

    private World world;
    private Property[,] cache;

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
        if (world == null || !context.started)
            return;

        var v = context.ReadValue<Vector2>();
        world.TryMove(Vector2Int.RoundToInt(v));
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
