using System;

namespace IFN664_Group1
{
    public class Movie
    {
        public string Title;
        public string Genre;
        public string Classification;
        public int Duration;
        public int TotalCopies;
        public int AvailableCopies;
        public int BorrowedCount;
        public string[] BorrowedBy = new string[5];

        public Movie(string title, string genre, string classification, int duration)
        {
            Title = title.ToLower(); // Normalize
            Genre = genre;
            Classification = classification;
            Duration = duration;
            TotalCopies = 1;
            AvailableCopies = 1;
            BorrowedCount = 0;
        }

        public void Borrow(string memberName)
        {
            if (AvailableCopies > 0)
            {
                AvailableCopies--;
                for (int i = 0; i < BorrowedBy.Length; i++)
                {
                    if (BorrowedBy[i] == null)
                    {
                        BorrowedBy[i] = memberName;
                        break;
                    }
                }
                BorrowedCount++;
            }
        }

        public void Return(string memberName)
        {
            for (int i = 0; i < BorrowedBy.Length; i++)
            {
                if (BorrowedBy[i] == memberName)
                {
                    BorrowedBy[i] = null;
                    break;
                }
            }
            AvailableCopies++;
        }

        public bool IsBorrowedBy(string name)
        {
            for (int i = 0; i < BorrowedBy.Length; i++)
            {
                if (BorrowedBy[i] == name) return true;
            }
            return false;
        }
    }
}