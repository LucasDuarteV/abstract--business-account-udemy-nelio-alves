using System;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;
using System.Xml;
using System.Collections.Generic; 
using System.Diagnostics.Contracts;
using Course.Entities;

namespace Course
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Account> list = new List<Account>();

            list.Add(new SavingAccount(1001, "Alex" , 500.0, 0.01));
            list.Add(new BussinessAcount(1002, "Maria", 500.0, 400.0));
            list.Add(new SavingAccount(1003, "Bob", 500.0, 0.01));
            list.Add(new BussinessAcount(1004, "Anna", 500.0, 500.0));

            double sum = 0;

            foreach (Account account in list)
            {
                sum += account.Balance;
            }

            Console.WriteLine("Total: " + sum.ToString("F2" , CultureInfo.InvariantCulture));

            foreach (Account account in list)
            {
                account.WithDrawn(10.0);
                Console.WriteLine(account.Number + " , " + account.Balance.ToString("F2" , CultureInfo.InvariantCulture));
            }
        }
    }
}