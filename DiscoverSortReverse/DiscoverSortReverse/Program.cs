string[] pallets = ["B14", "A11", "B12", "A13"];

Console.WriteLine("Sorted..");
Array.Sort(pallets);

foreach (var pallet in pallets)
{
    Console.WriteLine($"--{pallet}");
}

Console.WriteLine("");
Console.WriteLine("Reverse Sorted..");
Array.Reverse(pallets);
foreach(var pallet in pallets)
{
    Console.WriteLine($"--{pallet}");
}

Console.WriteLine("");
//Console.WriteLine($"Before: {pallets[0]}");
Array.Clear(pallets, 0, 2);
//Console.WriteLine($"After: {pallets[0]}");
Console.WriteLine($"Clearing 2... count: {pallets.Length}");
foreach (var pallet in pallets)
{
    Console.WriteLine($"--{pallet}");
}

if (pallets[0] != null)
{
    Console.WriteLine($"After: {pallets[0].ToLower()}");
}

Console.WriteLine("");
Array.Resize(ref pallets, 6);
Console.WriteLine($"Resizing to 6... count: {pallets.Length}");

pallets[4] = "C01";
pallets[5] = "C02";

foreach(var value in pallets)
{
    Console.WriteLine($"--{value}");
}

Console.WriteLine("");
Array.Resize(ref pallets,3);
Console.WriteLine($"Resizing to 3... count: {pallets.Length}");
foreach(var value in pallets)
{
    Console.WriteLine($"--{pallets}");
}

Console.WriteLine("");

string value2 = "abc123";
char[] value2Array = value2.ToCharArray();
Array.Reverse(value2Array);
//string reversedValue2 = new string(value2Array);
string result = String.Join(",", value2Array);
Console.WriteLine(result);

Console.WriteLine("");
string[] items = result.Split(',');
foreach(var item in items)
{
    Console.WriteLine(item);
}

Console.WriteLine("");
string pangram = "The quick brown fox jumps over the lazy dog";
string[] message = pangram.Split(' ');
string[] newMessage = new string[message.Length];
for(int i = 0; i < message.Length; i++)
{
    char[] letters = message[i].ToCharArray();
    Array.Reverse(letters);
    newMessage[i] = new string(letters);
}

string result2 = string.Join(" ", newMessage);
Console.WriteLine(result2);