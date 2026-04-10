using System;
using System.Collections.Generic;
using System.Text;

namespace MovieStoreApp
{
    public class Movie
    {   //properties
        public int Id { get; set; }
        public string Name { get; set; }
        public int YearOfRelease { get; set; }
        public string Genre { get; set; }

        //constructor
        public Movie(int id, string name, int yearOfRelease, string genre)
        {
            Id = id;
            Name = name;
            YearOfRelease = yearOfRelease;
            Genre = genre;
        }
    }
}
