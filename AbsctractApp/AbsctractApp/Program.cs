namespace AbsctractApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //using abstracion to work with differente types of students
            Student undergradStudent = new UndergraduateStudent {Name = "shana bat", Age=20, Major="Computer Science"};

            Student gradStudent = new GraduateStudent {Name="Ritu verma",Age=25,ResearchArea="Artificial Intelligence" };

            //common inerface for displaying student informaion

            undergradStudent.WelcomeMessage();
            undergradStudent.DisplayInformation();
            Console.WriteLine("\n--------------------");
            gradStudent.DisplayInformation();
        }
    }
}
