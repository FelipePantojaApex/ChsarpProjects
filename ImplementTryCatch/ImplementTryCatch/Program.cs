//excepction divide by zero is made, need to fix with try and catch

using System.Runtime.InteropServices;

try
{
    Process1();
}
catch
{
    Console.WriteLine("An exception has been caught");
}

Console.WriteLine("Exit program");


static void Process1()
{
    try
    {
        WriteMessage();
    }
    //Use Exception to catch any exception or use an specific one
    catch (DivideByZeroException ex)
    {
        Console.WriteLine($"Exception caught in Process1: {ex.Message}");
    }
}
static void WriteMessage()
{
    double float1 = 3000.0;
    double float2 = 0.0;
    int number1 = 3000;
    int number2 = 0;
    byte smallNumber;

    try
    {
        Console.WriteLine(float1 / float2);
        Console.WriteLine(number1 / number2);
    }
    catch(DivideByZeroException ex)
    {
        Console.WriteLine($"Exception caught in Process1: {ex.Message}");
    }
    
    //checked is used to try a conversion only if the source value is withing the range of the destination type
    checked
    {
        try
        {
            smallNumber = (byte)number1;
        }
        catch(OverflowException ex)
        {
            Console.WriteLine($"Exception caught in Process1: {ex.Message}");
        }
    }
}

/**************************************************************************************/

//inputValues is used to store numeric values entered by a user
string[] inputValues = new string[] { "three", "99999999999999", "0", "2" };

foreach(string inputValue in inputValues)
{
    int numValue = 0;
    try
    {
        numValue = int.Parse(inputValue);
    }
    catch (FormatException ex)
    {
        Console.WriteLine("Invalid readResult. Please enter a valid number");
    }
    catch (OverflowException ex)
    {
        Console.WriteLine("The number you entered is too large or too small");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}