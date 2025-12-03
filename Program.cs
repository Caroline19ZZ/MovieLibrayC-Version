using System;

namespace IFN664_Group1
{
    class Program
    {
        static void Main(string[] args)
        {
            MovieCollection movies = new MovieCollection();
            MemberCollection members = new MemberCollection();

            while (true)
            {
                Console.WriteLine("===== Main Menu =====");
                Console.WriteLine("1. Staff login");
                Console.WriteLine("2. Member login");
                Console.WriteLine("9. Run BorrowCount experiment");
                Console.WriteLine("0. Exit");
                Console.Write("Select option: ");
                string option = Console.ReadLine();
                Console.WriteLine("--------------------------------");

                if (option == "9")
                {
                    RunBorrowCountTest();
                }
                else if (option == "0")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }
                else if (option == "1")
                {
                    Console.Write("Enter username: ");
                    string username = Console.ReadLine();
                    if (username.ToLower() == "staff")
                    {
                        Console.Write("Enter password: ");
                        string password = ReadPassword();
                        if (password == "today123")
                        {
                            Console.WriteLine("Welcome, staff!");
                            StaffMenu.Start(movies, members);
                        }
                        else Console.WriteLine("Invalid password.");
                    }
                    else Console.WriteLine("Invalid staff username.");
                }
                else if (option == "2")
                {
                    Console.Write("Enter last name: ");
                    string last = Console.ReadLine();
                    Console.Write("Enter first name: ");
                    string first = Console.ReadLine();
                    string username = (last + " " + first).ToLower();

                    Console.Write("Enter password: ");
                    string password = ReadPassword();

                    Member member = members.Find(username);
                    if (member != null && member.Password == password)
                    {
                        Console.WriteLine($"Welcome, {first}!");
                        MemberMenu.Start(movies, members, member);
                    }
                    else Console.WriteLine("Login failed: user not found or incorrect password.");
                }
                else
                {
                    Console.WriteLine("Invalid option.");
                }

                Console.WriteLine("--------------------------------");
            }
        }

        private static string ReadPassword()
        {
            string pass = "";
            ConsoleKey key;
            do
            {
                var keyInfo = Console.ReadKey(true);
                key = keyInfo.Key;

                if (key == ConsoleKey.Backspace && pass.Length > 0)
                {
                    pass = pass.Substring(0, pass.Length - 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(keyInfo.KeyChar))
                {
                    pass += keyInfo.KeyChar;
                    Console.Write("*");
                }
            } while (key != ConsoleKey.Enter);
            Console.WriteLine();
            return pass;
        }

        public static void RunBorrowCountTest()
        {
            int trials = 1000;
            Random rand = new Random();

            for (int size = 50; size <= 1000; size += 50)
            {
                int totalCount = 0;

                for (int trial = 0; trial < trials; trial++)
                {
                    MovieCollection testMovies = new MovieCollection();
                    for (int i = 0; i < size; i++)
                    {
                        Movie movie = new Movie("Movie" + i, "action", "PG", 120);
                        movie.BorrowedCount = rand.Next(0, 1000);
                        testMovies.Add(movie);
                    }

                    Movie[] movies = testMovies.GetAll();
                    MemberMenuHelper.HeapSortByBorrowedCount(movies);
                    totalCount += MemberMenuHelper.count;
                }

                int avgCount = totalCount / trials;
                Console.WriteLine($"Size: {size}, Average Count: {avgCount} basic ops (over {trials} trials)");
            }

            Console.WriteLine("Press anything to return to the main menu...");
            Console.ReadKey();
        }
    }
}