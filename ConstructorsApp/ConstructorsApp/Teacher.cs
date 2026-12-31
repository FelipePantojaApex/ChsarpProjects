using System;
using System.Collections.Generic;
using System.Text;

namespace ConstructorsApp
{
    internal class Teacher
    {
        //static field
        private static int totalTeachers;

        //properties
        public string Name { get; set; }
        public int Age { get; set; }

        //static constructor is used to perfrom a particular action that need to be performe only once
        static Teacher()
        {
            Console.WriteLine("Static constructor called for Teacher");
            totalTeachers = 0;
        }
    }
}
