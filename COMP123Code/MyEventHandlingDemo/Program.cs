using System;
using System.Threading;

namespace MyEventHandlingDemo
{
    delegate void MyEventHandling(object sender, EventArgs e);
    internal class Program
    {
        static void Main(string[] args)
        {
            //emitter
            Baby donald = new Baby { Name = "Trump" };
            Baby zack = new Baby { Name = "Zack" };

            //subscribers
            Nurse geti = new Nurse { Name = "Geti" };
            Nurse narendra = new Nurse { Name = "Narendra" };

            //wireup the handlers
            donald.OnHungry += narendra.HungryHandler;
            donald.OnHungry += geti.HungryHandler;
            zack.OnSick += narendra.HungryHandler;

            Thread t1 = new Thread(donald.RunSimulation);
            Thread t2 = new Thread(zack.RunSimulation);

            t1.Start();
            t2.Start();
        }
    }

    //emitter or publisher or producer
    class Nurse
    {
        public string Name { get; set; }
        public void HungryHandler(object sender, EventArgs e)
            => Console.WriteLine($"{((Baby)sender).Name} to be fed by {Name}");
        public void SicknessHandler(object sender, EventArgs e)
            => Console.WriteLine($"{((Baby)sender).Name} to be fed by {Name}");
        public void WetDiaperHandler(object sender, EventArgs e)
            => Console.WriteLine($"{((Baby)sender).Name} to be fed by {Name}");
    }
    class Baby
    {
        public event MyEventHandling OnHungry, OnSick, OnWetdiaper;
        public string Name { get; set; }
        Random random = new Random();
        public void RunSimulation()
        {
            while (true)
            {
                Thread.Sleep(1000);
                int evt = random.Next(3);
                switch (evt)
                {
                    case 0:
                        OnHungry?.Invoke(this, null);
                        break;
                    case 1:
                        OnSick?.Invoke(this, null);
                        break;
                    case 2:
                        OnWetdiaper?.Invoke(this, null);
                        break;
                }
            }
        }
    }
}
