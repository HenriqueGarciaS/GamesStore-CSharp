using GamesStore.Models;
using System.Xml.Linq;

namespace GamesStore
{
    internal class Program
    {
        public static int IdGame = 1;
        public static int IdPublisher = 1;

        static void Main(string[] args)
        {
            Console.WriteLine("Hello Welcome to the GameStore");
            List<Game> games = new List<Game>();
            List<Publisher> publishers = new List<Publisher>();
            ShowMenu(games, publishers);
        }


        public static void ShowMenu(List<Game> games, List<Publisher> publishers)
        {
            while (true)
            {
                ShowOptions();
                try
                {
                    int option = Int32.Parse(Console.ReadLine());
                    switch (option)
                    {
                        case 1:
                            AddGameToList(games);
                            break;
                        case 2:
                            ShowGameByName(games);
                            break;
                        case 3:
                            ShowAllGames(games);
                            break;
                        case 4:
                            AddPublisherToList(publishers);
                            break;
                        case 5:
                            ShowPublisherByName(publishers);
                            break;
                        case 6:
                            AddGameToPublisher(publishers, games);
                            break;
                        case 7:
                            ShowAllGamesOfPublisher(publishers);
                            break;
                            
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Invalid option!");
                }
            }
        }

        public static void ShowOptions()
        {
            Console.WriteLine("Pick one of the options below:");
            Console.WriteLine("1. Register Game");
            Console.WriteLine("2. Show Game by name");
            Console.WriteLine("3. Show All Games");
            Console.WriteLine("4. Register Publisher");
            Console.WriteLine("5. Show Publisher by Name");
            Console.WriteLine("6. Link Game to Publisher");
            Console.WriteLine("7. Show all games of a Publisher");
        }

        public static bool AddGameToList(List<Game> games) {
            Console.WriteLine("Enter a name for the game");
            string name = Console.ReadLine();
            Console.WriteLine("Enter a release Date");
            DateTime date = DateTime.Parse(Console.ReadLine());
            Console.WriteLine("Enter the platforms of the game");
                            string platforms = Console.ReadLine();
            Game game = new Game(name, date, platforms);
            game.Id = IdGame;
            IdGame++;
            games.Add(game);
            return true;
        }

        public static bool AddPublisherToList(List<Publisher> publishers)
        {
            Console.WriteLine("Enter a name for the publisher");
            string name = Console.ReadLine();
            Publisher publisher = new Publisher(name);
            publisher.Id = IdPublisher;
            IdPublisher++;
            publishers.Add(publisher);
            return true;
        }

        public static void ShowPublisherByName(List<Publisher> publishers)
        {
            Console.WriteLine("Enter a Name:");
            string name = Console.ReadLine();
            Console.WriteLine(publishers.Find(x => x.Name == name).ToString());
        }

        public static void ShowGameByName(List<Game> games) {
            Console.WriteLine("Enter a Name:");
            string name = Console.ReadLine();
            Console.WriteLine(games.Find(x => x.Name == name).ToString());
        }

        public static void ShowAllGames(List<Game> games) {
            foreach (var item in games)
                Console.WriteLine(item.ToString());
            
        }

        public static void AddGameToPublisher(List<Publisher> publishers, List<Game> games)
        {
            Console.WriteLine("Enter a game Name:");
            string name = Console.ReadLine();
            Game game = games.Find(x => x.Name == name);
            Console.WriteLine("Enter a publisher Name:");
            name = Console.ReadLine();
            Publisher publisher = publishers.Find(x => x.Name == name);
            publisher.Games.Add(game);
        }

        public static void ShowAllGamesOfPublisher(List<Publisher> publishers)
        {
            Console.WriteLine("Enter a publisher Name:");
            string name = Console.ReadLine();
            Publisher publisher = publishers.Find(x => x.Name == name);
            foreach (var item in publisher.Games)
            {
                Console.WriteLine(item.ToString());
            }

        }
    }
}
