using System;
using System.Collections.Generic;
using System.Text;

namespace AbsctractApp
{
    abstract class Student
    {
        public string Name { get; set; }
        public int Age {  get; set; }

        //Abstract method for displaying student information
        public abstract void DisplayInformation();

        //non-abstract method
        public void WelcomeMessage()
        {
            Console.WriteLine("Welcome to student management system");
        }
    }
}
