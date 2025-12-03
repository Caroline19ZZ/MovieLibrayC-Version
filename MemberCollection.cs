using System;

namespace IFN664_Group1
{
    public class MemberCollection
    {
        private Member[] members = new Member[100];
        private int count = 0;

        public bool Add(Member member)
        {
            if (Find(member.Username) != null) return false;
            if (count >= members.Length) ExpandArray();
            members[count++] = member;
            return true;
        }

        private void ExpandArray()
        {
            Member[] newArray = new Member[members.Length * 2];
            for (int i = 0; i < members.Length; i++)
            {
                newArray[i] = members[i];
            }
            members = newArray;
        }

        public Member Find(string username)
        {
            username = username.ToLower();
            for (int i = 0; i < count; i++)
            {
                if (members[i].Username == username) return members[i];
            }
            return null;
        }

        public bool Remove(string username)
        {
            username = username.ToLower();
            for (int i = 0; i < count; i++)
            {
                if (members[i].Username == username)
                {
                    if (members[i].BorrowedCount() > 0)
                    {
                        Console.WriteLine($"Cannot remove. {members[i].BorrowedCount()} movies not returned.");
                        return false;
                    }
                    for (int j = i; j < count - 1; j++)
                        members[j] = members[j + 1];
                    count--;
                    Console.WriteLine("Member successfully removed.");
                    return true;
                }
            }
            Console.WriteLine("Member not found.");
            return false;
        }

        public Member[] GetAll()
        {
            Member[] result = new Member[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = members[i];
            }
            return result;
        }
    }
}
