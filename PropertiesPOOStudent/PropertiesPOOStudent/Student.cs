using System;
using System.Collections.Generic;
using System.Text;

namespace PropertiesPOOStudent
{
    internal class Student
    {
        //properties with backing fields
        private string name;
        private int age;
        private double grade;


        /*
        auto-implemented property for student's bane
        public string Name{ get; set; }
        
        required properties
        public required string Name { get; set; }

        read-only property
        public string Name
        {
            get { return name; }
        }

        Write-only property
        public int Age
        {
            set{ age=value; }
        }
         
         */

        //Propoerty for student's Name 
        public string Name
        {
            //expression body definition
            get => name; //return the value of name

            //set a new value for name
            set => name = !string.IsNullOrEmpty(value) ? value : name;//verify if the value is not null or empty before assign it 

        }

        //Propoerty for student's Age 
        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        //Propoerty for student's Grade 
        public double Grade
        {
            get { return grade; }
            set
            {
                if (value >= 0 && value <= 100)//verify if value is greater of equals to 0 && less or equlas to 100 before assign it to Grade
                {
                    grade = value;
                }
            }
        }

        public Student(string name, int age, double grade)
        {
            Name = name;
            Age = age;
            Grade = grade;
        }
    }

}
