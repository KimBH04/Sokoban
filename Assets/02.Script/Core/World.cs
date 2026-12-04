using System.Collections.Generic;
using UnityEngine;

public class World
{
    private readonly Property[,] map;
    public int Row { get; private set; }
    public int Column { get; private set; }

    public Vector2Int PlayerPosition { get; private set; }
    private readonly List<Vector2Int> boxPositions = new();
    private readonly List<Vector2Int> goalPositions = new();

    private readonly UndoStack stack = new();

    public IReadOnlyList<Vector2Int> BoxPositions => boxPositions;
    public IReadOnlyList<Vector2Int> GoalPositions => goalPositions;

    public World(int row, int column, Vector2Int playerPosition, Property[,] map)
    {
        Row = row;
        Column = column;
        PlayerPosition = playerPosition;
        this.map = (Property[,])map.Clone();

        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < column; j++)
            {
                switch (map[i, j])
                {
                    case Property.Box:
                        boxPositions.Add(new(i, j));
                        break;
                    
                    case Property.Goal:
                        goalPositions.Add(new(i, j));
                        break;
                    
                    default:
                        break;
                }
            }
        }
    }

    public bool TryMove(Vector2Int moveTo)
    {
        var to = PlayerPosition + moveTo;
        switch (map[to.x, to.y])
        {
            case Property.Wall:
                return false;
            
            case Property.Box:
            case Property.Organized:
                var back = to + moveTo;
                if ((uint)back.x >= Row ||
                    (uint)back.y >= Column ||
                    map[back.x, back.y] == Property.Box ||
                    map[back.x, back.y] == Property.Wall
                )
                {
                    return false;
                }
                map[back.x, back.y] ^= Property.Box;
                map[to.x, to.y] ^= Property.Box;

                stack.PushState(PlayerPosition, boxPositions);
                PlayerPosition = to;
                boxPositions[boxPositions.IndexOf(to)] = back;
                return true;
            
            default:
                stack.PushState(PlayerPosition, boxPositions);
                PlayerPosition = to;
                return true;
        }
    }

    public void Undo()
    {
        if (stack.TryPopPrevious(out var p, out var b))
        {
            PlayerPosition = p;
            int cnt = boxPositions.Count;
            for (int i = 0; i < cnt; i++)
            {
                var pos = boxPositions[i];
                map[pos.x, pos.y] ^= Property.Box;
                map[b[i].x, b[i].y] ^= Property.Box;
            }

            boxPositions.Clear();
            boxPositions.AddRange(b);
        }
    }

    public Vector2Int GetHint()
    {
        var path = PathFinder.SolvePath(this);
        if (path == null || path.Count == 0)
            return new(-1, -1);
        return path[0];
    }

    public bool IsSolved()
    {
        int cnt = boxPositions.Count;
        boxPositions.Sort();
        goalPositions.Sort();
        for (int i = 0; i < cnt; i++)
        {
            if (boxPositions[i] != goalPositions[i])
            {
                return false;
            }
        }
        return true;
    }

    public Property[,] CloneMap()
    {
        var map = (Property[,])this.map.Clone();
        map[PlayerPosition.x, PlayerPosition.y] ^= Property.Player;
        return map;
    }

    public World Clone()
    {
        return new(
            Row,
            Column,
            PlayerPosition,
            (Property[,])map.Clone()
        );
    }
}

[System.Flags]
public enum Property : byte
{
    None = 0,
    Wall = 1,
    Box = 2,
    Goal = 4,
    Organized = 6,
    Player = 8,
}
