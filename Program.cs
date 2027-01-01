var threeQuotes =
    """
    Hello
    World
    """.ReplaceLineEndings("\n");

var fourQuotes =
    """"
    Hello
    World
    """".ReplaceLineEndings("\n");

Console.WriteLine(threeQuotes);
Console.WriteLine(fourQuotes);
