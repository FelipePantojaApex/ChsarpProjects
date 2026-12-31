namespace PolymorphismApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student() { Age = 20, Name = "Seema" };

            //call the overload methods
            student1.DisplayInformation(); //calls the first method
            student1.DisplayInformation("student information"); //calls the second method
            student1.DisplayInformation("student information", 85); //calls the third method
        }
    }
}
