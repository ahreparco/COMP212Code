using System;

namespace BankingApp
{
    public static class Util
    {
        private static readonly Random random = new Random();
        private static DayTime currentTime = new DayTime(0);

        public static DayTime Now
        {
            get
            {
                currentTime = currentTime + random.Next(100);
                return currentTime;
            }
        }
    }
}
