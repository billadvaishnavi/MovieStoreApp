using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;

namespace MovieStoreApp
{
    public class MovieManager
    {
        private List<Movie> movies = new List<Movie>();     //list to store movies
        private const int MaxMovies = 5;

        public void AddMovie()      //add new movie
        {
            if (movies.Count >= MaxMovies)
            {
                Console.WriteLine("Movie store is full. Maximum 5 movies allowed.");
                return;
            }

            Console.Write("Enter Movie ID: ");
            int id = Convert.ToInt32(Console.ReadLine());
            foreach (Movie movie in movies)
            {
                if (movie.Id == id)
                {
                    Console.WriteLine("Movie with this ID already exists.");
                    return;
                }
            }
            Console.Write("Enter Movie Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Year Of Release: ");
            int year = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Genre: ");
            string genre = Console.ReadLine();            
            Movie newMovie = new Movie(id, name, year, genre);  //create movie object and add to list
            movies.Add(newMovie);
            Console.WriteLine("Movie added successfully.");
        }

        public void DisplayAllMovies()  //display all movies
        {
            if (movies.Count == 0)
            {
                Console.WriteLine("No movies available.");
                return;
            }
            Console.WriteLine("\n--- All Movies ---");
            foreach (Movie movie in movies)
            {
                Console.WriteLine("ID: " + movie.Id);
                Console.WriteLine("Name: " + movie.Name);
                Console.WriteLine("Year Of Release: " + movie.YearOfRelease);
                Console.WriteLine("Genre: " + movie.Genre);
                Console.WriteLine("------------------------");
            }
        }   
        public void FindMovieById()  //find movie by ID
        {
            if (movies.Count == 0)
            {
                Console.WriteLine("No movies available.");
                return;
            }
            Console.Write("Enter Movie ID to search: ");
            int id = Convert.ToInt32(Console.ReadLine());

            foreach (Movie movie in movies)
            {
                if (movie.Id == id)
                {
                    Console.WriteLine("\nMovie Found:");
                    Console.WriteLine("ID: " + movie.Id);
                    Console.WriteLine("Name: " + movie.Name);
                    Console.WriteLine("Year Of Release: " + movie.YearOfRelease);
                    Console.WriteLine("Genre: " + movie.Genre);
                    return;
                }
            }

            Console.WriteLine("Movie not found.");
        }        
        public void RemoveMovieById()   //remove movie by ID
        {
            if (movies.Count == 0)
            {
                Console.WriteLine("No movies available.");
                return;
            }
            Console.Write("Enter Movie ID to remove: ");
            int id = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < movies.Count; i++)
            {
                if (movies[i].Id == id)
                {
                    movies.RemoveAt(i);
                    Console.WriteLine("Movie removed successfully.");
                    return;
                }
            }
            Console.WriteLine("Movie not found.");
        }    
        public void ClearAllMovies()    //clear all movies
        {
            if (movies.Count == 0)
            {
                Console.WriteLine("Movie store is already empty.");
                return;
            }
            movies.Clear();
            Console.WriteLine("All movies cleared successfully.");
        }
    }
}