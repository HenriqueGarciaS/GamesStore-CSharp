using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesStore.Models
{
    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Game> Games { get; set; } = new List<Game>();

        public Publisher() { }

        public Publisher(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            string ret = "Id: " + Id + "\n" + "Name: " + Name + "\n";
            foreach (Game game in Games) 
                ret += game.ToString() + "\n";
             return ret;
        }

    }
}
