

Random rnd = new Random();
int num1 = 11;

for (int i = 0; i < 4; i++)
{
    int rndnum1 = rnd.Next(1, 30);
    int rndnum2 = rnd.Next(1, 30);
    
    Console.WriteLine($"Random Number 1: {rndnum1}");
    Console.WriteLine($"Random Number 2: {rndnum2}");
    Console.WriteLine($"Max: {Math.Max(rndnum1, rndnum2)}");
    Console.WriteLine($"Min: {Math.Min(rndnum1, rndnum2)}");

}
Console.WriteLine($"Power of {num1}: {Math.Pow(num1, 2)}");

for (int i = 0; i < 4; i++)
{
    double rndnum3 = rnd.NextDouble() * (30 - 1) + 1;
    Console.WriteLine($"Random Number: {rndnum3}");
    Console.WriteLine($"Rounded: {Math.Round(rndnum3)}");
    Console.WriteLine($"Truncated: {Math.Truncate(rndnum3)}");
}