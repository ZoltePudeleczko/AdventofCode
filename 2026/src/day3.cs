var forest = new List<string>();

try
{
    using StreamReader reader = new("../inputs/day3");

    while (!reader.EndOfStream)
    {
        forest.Add(reader.ReadLine() ?? "");
    }
}
catch (IOException e)
{
    Console.WriteLine("The file could not be read:");
    Console.WriteLine(e.Message);
}

var result = 0;
var resultRotated = 0;

for (int x = 0; x < forest.Count; x++)
{
    for (int y = 0; y < forest[0].Length; y++)
    {
        if (forest[x][y] == '#')
        {
            result += CountSquares(new(x, y), forest);
            resultRotated += CountRotatedSquares(new(x, y), forest);
        }
    }
}

Console.WriteLine($"Part I: {result}");
Console.WriteLine($"Part II: {result + resultRotated}");

static int CountSquares((int X, int Y) topLeftCorner, List<string> forest)
{
    var count = 0;
    for (
        int length = 1;
        length < forest.Count - topLeftCorner.Y && length < forest[0].Length - topLeftCorner.X;
        length++
    )
    {
        if (
            forest[topLeftCorner.X + length][topLeftCorner.Y] == '#'
            && forest[topLeftCorner.X][topLeftCorner.Y + length] == '#'
            && forest[topLeftCorner.X + length][topLeftCorner.Y + length] == '#'
        )
        {
            count++;
        }
    }

    return count;
}

static int CountRotatedSquares((int X, int Y) topLeftCorner, List<string> forest)
{
    var count = 0;
    for (int rotateX = 1; topLeftCorner.X + rotateX < forest[0].Length; rotateX++)
    {
        for (int rotateY = 1; topLeftCorner.Y + rotateY < forest.Count; rotateY++)
        {
            if (forest[topLeftCorner.X + rotateX][topLeftCorner.Y + rotateY] == '#')
            {
                if (
                    topLeftCorner.X - rotateY >= 0
                    && topLeftCorner.Y + rotateX < forest.Count
                    && forest[topLeftCorner.X - rotateY][topLeftCorner.Y + rotateX] == '#'
                )
                {
                    if (
                        topLeftCorner.X + rotateX - rotateY >= 0
                        && topLeftCorner.Y + rotateX + rotateY < forest.Count
                        && forest[topLeftCorner.X + rotateX - rotateY][
                            topLeftCorner.Y + rotateX + rotateY
                        ] == '#'
                    )
                    {
                        count++;
                    }
                }
            }
        }
    }

    return count;
}
