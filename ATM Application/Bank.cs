using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM_Application
{
    public class Bank
    {
        private Account[] accounts;

        private int count;

        public Bank(int size)
        {
            accounts = new Account[size];
            count = 0;
        }

        public void AddAccount(Account acc)
        {

            if (count < accounts.Length)
            {
                accounts[count] = acc;
                count++;
            }
            else
            {
                Console.WriteLine("Cannot create more accounts. Bank storage full!");
            }

        }// end AddAccount
        public Account FindAccount(int accNo)
        {

            for (int i = 0; i < count; i++)
            {

                if (accounts[i] != null && accounts[i].AccountNumber == accNo)
                    return accounts[i];

            }

            return null;

        }// end FindAccount

    }
}
