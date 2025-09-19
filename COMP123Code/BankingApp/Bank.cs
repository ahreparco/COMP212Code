using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Text.Json;

namespace BankingApp
{
    public static class Bank
    {
        public static readonly Dictionary<string, Account> ACCOUNTS = new Dictionary<string, Account>();
        public static readonly Dictionary<string, Person> USERS = new Dictionary<string, Person>();

        static Bank()
        {
            // initialize USERS
            AddUser("Narendra", "1234-5678"); //0
            AddUser("Ilia", "2345-6789"); //1
            AddUser("Mehrdad", "3456-7890"); //2
            AddUser("Vinay", "4567-8901"); //3
            AddUser("Arben", "5678-9012"); //4
            AddUser("Patrick", "6789-0123"); //5
            AddUser("Yin", "7890-1234"); //6
            AddUser("Hao", "8901-2345"); //7
            AddUser("Jake", "9012-3456"); //8
            AddUser("Mayy", "1224-5678"); //9
            AddUser("Nicoletta", "2344-6789"); //10

            // initialize ACCOUNTS
            AddAccount(new VisaAccount());
            AddAccount(new VisaAccount(150, -500));
            AddAccount(new SavingAccount(5000));
            AddAccount(new SavingAccount());
            AddAccount(new CheckingAccount(2000));
            AddAccount(new CheckingAccount(1500, true));
            AddAccount(new VisaAccount(50, -550));
            AddAccount(new SavingAccount(1000));

            // associate users with accounts
            string number = "VS-100000";
            AddUserToAccount(number, "Narendra");
            AddUserToAccount(number, "Ilia");
            AddUserToAccount(number, "Mehrdad");

            number = "VS-100001";
            AddUserToAccount(number, "Vinay");
            AddUserToAccount(number, "Arben");
            AddUserToAccount(number, "Patrick");

            number = "SV-100002";
            AddUserToAccount(number, "Yin");
            AddUserToAccount(number, "Hao");
            AddUserToAccount(number, "Jake");

            number = "SV-100003";
            AddUserToAccount(number, "Mayy");
            AddUserToAccount(number, "Nicoletta");

            number = "CK-100004";
            AddUserToAccount(number, "Mehrdad");
            AddUserToAccount(number, "Arben");
            AddUserToAccount(number, "Yin");

            number = "CK-100005";
            AddUserToAccount(number, "Jake");
            AddUserToAccount(number, "Nicoletta");

            number = "VS-100006";
            AddUserToAccount(number, "Ilia");
            AddUserToAccount(number, "Vinay");

            number = "SV-100007";
            AddUserToAccount(number, "Patrick");
            AddUserToAccount(number, "Hao");
        }
        public static void PrintAccounts()
        {
            foreach (var kv in ACCOUNTS)
            {
                Console.WriteLine(kv.Value);
            }
        }
        public static void PrintUsers()
        {
            foreach (var kv in USERS)
            {
                Console.WriteLine(kv.Value);
            }
        }
        public static void SaveAccounts(string filename)
        {
            var options = new JsonSerializerOptions {WriteIndented = true};
            string json = JsonSerializer.Serialize(ACCOUNTS.Values, options);
            File.WriteAllText(filename, json);
        }
        public static void SaveUsers(string filename)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(USERS.Values, options);
            File.WriteAllText(filename, json);
        }
        public static Person GetUser(string name)
        {
            if (!USERS.TryGetValue(name, out var person))
                throw new AccountException(AccountExceptionType.USER_DOES_NOT_EXIST);
            return person;
        }
        public static Account GetAccount(string number)
        {
            if (!ACCOUNTS.TryGetValue(number, out var account))
                throw new AccountException(AccountExceptionType.ACCOUNT_DOES_NOT_EXIST);
            return account;
        }
        public static void AddUser(string name, string sin)
        {
            if (USERS.ContainsKey(name))
                throw new AccountException(AccountExceptionType.USER_ALREADY_EXIST);

            Person p = new Person(name, sin);
            p.OnLogin += Logger.LoginHandler;
            USERS.Add(name, p);
        }
        public static void AddAccount(Account account)
        {
            if (ACCOUNTS.ContainsKey(account.Number))
                throw new AccountException(AccountExceptionType.ACCOUNT_ALREADY_EXIST);

            account.OnTransaction += Logger.TransactionHandler;
            ACCOUNTS.Add(account.Number, account);
        }
        public static void AddUserToAccount(string number, string name)
        {
            Account account = GetAccount(number);
            Person person = GetUser(name);
            account.AddUser(person);
        }
    }
}
