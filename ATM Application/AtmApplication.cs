using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ATM_Application
{
    public class AtmApplication
    {
        private Bank bank;

        public AtmApplication()
        {
            bank = new Bank(50); // maximum 50 accounts
        }
        public void Run()
        {
            char exitApp = 'n';

            do

            {            
                Console.WriteLine("=====Welcome to the ATM Application=====");

                Console.WriteLine("Choose the following options by the number associated with the option");

                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Select Account");
                Console.WriteLine("3. Exit");

                Console.Write("Enter choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());
                
                switch (choice)

                {

                    case 1:

                        CreateAccount();
                        break;

                    case 2:

                        SelectAccount();
                        break;

                    case 3:

                        Console.Write("Do you want to exit? (y/n): ");
                        exitApp = Convert.ToChar(Console.ReadLine().ToLower());
                        break;

                    default:

                        Console.WriteLine("Invalid choice! Press Enter to continue...");
                        Console.ReadLine();
                        break;

                }//end switch

            } while (exitApp != 'y');



            Console.WriteLine("Thank you for using the Application.");
        }// end Run()

        private void CreateAccount()

        {
           
            Console.WriteLine("=====Welcome Create Account Menu=====");

            Console.Write("Enter Account Holder Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Account Number (must be between 100 and 1000): ");
            int accNo = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Annual Interest Rate (Must be less than 3.0%): ");
            double interest = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Initial Balance: $");
            double balance = Convert.ToDouble(Console.ReadLine());

            Account newAcc = new Account(accNo, name, interest, balance);
            bank.AddAccount(newAcc); //Adding account to array
            Console.WriteLine("\nAccount Created Successfully!");

            Console.WriteLine("Press Enter to Continue...");
            Console.ReadLine();

        } // end CreateAccount

        private void SelectAccount()

        {
        
            Console.Write("Enter Account Number (must be between 100 and 1000): ");
            int accNo = Convert.ToInt32(Console.ReadLine());

            Account acc = bank.FindAccount(accNo);

            if (acc == null)

            {
                Console.WriteLine("Account not found! Press Enter to continue...");
                Console.ReadLine();
                return;
            }
            
            int choice;

            do

            {

                Console.WriteLine($"Welcome {acc.AccountHolderName}");

                Console.WriteLine("Choose the following options:");

                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Display Transaction");
                Console.WriteLine("5. Exit Account");

                Console.Write("Enter choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)

                {
                    case 1:
                        Console.WriteLine($"Current Balance: ${acc.Balance}");
                        break;

                    case 2:
                        Console.Write("Enter the Amount: $");
                        double deposit = Convert.ToDouble(Console.ReadLine());
                        acc.Deposit(deposit);
                        Console.WriteLine("Done!");
                        break;

                    case 3:
                        Console.Write("Enter the Amount: $");
                        double withdraw = Convert.ToDouble(Console.ReadLine());
                        acc.Withdraw(withdraw);
                        Console.WriteLine("Done!");
                        break;

                    case 4:
                        acc.DisplayTransaction();
                        break;

                    case 5:
                        Console.WriteLine("Exiting Account...");
                        break;

                    default:
                        Console.WriteLine("Invalid Option!");
                        break;

                }// end switch
              
                Console.ReadLine();

            } while (choice != 5);

        }// end SelectAccount()
    }
}
