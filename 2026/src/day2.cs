Dictionary<char, Dictionary<char, int>> DistanceMap = new()
{
    ['r'] = new()
    {
        ['o'] = 1,
        ['y'] = 2,
        ['g'] = 3,
        ['b'] = 4,
        ['v'] = 5,
        ['r'] = 6,
    },
    ['o'] = new()
    {
        ['o'] = 6,
        ['y'] = 1,
        ['g'] = 2,
        ['b'] = 3,
        ['v'] = 4,
        ['r'] = 5,
    },
    ['y'] = new()
    {
        ['o'] = 5,
        ['y'] = 6,
        ['g'] = 1,
        ['b'] = 2,
        ['v'] = 3,
        ['r'] = 4,
    },
    ['g'] = new()
    {
        ['o'] = 4,
        ['y'] = 5,
        ['g'] = 6,
        ['b'] = 1,
        ['v'] = 2,
        ['r'] = 3,
    },
    ['b'] = new()
    {
        ['o'] = 3,
        ['y'] = 4,
        ['g'] = 5,
        ['b'] = 6,
        ['v'] = 1,
        ['r'] = 2,
    },
    ['v'] = new()
    {
        ['o'] = 2,
        ['y'] = 3,
        ['g'] = 4,
        ['b'] = 5,
        ['v'] = 6,
        ['r'] = 1,
    },
};

try
{
    using StreamReader reader = new("../inputs/day2");
    var instructions = reader.ReadLine() ?? "";

    Console.WriteLine($"Part I: {CalculateTravelDistance(instructions)}");
    Console.WriteLine(
        $"Part II: {CalculateTravelDistance(FindBestInstructionsOrder(instructions))}"
    );
}
catch (IOException e)
{
    Console.WriteLine("The file could not be read:");
    Console.WriteLine(e.Message);
}

int CalculateTravelDistance(string instructions)
{
    var inst = "r" + instructions;

    var travelDistance = 0;
    for (int i = 1; i < inst.Length; i++)
    {
        travelDistance += DistanceMap[inst[i - 1]][inst[i]];
    }

    return travelDistance;
}

string FindBestInstructionsOrder(string instructions)
{
    Dictionary<char, int> instructionsCount = new()
    {
        ['r'] = instructions.Count('r'),
        ['o'] = instructions.Count('o'),
        ['y'] = instructions.Count('y'),
        ['g'] = instructions.Count('g'),
        ['b'] = instructions.Count('b'),
        ['v'] = instructions.Count('v'),
    };

    var bestInstructions = "";
    var currentPosition = 'r';
    for (int i = 0; i < instructions.Length; i++)
    {
        foreach (var instDist in DistanceMap[currentPosition].OrderByDescending(dm => dm.Value))
        {
            if (instructionsCount[instDist.Key] > 0)
            {
                currentPosition = instDist.Key;
                bestInstructions += currentPosition;
                instructionsCount[currentPosition]--;
                break;
            }
        }
    }

    return bestInstructions;
}
