string[,] corporate =
{
    {"Robert", "Bavin"}, {"Simon", "Bright"},
    {"Kim", "Sinclair"}, {"Aashrita", "Kamath"},
    {"Sarah", "Delucchi"}, {"Sinan", "Ali"}
};

string[,] external =
{
    {"vinnie", "Ashton"}, {"Cody", "Dysart"},
    {"Shay", "Lawrence"}, {"Daren", "Valdes"},
};

string externalDomain = "@hayworth.com";

for (int i=0; i < corporate.GetLength(0); i++)
{
    AssignEmail(first: corporate[i,0], last: corporate[i,1]);
}

for (int i=0; i<external.GetLength(0); i++)
{
    AssignEmail(first: external[i, 0], last: external[i, 1]);
}

//sent 1st name and last nam of the array, use coporate domain as default
void AssignEmail(string first, string last,string domain="@contoso.com")
{
    //select the first two letters on 1st name and add last example juan pantoja = jupantoja
    string email = first.Substring(0, 2) + last;
    email = email.ToLower();
    Console.WriteLine($"{email}{domain}");
}