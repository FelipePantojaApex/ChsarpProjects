string[] values = { "12.3", "45", "ABC", "11", "DEF"};
double result = 0;
string message = "";

foreach (var value in values)
{
    if (double.TryParse(value, out double number))
    {
        result = result + number;
    }
    else
    {
        message = message + value;
    }
}
Console.WriteLine(result);
Console.WriteLine(message);


var newlist = values.ToList();
var mymap = new Dictionary<int, string>();
mymap.Add(2, "Two");
mymap.Add(3, "Three");
mymap.Add(4, "Four");
mymap.Add(5, "Five");
mymap.Add(6, "Six");
mymap.Add(7, "Seven");

Console.WriteLine($"Valor del mapa posicion: {mymap[5]}");


var mymap2 = mymap.Where(x => x.Key > 3).Where(x => x.Value.Contains("e")).ToDictionary();
foreach(var values3 in mymap2)
{
    Console.WriteLine(values3.Value);
}
Console.WriteLine(mymap2.Count());


mymap.Select(x => x.Value).ToList().ForEach(x => Console.WriteLine(x));