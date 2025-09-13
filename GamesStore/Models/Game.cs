using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesStore.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Platforms { get; set; }

        public Game() { }

        public Game(string name, DateTime date, string platforms)
        {
            Name = name;
            ReleaseDate = date;
            Platforms = platforms;
        }

        public override string ToString()
        {
            return $@"Id: {Id} Name: {Name} Release Date: {ReleaseDate.Date} Platforms: {Platforms}";
        }
    }
}
