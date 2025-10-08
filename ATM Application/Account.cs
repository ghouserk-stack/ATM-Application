using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM_Application
{
    public class Account

    {
        public int AccountNumber { get; set; }

        public string AccountHolderName { get; set; }

        public double InterestRate { get; set; }

        public double Balance { get; set; }

        public double TotalDeposit { get; set; }

        public double TotalWithdraw { get; set; }



        public Account(int _accNo, string _accountHolderName, double _interestRate, double _balance)
        {

            AccountNumber = _accNo;
            AccountHolderName = _accountHolderName;
            InterestRate = _interestRate;
            Balance = _balance;

        }

        public void Deposit(double amount)
        {
            Balance += amount;
            TotalDeposit += amount;
        }

        public void Withdraw(double amount)
        {

            if (amount <= Balance)
            {
                Balance -= amount;
                TotalWithdraw += amount;
            }
            else
            {
                Console.WriteLine("Insufficient Balance!");
            }
        }//end Withdraw()

        public void DisplayTransaction()
        {

            Console.WriteLine("\n=====Transaction=====");

            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Account Name: {AccountHolderName}");
            Console.WriteLine($"Annual Interest Rate: {InterestRate}");
            Console.WriteLine($"Account Balance: ${Balance}");
            Console.WriteLine($"Deposit: ${TotalDeposit}");
            Console.WriteLine($"Withdrawal: ${TotalWithdraw}");

            Console.WriteLine("=====================\n");

        }//end DisplayTransaction()

    }

}
