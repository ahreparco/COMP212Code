using System.Collections.Generic;
using System.IO;
using System;

namespace Midterm
{
    public class Mark
    {
        private int grade;
        public readonly int NumberOfCredits;

        public string CourseName { get; set; }
        public int Grade
        {
            get { return grade; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Grade must be between 0 and 100.");
                grade = value;
            }
        }

        public Mark(string courseName, int numberOfCredits)
        {
            this.CourseName = courseName;
            this.NumberOfCredits = numberOfCredits;
        }

        public override string ToString()
        {
            return $"{CourseName} with {NumberOfCredits} credits mark is {Grade}";
        }
    }

    public class Student
    {
        private double gpa;

        public double GPA
        {
            get
            {
                CalculateGpa();
                return gpa;
            }
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Mark> Marks;

        public Student()
        {
        }
        public Student(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }

        public void AddMark(string courseName, int numberOfCredits, int grade)
        {
            if (grade < 0 || grade > 100)
            {
                throw new ArgumentException("Grade must be between 0 and 100.");
            }

            Mark mark = new Mark(courseName, numberOfCredits) { Grade = grade };

            Marks.Add(mark);
        }

        public void CalculateGpa()
        {
            double sumOfWeightedGrades = 0;
            double sumOfCredits = 0;
            foreach (Mark mark in Marks)
            {
                sumOfWeightedGrades += mark.Grade * mark.NumberOfCredits;
                sumOfCredits += mark.NumberOfCredits;
            }
            try
            {
                gpa = sumOfWeightedGrades / sumOfCredits;
            }
            catch (Exception)
            {
                Console.WriteLine("can not devide by 0");
            }
        }
        
        public void SaveAsText(string filename)
        {
            using (TextWriter writer = new StreamWriter(filename))
            {
                //riter.Write(JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            }
        }
    }
    class Program
    {
        public static void Main(string[] args)
        {
            Student student1 = new Student() { Id = 1, Name = "Mark Brown" };
            Student student2 = new Student(2, "Ann Brown");
            AddMark(student1, "Programing 1", 2, 80);
            AddMark(student1, "Programing 2", 4, 90);
            AddMark(student1, "Programing 3", 6, 70);
            AddMark(student2, "Programing 1", 2, 80);
            AddMark(student2, "Programing 2", 4, 110);
            AddMark(student2, "Programing 3", 6, 70);
            Console.WriteLine($"{student1.Name} has GPA {student1.GPA:f2} with following marks:");
            foreach (var grade in student1.Marks)
            {

                Console.WriteLine($"\t{grade}");
            }
            Console.WriteLine($"{student2.Name} has GPA {student2.GPA:f2} with following marks:");
            foreach (var grade in student2.Marks)
            {
                Console.WriteLine($"\t{grade}");
            }
            student2.SaveAsText("student.txt");
        }
        private static void AddMark(Student student, string courseName,
        int creditNumber, int grade)
        {
            try
            {
                student.AddMark(courseName, creditNumber, grade);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
