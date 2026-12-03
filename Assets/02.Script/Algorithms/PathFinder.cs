using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PathFinder
{
    public static readonly IReadOnlyList<Vector2Int> Directions = new Vector2Int[]
    {
        new( 1,  0),
        new(-1,  0),
        new( 0,  1),
        new( 0, -1),
    };

    /// <summary>
    /// 맵의 해법을 BFS로 찾습니다.
    /// </summary>
    /// <returns>해법 경로. 해법이 없다면 null입니다.</returns>
    public static List<Vector2Int> SolvePath(World world)
    {
        var map = world.CloneMap();

        var start = (world.PlayerPosition, new HashSet<Vector2Int>(world.BoxPositions));

        var startState = (world.PlayerPosition, PositinosToString(start.Item2));

        // 역탐색으로 찾는 경로
        Dictionary<(Vector2Int, string), (Vector2Int, string)> previousPathes = new();

        // 플레이어 위치 뿐 아니라 상자 위치들도 저장
        HashSet<(Vector2Int, string)> visitedState = new()
        {
            startState
        };

        // 큐
        Queue<(Vector2Int, HashSet<Vector2Int>)> posQueue = new();
        posQueue.Enqueue(start);

        while (posQueue.Count > 0)
        {
            var (from, boxPositions) = posQueue.Dequeue();
            var boxKey = PositinosToString(boxPositions);
            foreach (var goalPos in world.GoalPositions)
            {
                if (!boxPositions.Contains(goalPos))
                {
                    goto findContinue;
                }
            }

            // 경로 역탐색 후 반환
            List<Vector2Int> path = new();
            for (var fromState = (from, boxKey);
                 fromState != startState;
                 fromState = previousPathes[fromState]
            )
            {
                path.Add(fromState.from);
            }
            path.Add(world.PlayerPosition);
            path.Reverse();
            return path;

        findContinue:   // 도착 상태가 아님
            foreach (var dir in Directions)
            {
                var to = from + dir;
                if ((uint)to.x >= world.Width || (uint)to.y >= world.Height ||
                    map[to.x, to.y] == Property.Wall ||
                    visitedState.Contains((to, boxKey)))
                {
                    continue;
                }

                HashSet<Vector2Int> newBoxPositions = new(boxPositions);

                // 플레이어가 가려는 방향으로 상자가 있음
                if (newBoxPositions.Contains(to))
                {
                    var back = to + dir;
                    if ((uint)back.x >= world.Width || (uint)back.y >= world.Height ||
                        newBoxPositions.Contains(back) || map[back.x, back.y] == Property.Wall)
                    {
                        continue;
                    }

                    newBoxPositions.Remove(to);
                    newBoxPositions.Add(back);
                }

                posQueue.Enqueue((to, newBoxPositions));
                var next = (to, PositinosToString(newBoxPositions));
                previousPathes.Add(next, (from, boxKey));
                visitedState.Add(next);
            }
        }

        return null;
    }

    private static string PositinosToString(IReadOnlyCollection<Vector2Int> positions)
    {
        return string.Join(
            '|',
            positions
                .OrderBy(p => p.y)
                .ThenBy(p => p.x)
                .Select(p => $"{p.x},{p.y}")
        );
    }
}
