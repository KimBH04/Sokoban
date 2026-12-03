using System.Collections.Generic;
using UnityEngine;

public class World
{
    private readonly Property[,] map;
    public int Width { get; private set; }
    public int Height { get; private set; }

    public Vector2Int PlayerPosition { get; private set; }
    private readonly List<Vector2Int> boxPositions = new();
    private readonly List<Vector2Int> goalPositions = new();

    public IReadOnlyList<Vector2Int> BoxPositions => boxPositions;
    public IReadOnlyList<Vector2Int> GoalPositions => goalPositions;

    public World(int width, int height, Vector2Int playerPosition, Property[,] map)
    {
        Width = width;
        Height = height;
        PlayerPosition = playerPosition;
        this.map = (Property[,])map.Clone();

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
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
                if ((uint)back.x >= Width ||
                    (uint)back.y >= Height ||
                    map[back.x, back.y] != Property.Box &&
                    map[back.x, back.y] != Property.Wall
                )
                {
                    return false;
                }
                map[back.x, back.y] ^= Property.Box;
                map[to.x, to.y] ^= Property.Box;
                PlayerPosition = to;

                boxPositions[boxPositions.IndexOf(to)] = back;

                return true;
            
            default:
                PlayerPosition = to;
                return true;
        }
    }

    public Vector2Int GetHint()
    {
        return default;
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
        return (Property[,])map.Clone();
    }

    public World Clone()
    {
        return new(
            Width,
            Height,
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
