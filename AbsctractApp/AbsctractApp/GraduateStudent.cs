using System;
using System.Collections.Generic;
using System.Text;

namespace AbsctractApp
{
     class GraduateStudent:Student
    {
        public string ResearchArea {  get; set; }

        public override void DisplayInformation()
        {
            Console.WriteLine($"Graduate Student\nName: {Name}\nAge: {Age}\nResearch Area: {ResearchArea}");
        }
    }
}
