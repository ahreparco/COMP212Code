using System;
using System.Threading;

namespace AlarmClockDemo
{
    delegate void TimeEventHandler(object sender, EventArgs e);
    internal class Program
    {
        static void Main(string[] args)
        {
            Clock clock = new Clock();
            Person asam = new Person { Hour = 1, Minute = 30, Name = "Asam" };
            Person ronaldo = new Person { Hour = 2, Minute = 10, Name = "Ronaldo" };
            Person ilia = new Person { Hour = 2, Minute = 10, Name = "Ilia" };

            //wireup the handler
            clock.OnAlarm += asam.AlarmHandler;
            clock.OnAlarm += ilia.AlarmHandler;
            clock.OnAlarm += ronaldo.AlarmHandler;

            clock.RunSimulation();
        }
    }
    class Person
    {
        public string Name { get; set; }
        public int Hour { get; set; }
        public int Minute { get; set; }

        public void AlarmHandler(object sender, EventArgs e)
        {
            TimeEventArgs args = e as TimeEventArgs;
            if (args != null && args.Hour == Hour && args.Minute == Minute)
            {
                Console.WriteLine($"\n{Hour:d2}:{Minute:d2}, it is time for {Name} to get up");
            }
        }
    }
    class Clock
    {
        int hours = 0, minutes = 0;
        public event EventHandler OnAlarm;
        public void RunSimulation()
        {
            while (true)
            {
                Thread.Sleep(100);
                minutes++;
                if (minutes == 60)
                {
                    hours++;
                    minutes = 0;
                }
                if (hours == 24)
                {
                    hours = 0;
                }
                if (minutes % 10 == 0)
                {
                    Console.Write($"\r{hours:d2}:{minutes:d2}");
                    OnAlarm?.Invoke(this,
                        new TimeEventArgs(hours, minutes));
                }
            }
        }
    }
    class TimeEventArgs : EventArgs
    {
        public int Hour { get; set; }
        public int Minute { get; set; }
        public TimeEventArgs(int h, int m)
            : base()
            => (Hour, Minute) = (h, m);
    }
}