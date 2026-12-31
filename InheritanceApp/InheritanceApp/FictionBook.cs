using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace InheritanceApp
{
    internal class FictionBook:Book // ":"  is used for inheritance
    {
        public string Genre { get; set; }

        public FictionBook(string title, string author, double price, string genre, string description)
            :base(title, author, price,description)//inheritance of the constructor from Book class
                {
                    Genre = genre;
                }

        public override void DisplayInfo()//method override from parent class so it can be used with info in child class
        {
            base.DisplayInfo();//call the info from parent class 
            Console.WriteLine($"Genre: {Genre}");
        }

        public override void PrintDescription()
        {
            Console.WriteLine($"FictionalBook Description: {Description}");
        }
    }
}
