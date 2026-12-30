double total = 0;
double minimunSpend = 30.00;

double[] items = { 15.97, 3.50, 12.25, 22.99, 10.98 };
double[] discounts = { 0.30, 0.00, 0.10, 0.20, 0.50 };


for(int i = 0; i < items.Length; i++)
{
    total += GetDiscountedPrice(i);
}

//? operator works as if in the same expression, if the expression works return 5.00 if not 0.00
total -= TotalMeetsMinimum() ? 5.00 : 0.00;
Console.WriteLine($"Total: ${FormatDecimal(total)}");

double GetDiscountedPrice(int itemIndex)
{
    //calculate the discounted price of the item
    //can return variables or an entire expression
    return items[itemIndex] * (1 - discounts[itemIndex]);
}

bool TotalMeetsMinimum()
{
    //check if the total meets the minimum
    return total >= minimunSpend;
}

string FormatDecimal(double input)
{
    //format the double so only 2 decimal placers are displayed
    return input.ToString().Substring(0, 5);
}

/***************************************************************************************/


double usd = 23.73;
int vnd = UsdToVnd(usd);

Console.WriteLine($"${usd} USD = ${vnd} VND");
Console.WriteLine($"${vnd} VND = ${VndToUsd(vnd)} USD");

int UsdToVnd(double usd)
{
    int rate = 23500;
    return (int) (rate * usd);
}

double VndToUsd(int vnd)
{
    double rate = 23500;
    return vnd / rate;
}

/***************************************************************************************/

string input = "there are snakes at the zoo";

Console.WriteLine(input);
Console.WriteLine(ReverseSentence(input));

string ReverseWord(string word)
{
    string result = "";
    for(int i = word.Length -1; i >= 0; i--)
    {
        result += word[i];
    }
    return result;
}

string ReverseSentence(string input)
{
    string result = "";
    string[] words = input.Split(" ");
    
    foreach(string word in words)
    {
        //casting a method insde another method as long the data types match
        result += ReverseWord(word) + " ";
    }
    return result.Trim();
}


/***************************************************************************************/

string[] words = { "racecar", "talented", "defied", "tent", "tenet" };

Console.WriteLine("It is a palindrome?");

foreach(string word in words)
{
    Console.WriteLine($"{word}: {IsPalindrome(word)}");
}

bool IsPalindrome(string word)
{
    //we use start and end as pinpoint on the word we compare
    int start = 0;
    //length to determine the max characters in the current string of each word
    int end = word.Length - 1;

    while (start < end)
    {
        if (word[start] != word[end])
        {
            return false;
        }
        start++;
        end --;
    }
    return true;
}


/***************************************************************************************/
int target = 30;
int[] coins = new int[] { 5, 5, 50, 25, 25, 10, 5 };
int[,] result = TwoCoins(coins, target);

if (result.Length == 0)
{
    Console.WriteLine("No two coins make change");
}
else
{
    Console.WriteLine("Change found at positions");
    //GetLength return an specific position in the Array
    for(int i = 0; i < result.GetLength(0); i++)
    {
        if (result[i, 0] == -1)
        {
            break;
        }
        Console.WriteLine($"{result[i, 0]},{result[i, 1]}");
    }
}

//method that return an array and receive an array and an int
//added "," to the array to convert into a 2 dimension array
int[,] TwoCoins(int[] coins, int target)
{   
    //2d array created, to change {-1,-1} for the new matched coins
    int[,] result = { { -1, -1 }, { -1, -1 }, { -1, -1 }, { -1, -1 }, { -1, -1 } };
    int count = 0;

    //curr is used as 1st value and advance in the array
    for (int curr = 0; curr < coins.Length; curr++) 
    {
        //next is used as 2d value and advance in the array
        for(int next=curr+1;next<coins.Length; next++) 
        {
            //if both values added reach the target, the method return an array with both values
            if (coins[curr] + coins[next] == target)
            {
                //position returned is based on initial index 0
                //now return a 2dimensional array
                result[count, 0] = curr;
                result[count, 1] = next;
                count ++;
            }
            //prevent an index out of bounds error
            if(count == result.GetLength(0))
            {
                return result;
            }
        }
    }
    //if no matches are found
    return (count == 0) ? new int[0, 0] : result;
}