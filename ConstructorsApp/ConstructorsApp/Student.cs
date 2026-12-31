using System;
using System.Collections.Generic;
using System.Text;

namespace ConstructorsApp
{
    internal class Student
    {
        //auto-implemented properties
        public string Name { get; set; }//default value null
        public int Age { get; set; }//default value 0
        public double Grade { get; set; }//default value 0.0

        //default constructor
        public Student()
                {
                    
                }
        
        //parameterized constructor, it accepts parameters when an object is instantiated
        public Student(string name, int age, double grade)
                {
                    Name = name;
                    Age = age;
                    Grade = grade;
                }

        //copy constructor
        public Student(Student student)
        {
            Name=student.Name;
            Age=student.Age;
            Grade=student.Grade;
        }
    }
}
