using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MkeenOpp.Models.BankAccount
{
    internal class BankAccount
    {

        private static int totalAccounts = 0;
        private static int NextAccountNumber = 0;


        private int accouuntNumber;
        private string owner;
        private decimal balance;



        public BankAccount(string owner, decimal balance)
        {
            this.accouuntNumber = NextAccountNumber ++; // رقم حساب تلقائي
            this.owner = owner;
            this.balance = balance;
            totalAccounts++;
        }


        //ايداع مبلغ
        public void Deposit(decimal amount)
        {

            balance += amount;
            Console.WriteLine($"{owner} deposit {amount} your new balance : {balance}");

        }

        // سحب مبلغ 
        public void Withdraw(decimal amount)
        {
            if (amount > balance)
            {
                Console.WriteLine($"{owner} Insufficient balance!");
                return;
            }
            balance -= amount;
            Console.WriteLine($"{owner} withdraw {amount} your new balance : {balance}");  

        }



        // تطلع لنا عدد الحسابات الموجوده
        public static void ShowTotalAccounts() 
        {
            Console.WriteLine($"Totall Accounts : {totalAccounts}");
        }
    }
}
