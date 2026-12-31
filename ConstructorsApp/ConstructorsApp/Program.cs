namespace ConstructorsApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //crate a student object using the parameterized constructor
            Student student1 = new Student("abc", 18, 93.8);

            //create a student object using a default constructor
            Student student2 = new Student();

            //display student information
            Console.WriteLine("Student2 information");
            Console.WriteLine($"Name: {student1.Name}");
            Console.WriteLine($"Age: {student1.Age}");
            Console.WriteLine($"Grade: {student1.Grade}");

            //display student information
            Console.WriteLine("Student1 information");
            Console.WriteLine($"Name: {student2.Name}");
            Console.WriteLine($"Age: {student2.Age}");
            Console.WriteLine($"Grade: {student2.Grade}");

            //instance using a special method calling the private construct
            Subject subject1 = Subject.CreateSubject("Ramona");

            //staic constructor is called only once even if there are multiples instances
            Teacher teacher1 = new Teacher();
            Console.WriteLine("Teacher1 - Created");

            Teacher teacher2 = new Teacher();
            Console.WriteLine("Teacher2 - Created");

            //copy info using copy constructor
            Student student3 = new Student(student1);

            //display student information
            Console.WriteLine("Student3 information");
            Console.WriteLine($"Name: {student3.Name}");
            Console.WriteLine($"Age: {student3.Age}");
            Console.WriteLine($"Grade: {student3.Grade}");

            Console.ReadKey();

        }
    }
}
