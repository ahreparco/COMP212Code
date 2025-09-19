using System;

namespace BankingApp
{
    public class CheckingAccount : Account
    {
        private const decimal COST_PER_TRANSACTION = 0.05m;
        private const decimal INTEREST_RATE = 0.005m;
        private readonly bool hasOverdraft;

        public CheckingAccount(decimal balance = 0, bool hasOverdraft = false)
            : base("CK", balance)
        {
            this.hasOverdraft = hasOverdraft;
        }
        public new void Deposit(decimal amount, Person person)
        {
            base.Deposit(amount, person);
            base.OnTransactionOccur(this, new TransactionEventArgs(person.Name, amount, true));
        }
        public void Withdraw(decimal amount, Person person)
        {
            if (!IsUser(person))
            {
                base.OnTransactionOccur(this, new TransactionEventArgs(person.Name, -amount, false));
                throw new AccountException(AccountExceptionType.NAME_NOT_ASSOCIATED_WITH_ACCOUNT);
            }

            if (!person.IsAuthenticated)
            {
                base.OnTransactionOccur(this, new TransactionEventArgs(person.Name, -amount, false));
                throw new AccountException(AccountExceptionType.USER_NOT_LOGGED_IN);
            }

            if (!hasOverdraft && amount > Balance)
            {
                base.OnTransactionOccur(this, new TransactionEventArgs(person.Name, -amount, false));
                throw new AccountException(AccountExceptionType.NO_OVERDRAFT_FOR_THIS_ACCOUNT);
            }
            base.Deposit(-amount, person);
            base.OnTransactionOccur(this, new TransactionEventArgs(person.Name, -amount, true));
        }
        public override void PrepareMonthlyReport()
        {
            decimal serviceCharge = transactions.Count * COST_PER_TRANSACTION;
            decimal interest = LowestBalance * INTEREST_RATE / 12m;
            Balance += interest - serviceCharge;
            transactions.Clear();
        }
    }
}
