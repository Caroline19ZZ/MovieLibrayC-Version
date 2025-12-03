using System;

namespace IFN664_Group1
{
    public static class MemberMenu
    {
        public static void Start(MovieCollection movies, MemberCollection members, Member currentUser)
        {
            while (true)
            {
                Console.WriteLine("\n===== Member Menu =====");
                Console.WriteLine("1. Browse all movies");
                Console.WriteLine("2. Display movie information");
                Console.WriteLine("3. Borrow a movie DVD");
                Console.WriteLine("4. Return a movie DVD");
                Console.WriteLine("5. List current borrowed DVDs");
                Console.WriteLine("6. Display top 3 most borrowed movies");
                Console.WriteLine("0. Return to main menu");
                Console.Write("Select option: ");

                string option = Console.ReadLine();
                Console.WriteLine("--------------------------------");

                if (option == "0") break;

                switch (option)
                {
                    case "1":
                        Movie[] allMovies = movies.GetAll();
                        SortMoviesByTitle(allMovies);

                        Console.WriteLine("\nAvailable movies:");
                        for (int i = 0; i < allMovies.Length; i++)
                        {
                            Console.WriteLine($"- Title: {allMovies[i].Title}");
                            Console.WriteLine($"  Genre: {allMovies[i].Genre}");
                            Console.WriteLine($"  Classification: {allMovies[i].Classification}");
                            Console.WriteLine($"  Duration: {allMovies[i].Duration} minutes");
                            Console.WriteLine();
                        }

                        Console.WriteLine("\nOptions:");
                        Console.WriteLine("1. Borrow a movie");
                        Console.WriteLine("0. Return to member menu");
                        string subOption = Console.ReadLine();

                        if (subOption == "1")
                        {
                            Console.Write("Enter movie title to borrow: ");
                            string borrowTitle = Console.ReadLine();
                            var movie = movies.Find(borrowTitle);
                            if (movie == null)
                                Console.WriteLine("Movie not found.");
                            else if (currentUser.BorrowedCount() >= 5)
                                Console.WriteLine("You have already borrowed the maximum of 5 movies.");
                            else if (currentUser.HasBorrowed(borrowTitle))
                                Console.WriteLine("You have already borrowed this movie.");
                            else if (movie.AvailableCopies <= 0)
                                Console.WriteLine("No available copies of this movie.");
                            else
                            {
                                movie.Borrow(currentUser.Username);
                                currentUser.BorrowMovie(borrowTitle);
                                Console.WriteLine("Borrow successful.");
                            }
                        }
                        break;

                    case "2":
                        Console.Write("Enter movie title: ");
                        string infoTitle = Console.ReadLine();
                        var movieInfo = movies.Find(infoTitle);
                        if (movieInfo == null)
                            Console.WriteLine("Movie not found.");
                        else
                        {
                            Console.WriteLine($"Title: {movieInfo.Title}");
                            Console.WriteLine($"Genre: {movieInfo.Genre}");
                            Console.WriteLine($"Classification: {movieInfo.Classification}");
                            Console.WriteLine($"Duration: {movieInfo.Duration} minutes");
                        }
                        break;

                    case "3":
                        Console.Write("Enter movie title to borrow: ");
                        string titleToBorrow = Console.ReadLine();
                        var toBorrow = movies.Find(titleToBorrow);
                        if (toBorrow == null)
                            Console.WriteLine("Movie not found.");
                        else if (currentUser.BorrowedCount() >= 5)
                            Console.WriteLine("You cannot borrow more than 5 movies.");
                        else if (currentUser.HasBorrowed(titleToBorrow))
                            Console.WriteLine("You have already borrowed this movie.");
                        else if (toBorrow.AvailableCopies <= 0)
                            Console.WriteLine("No available copies.");
                        else
                        {
                            toBorrow.Borrow(currentUser.Username);
                            currentUser.BorrowMovie(titleToBorrow);
                            Console.WriteLine("Borrow successful.");
                        }
                        break;

                    case "4":
                        Console.Write("Enter movie title to return: ");
                        string returnTitle = Console.ReadLine();
                        var returnMovie = movies.Find(returnTitle);
                        if (returnMovie == null || !currentUser.HasBorrowed(returnTitle))
                            Console.WriteLine("You have not borrowed this movie.");
                        else
                        {
                            returnMovie.Return(currentUser.Username);
                            currentUser.ReturnMovie(returnTitle);
                            Console.WriteLine("Return successful.");
                        }
                        break;

                    case "5":
                        Console.WriteLine("Movies you are currently borrowing:");
                        bool hasAny = false;
                        for (int i = 0; i < currentUser.BorrowedMovies.Length; i++)
                        {
                            if (!string.IsNullOrEmpty(currentUser.BorrowedMovies[i]))
                            {
                                Console.WriteLine("- " + currentUser.BorrowedMovies[i]);
                                hasAny = true;
                            }
                        }
                        if (!hasAny) Console.WriteLine("None.");
                        break;

                    case "6":
                        Movie[] all = movies.GetAll();
                        HeapSortByBorrowedCount(all);

                        // Pick top 3
                        int topCount = Math.Min(3, all.Length);
                        Movie[] top3 = new Movie[topCount];
                        for (int i = 0; i < topCount; i++) top3[i] = all[i];

                        Console.WriteLine("Top 3 most borrowed movies:");
                        for (int i = 0; i < top3.Length; i++)
                            Console.WriteLine($"{top3[i].Title} ({top3[i].BorrowedCount} times)");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

                Console.WriteLine("--------------------------------");
            }
        }

        private static void SortMoviesByTitle(Movie[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (string.Compare(arr[i].Title, arr[j].Title) > 0)
                    {
                        Movie temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
        }

        private static void HeapSortByBorrowedCount(Movie[] arr)
        {
            int n = arr.Length;
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(arr, n, i);

            for (int i = n - 1; i > 0; i--)
            {
                Movie temp = arr[0];
                arr[0] = arr[i];
                arr[i] = temp;

                Heapify(arr, i, 0);
            }

            Array.Reverse(arr); // Descending
        }

        private static void Heapify(Movie[] arr, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && (
                arr[left].BorrowedCount > arr[largest].BorrowedCount ||
                (arr[left].BorrowedCount == arr[largest].BorrowedCount &&
                 string.Compare(arr[left].Title, arr[largest].Title) < 0)))
            {
                largest = left;
            }

            if (right < n && (
                arr[right].BorrowedCount > arr[largest].BorrowedCount ||
                (arr[right].BorrowedCount == arr[largest].BorrowedCount &&
                 string.Compare(arr[right].Title, arr[largest].Title) < 0)))
            {
                largest = right;
            }

            if (largest != i)
            {
                Movie temp = arr[i];
                arr[i] = arr[largest];
                arr[largest] = temp;
                Heapify(arr, n, largest);
            }
        }
    }
}