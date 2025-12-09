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
        private static int _ids;
        private string _name;
        private int _level;
        private bool _ifBanned;

        public Player(string name, int level)
        {
            Id = ++ _ids;
            _name = name;
            _level = level;
            _ifBanned = false;
        }

        public int Id { get; private set; }

        public void ChangeStatus()
        {
            if(_ifBanned == false)
                _ifBanned = true;
            else
                _ifBanned = false;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{Id}) Игрок: {_name}, Уровень: {_level}, Статус бана: {_ifBanned}");
        }
    }

    class Database
    {
        private Dictionary<int, Player> _players = new Dictionary<int, Player>();

        public void Work()
        {
            const string CommandAddNewPlayer = "1";
            const string CommandBanPlayer = "2";
            const string CommandDeletePlayer = "3";
            const string CommandExit = "4";


            bool isWork = true;

            while (isWork)
            {
                ShowPlayers();
                Console.WriteLine($"Нажмите {CommandAddNewPlayer} ,чтобы добавить нового игрока в базу данных.");
                Console.WriteLine($"Нажмите {CommandBanPlayer} ,чтобы забанить/разбанить игрока.");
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

            if (int.TryParse(userInput, out int Id) && Id > 0)
            {
                if (_players.ContainsKey(Id))
                {
                    _players.Remove(Id);
                    Console.WriteLine("Игрок успешно удалён из базы данных.");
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
        }

        private void BanPlayer()
        {
            Console.WriteLine("Введите ID игрока, которого хотите забанить/разбанить из базы данных:");
            string userInput = Console.ReadLine();

            if (int.TryParse(userInput, out int Id) && Id > 0)
            {
                if (_players.ContainsKey(Id))
                {
                    _players.TryGetValue(Id, out Player player);
                    player.ChangeStatus();
                    Console.WriteLine("Статус игрока успешно изменён.");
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
        }
    }
}