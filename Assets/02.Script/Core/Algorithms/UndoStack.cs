using System.Collections.Generic;
using UnityEngine;

public class UndoStack
{
    private readonly Stack<(Vector2Int player, List<Vector2Int> boxes)> undo = new();

    public int Count => undo.Count;

    public void PushState(Vector2Int playerPos, IReadOnlyList<Vector2Int> boxPoses)
    {
        undo.Push((playerPos, new(boxPoses)));
    }

    public bool TryPopPrevious(out Vector2Int playerPos, out List<Vector2Int> boxPoses)
    {
        bool res = undo.TryPop(out var pb);
        (playerPos, boxPoses) = pb;
        return res;
    }
}
