Random random = new Random();

Console.WriteLine("would you like to play? (Y/N)");
if (ShouldPlay())
{
    PlayGame();
}

bool ShouldPlay()
{
    string response = Console.ReadLine();
    return response.ToLower().Equals("y");
}

void PlayGame()
{
    var play = true;

    while (play)
    {
        var target = GetTarget();
        var rollo = RollDice();

        Console.WriteLine($"Roll a number greater than {target} to win!");
        Console.WriteLine($"You rolled a {roll}");
        Console.WriteLine(WinOrLose(rollo, target));
        Console.WriteLine("\nPlay again? (Y/N");

        play = ShouldPlay();
    }
}

int GetTarget()
{
    return random.Next(1, 7);
}

int RollDice()
{
    return random.Next(1, 7);
}

string WinOrLose(int roll, int target)
{
    if(roll > target)
    {
        return "You win!";
    }
    return "You lose!";
}