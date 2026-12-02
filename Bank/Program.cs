using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bankaccount account1 = new Bankaccount();
            account1.Id = 123;
            account1.Balance = 1000.50;
            Console.WriteLine($"Id ={account1.Id} Balance ={account1.Balance:f2}");

            Person sm= new Person();
            sm.Name = "Mario";
            sm.Age = 30;
            sm.IntroduceYourself();

            Person firstPerson = new Person();
            firstPerson.Name = "Гошо";
            firstPerson.Age = 15;
            firstPerson.IntroduceYourself();

            Bankaccount bankAcccount1 = new Bankaccount();
            bankAcccount1.Id = 342;
            bankAcccount1.Deposit(100000);
            Console.WriteLine(bankAcccount1.ToString());

        }
    }
}
