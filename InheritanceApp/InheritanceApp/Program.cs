namespace InheritanceApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * creating an instance wihtout inheritance a constructor
            FictionBook fb = new FictionBook();
            fb.Title = "abc";
            fb.Author = "Sahana Bhat";
            fb.Price = 100;
            fb.Genre = "science";
            fb.DisplayInfo();

            */

            //creating an instance of the child class (FictionBook)
            FictionBook fictionBook = new FictionBook("xyz", "Sahana", 100, "Classic", "DescriptionDescriptionDescriptin");
            fictionBook.DisplayInfo();
            fictionBook.PrintDescription();
        }
    }
}
