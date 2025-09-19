using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApp
{
    public abstract class Account
    {
        private static int LAST_NUMBER = 100_000;

        protected readonly List<Person> users = new List<Person>();
        public readonly List<Transaction> transactions = new List<Transaction>();

        public event TransactionEventHandler OnTransaction;

        public string Number { get; }
        public decimal Balance { get; protected set; }
        public decimal LowestBalance { get; protected set; }

        protected Account(string type, decimal balance)
        {
            Number = $"{type}-{LAST_NUMBER++}";
            Balance = balance;
            LowestBalance = balance;
        }

        protected void Deposit(decimal amount, Person person)
        {
            Balance += amount;
            if (Balance < LowestBalance) LowestBalance = Balance;

            Transaction t = new Transaction(Number, amount, person);
            transactions.Add(t);
        }

        public void AddUser(Person user)
        {
            users.Add(user);
        }

        public bool IsUser(Person user)
        {
            foreach (var u in users)
            {
                if (u.Name == user.Name && u.Sin == user.Sin)
                    return true;
            }
            return false;
        }

        public virtual void OnTransactionOccur(object sender, TransactionEventArgs e)
        {
            OnTransaction?.Invoke(sender, e);
        }

        public abstract void PrepareMonthlyReport();

        public override string ToString()
        {
            string result = Number + Environment.NewLine;

            foreach (var user in users)
            {
                result += " " + user + Environment.NewLine;
            }

            result += Balance.ToString("C2") + Environment.NewLine;
            return result;
        }
    }
}