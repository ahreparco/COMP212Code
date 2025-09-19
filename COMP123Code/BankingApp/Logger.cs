using System;
using System.Collections.Generic;

namespace BankingApp
{
    public static class Logger
    {
        private static readonly List<string> loginEvents = new List<string>();
        private static readonly List<string> transactionEvents = new List<string>();

        public static void LoginHandler(object sender, LoginEventArgs args)
        {
            string record = $"{args.PersonName} {args.EventType} {(args.Success ? "" : "un")}successfully on {args.Time}";
            loginEvents.Add(record);
        }

        public static void TransactionHandler(object sender, TransactionEventArgs args)
        {
            string operation = args.Amount >= 0 ? "Deposit" : "Withdraw";
            string record = $"{args.PersonName} {operation} {args.Amount:C2} {(args.Success ? "" : "un")}successfully";
            transactionEvents.Add(record);
        }

        public static void DisplayLoginEvents()
        {
            int i = 1;
            foreach (var e in loginEvents)
            {
                Console.WriteLine($"{i++}. {e}");
            }
        }

        public static void DisplayTransactionEvents()
        {
            int i = 1;
            foreach (var e in transactionEvents)
            {
                Console.WriteLine($"{i++}. {e}");
            }
        }
    }
}
