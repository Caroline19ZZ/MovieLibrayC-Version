using System;

namespace IFN664_Group1
{
    public class Member
    {
        public string Username;
        public string Password;
        public string Phone;
        public string[] BorrowedMovies = new string[5];

        public Member(string username, string password, string phone)
        {
            Username = username.ToLower();
            Password = password;
            Phone = phone;
        }

        public bool HasBorrowed(string title)
        {
            title = title.ToLower();
            for (int i = 0; i < BorrowedMovies.Length; i++)
            {
                if (BorrowedMovies[i] != null && BorrowedMovies[i].ToLower() == title)
                    return true;
            }
            return false;
        }

        public bool BorrowMovie(string title)
        {
            title = title.ToLower();
            for (int i = 0; i < BorrowedMovies.Length; i++)
            {
                if (BorrowedMovies[i] == null)
                {
                    BorrowedMovies[i] = title;
                    return true;
                }
            }
            return false;
        }

        public bool ReturnMovie(string title)
        {
            title = title.ToLower();
            for (int i = 0; i < BorrowedMovies.Length; i++)
            {
                if (BorrowedMovies[i] != null && BorrowedMovies[i].ToLower() == title)
                {
                    BorrowedMovies[i] = null;
                    return true;
                }
            }
            return false;
        }

        public int BorrowedCount()
        {
            int count = 0;
            for (int i = 0; i < BorrowedMovies.Length; i++)
            {
                if (BorrowedMovies[i] != null) count++;
            }
            return count;
        }
    }
}