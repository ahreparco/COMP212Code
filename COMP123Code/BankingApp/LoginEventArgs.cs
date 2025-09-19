using System;

namespace BankingApp
{
    public class LoginEventArgs : EventArgs
    {
        public string PersonName { get; }
        public bool Success { get; }
        public DayTime Time { get; }
        public LoginEventType EventType { get; }

        public LoginEventArgs(string username, bool success, LoginEventType loginEventType)
        {
            PersonName = username;
            Success = success;
            EventType = loginEventType;
            Time = Util.Now;
        }
    }
}
