using System;
using System.Collections.Generic;
using System.IO;

namespace katalog;

public static class PositionRepository
{
    private const string RelativePath = "dane/pozycje.txt";

    public static string GetFilePath()
    {
        var basePath = Path.Combine(AppContext.BaseDirectory, RelativePath);
        if (File.Exists(basePath))
        {
            return basePath;
        }

        return Path.Combine(Directory.GetCurrentDirectory(), RelativePath);
    }

    public static List<Position> ReadAll()
    {
        var positions = new List<Position>();
        foreach (var line in File.ReadAllLines(GetFilePath()))
        {
            var parts = line.Split(';');
            if (parts.Length == 3
                && int.TryParse(parts[1], out var year)
                && int.TryParse(parts[2], out var rating))
            {
                positions.Add(new Position(parts[0].Trim(), year, rating));
            }
        }

        return positions;
    }

    public static void Add(Position position)
    {
        var line = $"{position.Title};{position.Year};{position.Rating}";
        File.AppendAllLines(GetFilePath(), new[] { line });
    }

    public static int Count()
    {
        return File.ReadAllLines(GetFilePath()).Length;
    }
}
