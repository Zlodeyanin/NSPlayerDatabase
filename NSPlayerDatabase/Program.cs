using System;
using System.Collections.Generic;

namespace NSPlayerDatabase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Database database = new Database();
            database.Work();
        }
    }

    class Player
    {
        private static int s_ids;
        private string _name;
        private int _level;
        private bool _isBanned;

        public Player(string name, int level)
        {
            Id = ++s_ids;
            _name = name;
            _level = level;
            _isBanned = false;
        }

        public int Id { get; private set; }

        public void Ban()
        {
            _isBanned = true;
        }

        public void UnBan()
        {
            _isBanned = false;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{Id}) Игрок: {_name}, Уровень: {_level}, Статус бана: {_isBanned}");
        }
    }

    class Database
    {
        private Dictionary<int, Player> _players = new Dictionary<int, Player>();

        public void Work()
        {
            const string CommandAddNewPlayer = "1";
            const string CommandBanPlayer = "2";
            const string CommandUnBanPlayer = "3";
            const string CommandDeletePlayer = "4";
            const string CommandExit = "5";

            bool isWork = true;

            while (isWork)
            {
                ShowPlayers();
                Console.WriteLine($"Нажмите {CommandAddNewPlayer} ,чтобы добавить нового игрока в базу данных.");
                Console.WriteLine($"Нажмите {CommandBanPlayer} ,чтобы забанить игрока.");
                Console.WriteLine($"Нажмите {CommandUnBanPlayer} ,чтобы разбанить игрока.");
                Console.WriteLine($"Нажмите {CommandDeletePlayer} ,чтобы удалить игрока из базы данных.");
                Console.WriteLine($"Нажмите {CommandExit} ,чтобы завершить работу.");
                string userInput = Console.ReadLine();

                switch (userInput)
                {
                    case CommandAddNewPlayer:
                        AddPlayer();
                        break;

                    case CommandBanPlayer:
                        BanPlayer();
                        break;

                    case CommandUnBanPlayer:
                        UnBanPlayer();
                        break;

                    case CommandDeletePlayer:
                        RemovePlayer();
                        break;

                    case CommandExit:
                        isWork = false;
                        break;

                    default:
                        Console.WriteLine("Такой команды в меню нет. Попробуйте снова.");
                        break;
                }

                Console.ReadKey();
                Console.Clear();
            }
        }

        private void ShowPlayers()
        {
            foreach (Player player in _players.Values)
            {
                player.ShowInfo();
            }

            Console.WriteLine();
        }

        private void AddPlayer()
        {
            Console.WriteLine("Введите ник нового игрока:");
            string newPlayerName = Console.ReadLine();
            Console.WriteLine("Введите уровень нового игрока:");
            string newPlayerLevel = Console.ReadLine();

            if (int.TryParse(newPlayerLevel, out int playerLevel))
            {
                Player newPlayer = new Player(newPlayerName, playerLevel);
                _players.Add(newPlayer.Id, newPlayer);
                Console.WriteLine("Новый игрок успешно добавлен в базу данных.");
            }
            else
            {
                Console.WriteLine("Некорректный ввод. Попробуйте снова.");
            }
        }

        private void RemovePlayer()
        {
            Console.WriteLine("Введите ID игрока, которого хотите удалить из базы данных:");
            string userInput = Console.ReadLine();
            Player player = TryGetPlayer(userInput);

            if (player != null)
            {
                _players.Remove(player.Id);
                Console.WriteLine("Игрок успешно удалён из базы данных.");
            }
        }

        private void BanPlayer()
        {
            Console.WriteLine("Введите ID игрока, которого хотите забанить из базы данных:");
            string userInput = Console.ReadLine();
            Player player = TryGetPlayer(userInput);

            if (player != null)
            {
                player.Ban();
                Console.WriteLine("Игрок успешно забанен.");
            }
        }

        private void UnBanPlayer()
        {
            Console.WriteLine("Введите ID игрока, которого хотите разбанить из базы данных:");
            string userInput = Console.ReadLine();
            Player player = TryGetPlayer(userInput);

            if (player != null)
            {
                player.UnBan();
                Console.WriteLine("Игрок успешно разбанен.");
            }
        }

        private Player TryGetPlayer(string userInput)
        {
            if (int.TryParse(userInput, out int Id) && Id > 0)
            {
                if (_players.ContainsKey(Id))
                {
                    return _players[Id];
                }
                else
                {
                    Console.WriteLine($"Игрока с ID: {Id} нет в базе данных. Попробуйте снова.");
                }
            }
            else
            {
                Console.WriteLine("Некорректный ввод. Попробуйте снова.");
            }

            return null;
        }
    }
}