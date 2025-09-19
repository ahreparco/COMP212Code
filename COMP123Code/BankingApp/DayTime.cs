namespace BankingApp
{
    public struct DayTime
    {
        private const long MinutesPerYear = 518400;
        private const long MinutesPerMonth = 43200;
        private const long MinutesPerDay = 1440;
        private const int BaseYear = 2023;

        private readonly long minutes;

        public DayTime(long Minutes)
        {
            minutes = Minutes;
        }

        public static DayTime operator +(DayTime lhs, int minute)
        {
            return new DayTime(lhs.minutes + minute);
        }

        public override string ToString()
        {
            long remaining = minutes;

            int year = BaseYear + (int)(remaining / MinutesPerYear);
            remaining = remaining % MinutesPerYear;

            int month = 1 + (int)(remaining / MinutesPerMonth);
            remaining = remaining % MinutesPerMonth;

            int day = 1 + (int)(remaining / MinutesPerDay);
            remaining = remaining % MinutesPerDay;

            int hour = (int)(remaining / 60);
            int minute = (int)(remaining % 60);

            return string.Format("{0:D4}-{1:D2}-{2:D2} {3:D2}:{4:D2}", year, month, day, hour, minute);
        }

        public long Minutes
        {
            get { return minutes; }
        }
    }
}