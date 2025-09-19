using System.Collections.Generic;
using System;
using System.Text.Json;
using System.IO;

namespace DingpeiC_301450285_Petapp
{
    public enum AnimalGender
    {
        Male,
        Female,
        Hermaphrodite
    }

    interface IAnimal
    {
        string Move { get; }
        string Food { get; }
    }

    public struct AnimalAge
    {
        public int day { get; }
        public int month { get; }

        public AnimalAge(int month, int day)
        {
            this.month = month;
            this.day = day;
        }

        public override string ToString()
        {
            return $"{month}mos {day}days";
        }
    }

    public class Animal
    {
        public AnimalAge Age { get; }
        public AnimalGender Gender { get; }
        public string Species { get; }
        public Animal(string species, AnimalAge age, AnimalGender gender)
        {
            this.Species = species;
            this.Age = age;
            this.Gender = gender;
        }
    }
    public class Pet : Animal, IAnimal
    {
        private string food;
        private string movement;

        public string Food => food;
        public string Move => movement;
        public string Name { get; }
        public double Weight { get; }

        public Pet(string name, string species, AnimalAge age, double weight, string movement, string food,
            AnimalGender gender = AnimalGender.Female) : base(species, age, gender)
        {
            this.food = food;
            this.movement = movement;
            this.Name = name;
            this.Weight = weight;
        }

        public override string ToString()
        {
            return $"{Name} ({Species}) {Weight}kg {Age} {Gender} {movement} {Food}";
        }

        public static List<Pet> CreatePets()
        {
            List<Pet> petCollection = new List<Pet>();
            petCollection.Add(new Pet("Bethoven", "cat", new AnimalAge(2, 4), 3.1, "climbing", "milk", AnimalGender.Female));
            petCollection.Add(new Pet("Oscar", "fish", new AnimalAge(1, 0), 0.1, "swimming", "plants", AnimalGender.Hermaphrodite));
            petCollection.Add(new Pet("Jake", "snake", new AnimalAge(10, 4), 8.1, "slithering", "rat", AnimalGender.Male));
            petCollection.Add(new Pet("Sylvester", "dog", new AnimalAge(2, 4), 4.5, "running", "meat", AnimalGender.Female));
            petCollection.Add(new Pet("Tweeny", "budgie", new AnimalAge(0, 0), 0.2, "walking", "worm", AnimalGender.Female));
            return petCollection;
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            //Creating and printing a pet object - 1/2 marks
            Console.WriteLine("Creating and printing a pet");
            //write the statement to instantiate the Pet class and display the resulting object
            List<Pet> pets1 = new List<Pet>();
            pets1.Add(new Pet("Peter", "parrot", new AnimalAge(3, 4), 1.1, "flying", "worm", AnimalGender.Male));
            foreach (Pet pet in pets1)
            {
                Console.WriteLine(pet);
            }

            Console.WriteLine("\n\nGetting a collection of pets");
            //write the statement to get a list of pets - 2.5 marks
            //(By calling the CreatePets() method)
            List<Pet> pets2 = Pet.CreatePets();
            //and display the resulting collection
            foreach (Pet pet in pets2)
            {
                Console.WriteLine(pet);
            }

            double weight = 1.0;
            Console.WriteLine($"\n\nDisplaying all pets heavier than {weight}kg");
            //write the statement to filter out only the - 2.5 marks
            //required pets from the previous collection
            foreach (Pet pet in pets1)
            {
                if (pet.Weight > weight)
                {
                    Console.WriteLine(pet);
                }
            }

            string pets = pets1[0].ToString();
            Console.WriteLine($"\n\nAdding \"{pets}\" to the current collection");
            //write the statement to add your first object to
            //existing collection - 1/2 marks
            pets2.Add(pets1[0]);

            string filename = "pets.json";
            Console.WriteLine($"\n\nSerializing the pets to the file {filename}");
            //write the statement to save the current - 1 marks
            //collection to a file
            string jsonSerialize = JsonSerializer.Serialize(pets2, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filename, jsonSerialize);
        }
    }
}