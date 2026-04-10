using System;
namespace MovieStoreApp
{
    class Program
    {
        static void Main(string[] args)
        {
            MovieManager manager = new MovieManager();
            int choice;
            do
            {
                Console.WriteLine("\nWelcome to movie store developed by VaishnaviBillad");
                Console.WriteLine("1. Add new Movie");
                Console.WriteLine("2. Display All Movies");
                Console.WriteLine("3. Find Movie by ID");
                Console.WriteLine("4. Remove Movie by ID");
                Console.WriteLine("5. Clear All Movies");
                Console.WriteLine("6. Exit");
                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        manager.AddMovie();
                        break;
                    case 2:
                        manager.DisplayAllMovies();
                        break;
                    case 3:
                        manager.FindMovieById();
                        break;
                    case 4:
                        manager.RemoveMovieById();
                        break;
                    case 5:
                        manager.ClearAllMovies();
                        break;
                    case 6:
                        Console.WriteLine("Thank you for using MovieStoreApp!!.");
                        break;
                    default:
                        Console.WriteLine("Invalid choice..!");
                        break;
                }
            } while (choice != 6);
        }
    }
}