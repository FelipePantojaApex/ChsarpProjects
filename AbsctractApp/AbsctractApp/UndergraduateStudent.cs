using System;
using System.Collections.Generic;
using System.Text;

namespace AbsctractApp
{
    internal class UndergraduateStudent:Student
    {
        public string Major { get; set; }

        public override void DisplayInformation()
        {
            Console.WriteLine($"Undergraduate Student \nName: {Name}\nAge: {Age}\nMajor: {Major}");
        }
    }
}
