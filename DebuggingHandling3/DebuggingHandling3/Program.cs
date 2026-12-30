/*  
This code instantiates a value and then calls the ChangeValue method
to update the value. The code then prints the updated value to the console.
*/
int x = 5;
x = ChangeValue(x);
Console.WriteLine(x);


//X doesn't chanve in ths section, using debug tool to notice the error, updated code to fix the error
int ChangeValue(int value)
{
    value = 10;
    return value;
}
