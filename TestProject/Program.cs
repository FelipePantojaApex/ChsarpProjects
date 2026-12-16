using System.Numerics;

Console.WriteLine("Signed Integral Types");

Console.WriteLine($"sbyte : {sbyte.MinValue} to {sbyte.MaxValue}");
Console.WriteLine($"short : {short.MinValue} to {short.MaxValue}");
Console.WriteLine($"int : {int.MinValue} to {int.MaxValue}");
Console.WriteLine($"long : {long.MinValue} to {long.MaxValue}");

Console.WriteLine("");

Console.WriteLine("Unsigned Integral Types");
Console.WriteLine($"byte : {byte.MinValue} to {byte.MaxValue}");
Console.WriteLine($"ushort : {ushort.MinValue} to {ushort.MaxValue}");
Console.WriteLine($"uint : {uint.MinValue} to {uint.MaxValue}");
Console.WriteLine($"ulong : {ulong.MinValue} to {ulong.MaxValue}");

Console.WriteLine("");
Console.WriteLine("Floating Point Types");
Console.WriteLine($"float : {float.MinValue} to {float.MaxValue}");
Console.WriteLine($"double : {double.MinValue} to {double.MaxValue}");
Console.WriteLine($"decimal : {decimal.MinValue} to {decimal.MaxValue}");

Console.WriteLine("");
int[] data = new int[3];
string shortenedString = "Hello World";
Console.WriteLine(shortenedString);

Console.WriteLine("");
int val_A = 2;
int val_B = val_A;
val_B = 5;

Console.WriteLine("--Value Types--");
Console.WriteLine($"val_A: {val_A}");
Console.WriteLine($"val_B: {val_B}");

Console.WriteLine("");
int[] ref_A = new int[1];
ref_A[0] = 2;
int[] ref_B = ref_A;
ref_B[0] = 5;

Console.WriteLine("--Reference Types--");
Console.WriteLine($"ref_A[0]: {ref_A[0]}");
Console.WriteLine($"ref_B[0]: {ref_B[0]}");

Console.WriteLine("");
int first = 2;
string second = "4";
int result = first + int.Parse(second);
Console.WriteLine(result);


Console.WriteLine("");
int myInt = 3;
Console.WriteLine($"int: {myInt}");

decimal myDecimal = myInt;
Console.WriteLine($"decimal: {myDecimal}");

Console.WriteLine("");
decimal myDecimal2 = 3.14m;
Console.WriteLine($"decimal: {myDecimal2}");

int myInt2 = (int)myDecimal2;
Console.WriteLine($"int: {myInt2}");

Console.WriteLine("");
decimal myDecimal3 = 1.2345678m;
float myFloat = (float)myDecimal3;

Console.WriteLine($"decimal: {myDecimal3}");
Console.WriteLine($"float: {myFloat}");

Console.WriteLine("");
int value = (int)1.5m; // casting truncates
Console.WriteLine(value);

int value2 = Convert.ToInt32(1.5f); // converting rounds up
Console.WriteLine(value2);

Console.WriteLine("");
string value3 = "bad"; //before: 102
int result2 = 0;
if(int.TryParse(value3, out result2))
{
    Console.WriteLine($"Measurement: {result2}");
}
else
{
    Console.WriteLine("unable to parse measurement");
}

if (result > 0)
Console.WriteLine($"Measurement (w/offset): {50 + result}");
