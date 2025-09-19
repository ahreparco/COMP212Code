namespace BankingApp
{
    public struct Transaction
    {
        public string AccountNumber { get; }
        public decimal Amount { get; }
        public Person Originator { get; }
        public DayTime Time { get; }

        public Transaction(string accountNumber, decimal amount, Person person)
        {
            AccountNumber = accountNumber;
            Amount = amount;
            Originator = person;
            Time = Util.Now;
        }

        public override string ToString()
        {
            return $"{AccountNumber} {Amount:C2} {Originator.Name} {Time}";
        }
    }
}
