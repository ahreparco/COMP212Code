using System;

namespace BankingApp
{
    public class AccountException : Exception
    {
        public AccountException(AccountExceptionType reason)
            : base(reason.ToString())
        {
        }
    }
}
