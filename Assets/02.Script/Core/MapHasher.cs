using UnityEngine;

public static class MapHasher
{
    public static string MapToHash(Property[,] map, int width, int height)
    {
        System.Text.StringBuilder builder = new();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                builder.Append((char)((byte)map[i, j] + 'A'));
            }
            builder.Append('\n');
        }
        return builder.ToString()[..^1];
    }

    public static bool TryParseToMap(string hash, Property[,] res, out int width, out int height)
    {
        width = height = -1;
        try
        {
            string[] lines = hash.Split('\n');
            int w = lines.Length;
            int h = lines[0].Length;
            for (int i = 0; i < w; i++)
            {
                if (lines[i].Length != h)
                {
                    return false;
                }

                for (int j = 0; j < h; j++)
                {
                    res[i, j] = (Property)(byte)(lines[i][j] - 'A');
                }
            }

            width = w;
            height = h;
            return true;
        }
        catch
        {
            return false;
        }
    }
}
