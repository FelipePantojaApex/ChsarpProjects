using System;
using System.Collections.Generic;
using System.Text;

namespace ConstructorsApp
{
    internal class Subject
    {
        public string Name { get; private set; }
        public string Description { get; private set; }//private set only can be writable within the class

        private Subject(string name)
        {
            Name = name;
            Description = name;
        }

        public static Subject CreateSubject(string name)
        {
            return new Subject(name);
        }
    }
}
