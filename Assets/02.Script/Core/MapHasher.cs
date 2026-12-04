using UnityEngine;

public static class MapHasher
{
    public static string MapToHash(Property[,] map, int row, int column)
    {
        System.Text.StringBuilder builder = new();
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < column; j++)
            {
                builder.Append((char)((byte)map[i, j] + 'A'));
            }
            builder.Append('\n');
        }
        return builder.ToString()[..^1];
    }

    public static bool TryParseToMap(string hash, Property[,] res, out int row, out int column)
    {
        row = column = -1;
        try
        {
            string[] lines = hash.Split('\n');
            int r = lines.Length;
            int c = lines[0].Length;
            for (int i = 0; i < r; i++)
            {
                if (lines[i].Length != c)
                {
                    return false;
                }

                for (int j = 0; j < c; j++)
                {
                    res[i, j] = (Property)(byte)(lines[i][j] - 'A');
                }
            }

            row = r;
            column = c;
            return true;
        }
        catch
        {
            return false;
        }
    }
}
