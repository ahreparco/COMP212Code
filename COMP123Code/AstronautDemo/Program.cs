using System;

namespace AstronautDemo
{
    internal class Program
    {
        class Astronaut
        {
            static int ASTRONAUT_COUNT = 0;
            static int THRESHHOLD = 5;
            public string Name { get; }
            public string Nationality { get; }
            public Astronaut(string name, string nationality)
                => (Name, Nationality) = (name, nationality);

            public override string ToString()
                => $"[{Nationality}] {Name}";

            public static Astronaut CreateAstronaut(string name, string nationality)
            {
                if (ASTRONAUT_COUNT < THRESHHOLD)
                {
                    return new Astronaut(name, nationality);
                }
                return null;
            }
        }

        static void Main(string[] args)
        {
            Astronaut a = new Astronaut("Yuri Gagarin", "Russian");
            Console.WriteLine(a);
        }
    }
}
