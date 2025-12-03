using System;
namespace IFN664_Group1
{
    public static class StaffMenu
    {
        public static void Start(MovieCollection movies, MemberCollection members)
        {
            while (true)
            {
                Console.WriteLine("\n===== Staff Menu =====");
                Console.WriteLine("1. Add DVDs to system");
                Console.WriteLine("2. Remove DVDs from system");
                Console.WriteLine("3. Register a new member");
                Console.WriteLine("4. Remove a registered member");
                Console.WriteLine("5. Find member contact number");
                Console.WriteLine("6. Find who is borrowing a movie");
                Console.WriteLine("0. Return to main menu");
                Console.Write("Select option: ");

                string option = Console.ReadLine();
                Console.WriteLine("--------------------------------");

                if (option == "0") break;

                switch (option)
                {
                    case "1":
                        Console.Write("Enter movie title: ");
                        string title = Console.ReadLine();
                        var movie = movies.Find(title);
                        if (movie != null)
                        {
                            movie.TotalCopies++;
                            movie.AvailableCopies++;
                            Console.WriteLine("Existing movie found. One more copy added.");
                        }
                        else
                        {
                            string[] genreOptions = { "drama", "adventure", "family", "action", "sci-fi", "comedy", "animated", "thriller", "other" };
                            Console.WriteLine("Select genre:");
                            for (int i = 0; i < genreOptions.Length; i++)
                                Console.WriteLine($"{i + 1}. {genreOptions[i]}");

                            int genreChoice;
                            while (!int.TryParse(Console.ReadLine(), out genreChoice) || genreChoice < 1 || genreChoice > genreOptions.Length)
                                Console.Write("Invalid choice. Enter number again: ");
                            string genre = genreOptions[genreChoice - 1];

                            string[] ratings = { "G", "PG", "M15+", "MA15+" };
                            Console.WriteLine("Select classification:");
                            for (int i = 0; i < ratings.Length; i++)
                                Console.WriteLine($"{i + 1}. {ratings[i]}");

                            int classChoice;
                            while (!int.TryParse(Console.ReadLine(), out classChoice) || classChoice < 1 || classChoice > ratings.Length)
                                Console.Write("Invalid choice. Enter number again: ");
                            string classif = ratings[classChoice - 1];

                            Console.Write("Enter duration in minutes: ");
                            int duration;
                            while (!int.TryParse(Console.ReadLine(), out duration))
                                Console.Write("Invalid input. Please enter a number: ");

                            movies.Add(new Movie(title, genre, classif, duration));
                            Console.WriteLine("New movie added.");
                        }
                        break;

                    case "2":
                        Console.Write("Enter movie title to remove: ");
                        movies.Remove(Console.ReadLine());
                        break;

                    case "3":
                        Console.Write("Enter last name: ");
                        string last = Console.ReadLine();
                        Console.Write("Enter first name: ");
                        string first = Console.ReadLine();
                        string uname = (last + " " + first).ToLower();

                        if (members.Find(uname) != null)
                        {
                            Console.WriteLine("Username already exists. Please choose another.");
                            break;
                        }

                        Console.Write("Enter password (hidden): ");
                        string pwd = ReadPassword();

                        string phone;
                        while (true)
                        {
                            Console.Write("Enter 10-digit phone number: ");
                            phone = Console.ReadLine();
                            bool valid = phone.Length == 10;
                            for (int i = 0; i < phone.Length && valid; i++)
                                if (!char.IsDigit(phone[i])) valid = false;

                            if (valid) break;
                            Console.WriteLine("Invalid phone number. Must be 10 digits.");
                        }

                        members.Add(new Member(uname, pwd, phone));
                        Console.WriteLine("Member successfully registered.");
                        break;

                    case "4":
                        Console.Write("Enter last name: ");
                        last = Console.ReadLine();
                        Console.Write("Enter first name: ");
                        first = Console.ReadLine();
                        uname = (last + " " + first).ToLower();
                        members.Remove(uname);
                        break;

                    case "5":
                        Console.Write("Enter last name: ");
                        last = Console.ReadLine();
                        Console.Write("Enter first name: ");
                        first = Console.ReadLine();
                        uname = (last + " " + first).ToLower();
                        var m = members.Find(uname);
                        if (m != null) Console.WriteLine($"Contact number: {m.Phone}");
                        else Console.WriteLine("Member not found.");
                        break;

                    case "6":
                        Console.Write("Enter movie title: ");
                        var movieToCheck = movies.Find(Console.ReadLine());
                        if (movieToCheck == null)
                        {
                            Console.WriteLine("Movie not found.");
                            break;
                        }

                        bool any = false;
                        for (int i = 0; i < movieToCheck.BorrowedBy.Length; i++)
                        {
                            if (!string.IsNullOrEmpty(movieToCheck.BorrowedBy[i]))
                            {
                                if (!any)
                                {
                                    Console.WriteLine("Members currently borrowing:");
                                    any = true;
                                }
                                Console.WriteLine("- " + movieToCheck.BorrowedBy[i]);
                            }
                        }
                        if (!any) Console.WriteLine("No one is currently borrowing this movie.");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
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
    }
}
