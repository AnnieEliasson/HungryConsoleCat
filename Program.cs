while (true)
{
    int width = 9;
    int height = 10;

    int[] cat = [1, 5];
    int[] food = [5, 5];

    List<int[]> poop = [];
    int count = 0;
    int belly = 0;
    string direction = "none";
    bool gameOver = false;

    string[] scoreList = File.ReadAllLines("score.txt");


    Console.Clear();
    Console.WriteLine("....................🐈");
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine("┌────────────────────┐");
    Console.WriteLine("│                    │");
    Console.WriteLine("│ HUNGRY CONSOLE CAT │");
    Console.WriteLine("│                    │");
    Console.WriteLine("└────────────────────┘");

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(" ┌──────────────────┐");
    Console.WriteLine(" 🍕 Press 1 to Play │");
    Console.WriteLine(" └──────────────────┘");

    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(" ┌──────────────────┐");
    Console.WriteLine(" ❌ Press 2 to Quit │");
    Console.WriteLine(" └──────────────────┘");
    Console.ResetColor();
    Console.WriteLine("......................");

    ConsoleKeyInfo input = Console.ReadKey();

    if (input.Key == ConsoleKey.D1)
    {
        while (!gameOver)
        {
            Console.Clear();
            Console.Write($"🏆 {GetHighestScore(scoreList)}          ");
            Console.Write($"🎯 {GetLatestScore(scoreList)}");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("┌──────────────────┐");
            Console.WriteLine("│HUNGRY CONSOLE CAT│");
            Console.WriteLine($"🍕 : {count}");
            Console.WriteLine("└──────────────────┘");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌──────────────────┐");
            BorderBoundaries(cat, height, width);

            for (int yAxel = height; yAxel > 0; yAxel--)
            {
                Console.Write("│");
                for (int xAxel = 1; xAxel <= width; xAxel++)
                {
                    if (yAxel == cat[0] && xAxel == cat[1])
                    {
                        Console.Write("🐈");
                    }

                    else if (yAxel == food[0] && xAxel == food[1])
                    {
                        Console.Write("🍕");
                    }

                    else
                    {
                        PlacePoopInGrid(poop, yAxel, xAxel);
                    }
                }
                Console.WriteLine("│");
            }
            Console.WriteLine("└──────────────────┘");

            WritePoopStatus(belly);

            Controller(cat, ref belly, width, poop, ref direction);

            MoveCat(direction, cat);

            if (food[0] == cat[0] && food[1] == cat[1])
            {
                if (belly < 3)
                {
                    Console.Beep(800, 80);
                    count++;
                    belly++;

                    bool newFoodPlaced = false;

                    while (!newFoodPlaced)
                    {
                        food[0] = Random.Shared.Next(1, height + 1);
                        food[1] = Random.Shared.Next(1, width + 1);

                        bool onPoop = false;

                        foreach (int[] po in poop)
                        {
                            if (po[0] == food[0] && po[1] == food[1])
                            {
                                onPoop = true;
                                break;
                            }
                        }

                        if (food[0] == cat[0] && food[1] == cat[1])
                        {
                            onPoop = true;
                        }

                        if (!onPoop)
                        {
                            newFoodPlaced = true;
                        }
                    }
                }
                else
                {
                    Console.Beep(300, 50);
                }
            }

            foreach (int[] po in poop)
            {
                if (po[0] == cat[0] && po[1] == cat[1])
                {
                    Console.Beep(200, 1000);
                    File.AppendAllText("score.txt", count + "\n");

                    Console.Clear();
                    Console.WriteLine("┌──────────────────┐");
                    Console.WriteLine("│     GAME OVER    │");
                    Console.WriteLine("│                  │");
                    Console.WriteLine($"      🏆 : {GetHighestScore(scoreList)}\n");
                    Console.WriteLine($"      🍕 : {count}      ");
                    Console.WriteLine("│                  │");
                    Console.WriteLine("└──────────────────┘");
                    Console.WriteLine("    Press Enter..");

                    Console.ReadLine();
                    gameOver = true;
                    break;
                }
            }

            Thread.Sleep(100);
        }
    }
    else if (input.Key == ConsoleKey.D2)
    {
        return;
    }

}

static void Controller(int[] cat, ref int belly, int width, List<int[]> poop, ref string direction)
{
    if (Console.KeyAvailable)
    {
        ConsoleKeyInfo input = Console.ReadKey(true);

        if (input.Key == ConsoleKey.W)
        {
            direction = "up";
        }
        else if (input.Key == ConsoleKey.S)
        {
            direction = "down";
        }
        else if (input.Key == ConsoleKey.D)
        {
            direction = "right";
        }
        else if (input.Key == ConsoleKey.A)
        {
            direction = "left";
        }
        else if (input.Key == ConsoleKey.Spacebar)
        {
            if (belly == 3)
            {
                Console.Beep(200, 150);
                belly = 0;
                poop.Add([cat[0], cat[1]]);

            }
        }
    }

}

static void BorderBoundaries(int[] mark, int height, int width)
{
    // NER 
    if (mark[0] < 1)
        mark[0] = mark[0] + 1;
    // UPP
    else if (mark[0] > height)
        mark[0] = mark[0] - 1;
    // VÄNSTER
    else if (mark[1] < 1)
        mark[1] = mark[1] + 1;
    // HÖGER
    else if (mark[1] > width)
        mark[1] = mark[1] - 1;
}

static void PlacePoopInGrid(List<int[]> poop, int yAxel, int xAxel)
{
    bool poopHit = false;

    foreach (int[] po in poop)
    {
        if (yAxel == po[0] && xAxel == po[1])
        {
            Console.Write("💩");

            poopHit = true;
            break;
        }
    }

    if (!poopHit)
    {
        Console.Write("  ");
    }
}

static void WritePoopStatus(int belly)
{
    if (belly == 3)
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }
    else if (belly == 0)
    {
        Console.ForegroundColor = ConsoleColor.Green;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
    }

    if (belly == 0)
    {
        Console.WriteLine("┌──────────────────┐");
        Console.WriteLine("│      HUNGRY!     │");
        Console.WriteLine("└──────────────────┘");
    }
    else if (belly == 1)
    {
        Console.WriteLine("┌──────────────────┐");
        Console.WriteLine("|=====>            |");
        Console.WriteLine("└──────────────────┘");
    }
    else if (belly == 2)
    {
        Console.WriteLine("┌──────────────────┐");
        Console.WriteLine("|===========>      |");
        Console.WriteLine("└──────────────────┘");
    }
    else if (belly == 3)
    {
        Console.WriteLine("┌──────────────────┐");
        Console.WriteLine("|==== GO POOP! ====|");
        Console.WriteLine("└──────────────────┘");
    }
    Console.ResetColor();
}

static void MoveCat(string direction, int[] cat)
{
    if (direction == "up")
        cat[0]++;
    else if (direction == "down")
        cat[0]--;
    else if (direction == "left")
        cat[1]--;
    else if (direction == "right")
        cat[1]++;
}

static int GetHighestScore(string[] scoreList)
{
    List<int> highScores = [];

    foreach (string score in scoreList)
    {
        int scoreToInt = int.Parse(score);
        highScores.Add(scoreToInt);
    }

    highScores.Sort();
    highScores.Reverse();

    return highScores[0];
}

static int GetLatestScore(string[] scoreList)
{
    List<int> highScores = [];

    foreach (string score in scoreList)
    {
        int scoreToInt = int.Parse(score);
        highScores.Add(scoreToInt);
    }

    highScores.Reverse();

    return highScores[0];
}