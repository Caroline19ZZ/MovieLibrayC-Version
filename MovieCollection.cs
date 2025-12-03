using System;

namespace IFN664_Group1
{
    public class MovieCollection
    {
        private Movie[] table = new Movie[1009];
        private string[] keys = new string[1009];
        private bool[] deleteKey = new bool[1009]; 

        private int Hash(string title)
        {
            title = title.ToLower();
            int sum = 0;
            bool reverse = false;
            for (int i = 0; i < title.Length; i += 4)
            {
                int group = 0;
                for (int j = 0; j < 4 && i + j < title.Length; j++)
                {
                    int val = (int)title[i + j];
                    group += reverse ? val * (int)Math.Pow(10, j) : val * (int)Math.Pow(10, 3 - j);
                }
                sum += group;
                reverse = !reverse;
            }
            return Math.Abs(sum) % table.Length;
        }

        public void Add(Movie movie)
        {
            string key = movie.Title.ToLower();
            int hash = Hash(key);

            for (int i = 0; i < table.Length; i++)
            {
                int idx = (hash + i) % table.Length;
                if (table[idx] == null)
                {
                    table[idx] = movie;
                    keys[idx] = key;
                    deleteKey[idx] = false;
                    return;
                }
                else if (!deleteKey[idx] && keys[idx] == key)
                {
                    table[idx].TotalCopies++;
                    table[idx].AvailableCopies++;
                    return;
                }
            }

            Console.WriteLine("Error: Hash table full. Cannot add movie.");
        }

        public Movie Find(string title)
        {
            string key = title.ToLower();
            int hash = Hash(key);

            for (int i = 0; i < table.Length; i++)
            {
                int idx = (hash + i) % table.Length;
                if (table[idx] == null && !deleteKey[idx]) return null;
                if (!deleteKey[idx] && keys[idx] == key)
                    return table[idx];
            }

            return null;
        }

        public bool Remove(string title)
        {
            string key = title.ToLower();
            int hash = Hash(key);

            for (int i = 0; i < table.Length; i++)
            {
                int idx = (hash + i) % table.Length;
                if (table[idx] == null && !deleteKey[idx]) return false;
                if (!deleteKey[idx] && keys[idx] == key)
                {
                    if (table[idx].TotalCopies != table[idx].AvailableCopies)
                    {
                        Console.WriteLine($"Cannot remove. {table[idx].TotalCopies - table[idx].AvailableCopies} copies are still borrowed.");
                        return false;
                    }

                    table[idx] = null;
                    keys[idx] = null;
                    deleteKey[idx] = true;
                    Console.WriteLine("Movie successfully removed.");
                    return true;
                }
            }

            Console.WriteLine("Movie not found.");
            return false;
        }

        public Movie[] GetAll()
        {
            int count = 0;
            for (int i = 0; i < table.Length; i++)
            {
                if (table[i] != null && !deleteKey[i])
                    count++;
            }

            Movie[] result = new Movie[count];
            int idx = 0;
            for (int i = 0; i < table.Length; i++)
            {
                if (table[i] != null && !deleteKey[i])
                    result[idx++] = table[i];
            }

            return result;
        }
    }
}