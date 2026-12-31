namespace PropertiesPOOStudent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //create new student
            Student student1 = new Student("Seema", 18, 90.5);

            //access and modify student properties

            Console.WriteLine($"Name: {student1.Name}, Age: {student1.Age}, Grade: {student1.Grade}");
            student1.Name = "Bob";
            student1.Age = 19;
            student1.Grade = 85.5;

            //display updated student information
            Console.WriteLine($"Name: {student1.Name}, Age: {student1.Age}, Grade: {student1.Grade}");
        }
    }
}
