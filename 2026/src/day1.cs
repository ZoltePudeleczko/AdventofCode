var idsCounts = new Dictionary<int, int>();

try
{
    using StreamReader reader = new("../inputs/day1");

    while (!reader.EndOfStream)
    {
        var id = int.Parse(reader.ReadLine() ?? "");

        if (!idsCounts.TryAdd(id, 1))
        {
            idsCounts[id]++;
        }
    }
}
catch (IOException e)
{
    Console.WriteLine("The file could not be read:");
    Console.WriteLine(e.Message);
}

var ordered = idsCounts.OrderByDescending(idWithCount => idWithCount.Value);

Console.WriteLine(
    $"Part I: {ordered.ElementAt(0).Key * ordered.ElementAt(1).Key * ordered.ElementAt(2).Key}"
);
Console.WriteLine(
    $"Part II: {ordered.ElementAt(ordered.Count() - 1).Key * ordered.ElementAt(ordered.Count() - 2).Key * ordered.ElementAt(ordered.Count() - 3).Key}"
);
