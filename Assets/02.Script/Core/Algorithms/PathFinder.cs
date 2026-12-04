using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;

public static class PathFinder
{
    public static readonly IReadOnlyList<Vector2Int> Directions = new Vector2Int[]
    {
        new( 1,  0),
        new( 0,  1),
        new(-1,  0),
        new( 0, -1),
    };

    /**
        상자 위치의 모든 상태를 체크하고 저장하기 때문에 굉장히 느립니다.
        상자를 많이 두지 마세요.
    */

    /// <summary>
    /// 맵의 해법을 BFS로 찾습니다.
    /// </summary>
    /// <returns>해법 경로. 해법이 없다면 null입니다.</returns>
    public static List<Vector2Int> SolvePath(World world)
    {
        var map = world.CloneMap();

        var start = (world.PlayerPosition, new HashSet<Vector2Int>(world.BoxPositions));

        var startState = (world.PlayerPosition, PositinosToHash(start.Item2, world.Column));

        // 역탐색으로 찾는 경로
        Dictionary<(Vector2Int, BigInteger), (Vector2Int, BigInteger)> previousPathes = new();

        // 플레이어 위치 뿐 아니라 상자 위치들도 저장
        HashSet<(Vector2Int, BigInteger)> visitedState = new()
        {
            startState
        };

        // 큐
        Queue<(Vector2Int, HashSet<Vector2Int>)> posQueue = new();
        posQueue.Enqueue(start);

        while (posQueue.Count > 0)
        {
            var (from, boxPositions) = posQueue.Dequeue();
            var boxKey = PositinosToHash(boxPositions, world.Column);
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
            // path.Add(world.PlayerPosition);
            path.Reverse();
            return path;

        findContinue:   // 도착 상태가 아님
            foreach (var dir in Directions)
            {
                var to = from + dir;
                if ((uint)to.x >= world.Row || (uint)to.y >= world.Column ||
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
                    if ((uint)back.x >= world.Row || (uint)back.y >= world.Column ||
                        newBoxPositions.Contains(back) || map[back.x, back.y] == Property.Wall ||
                        DeadlockBoxCheck(map, world.Row, world.Column, back))   // 더 이상 움직일 수 없는 상자 검사
                    {
                        continue;
                    }

                    newBoxPositions.Remove(to);
                    newBoxPositions.Add(back);
                }

                var next = (to, PositinosToHash(newBoxPositions, world.Column));
                if (visitedState.Add(next))     // 상태 방문 검사 후 추가
                {
                    previousPathes.Add(next, (from, boxKey));
                    posQueue.Enqueue((to, newBoxPositions));
                }
            }
        }

        return null;
    }

    private static BigInteger PositinosToHash(HashSet<Vector2Int> boxPositions, int column)
    {
        // 각 상자들의 위치를 비트 마스킹으로 저장
        // 순열 중복을 피하기 위한 정렬 후 정수로 변환
        BigInteger res = 0;
        foreach (var bit in boxPositions
            .OrderBy(p => p.x)
            .ThenBy(p => p.y)
            .Select(p => p.x * column + p.y))
        {
            res |= BigInteger.One << bit;
        }

        return res;
    }

    private static bool DeadlockBoxCheck(Property[,] map, int row, int column, Vector2Int boxPos)
    {
        if ((map[boxPos.x, boxPos.y] & Property.Goal) != 0)
            return false;

        for (int i = 0; i < 4; i++)
        {
            var a = boxPos + Directions[i];
            var b = boxPos + Directions[(i + 1) % 4];
            if (((uint)a.x >= row || (uint)a.y >= column || map[a.x, a.y] == Property.Wall) &&
                ((uint)b.x >= row || (uint)b.y >= column || map[b.x, b.y] == Property.Wall))
                return true;
        }

        return false;
    }
}
