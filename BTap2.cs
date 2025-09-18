using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01_02
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age}";
        }
        class Program
        {
            static void Main(string[] args)
            {
                List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "An", Age = 15 },
            new Student { Id = 2, Name = "Tuan", Age = 16 },
            new Student { Id = 3, Name = "Binh", Age = 17 },
            new Student { Id = 4, Name = "Anh", Age = 18 },
            new Student { Id = 5, Name = "Huy", Age = 19 },
        };
                Console.WriteLine("a) Toan bo danh sach hoc sinh:");
                foreach (var s in students)
                    Console.WriteLine(s);
                Console.WriteLine();

                var age15to18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
                Console.WriteLine("b) Hoc sinh co tuoi tu 15 đen 18:");
                foreach (var s in age15to18)
                    Console.WriteLine(s);
                Console.WriteLine();

                var startWithA = students.Where(s => !string.IsNullOrEmpty(s.Name) && s.Name.Trim().StartsWith("A", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine("c) Hoc sinh co ten bat đau bang chu 'A':");
                foreach (var s in startWithA)
                    Console.WriteLine(s);
                Console.WriteLine();

                var totalAge = students.Sum(s => s.Age);
                Console.WriteLine($"d) Tong tuoi cua tat ca hoc sinh: {totalAge}");
                Console.WriteLine();

                var maxAge = students.Max(s => s.Age);
                var oldestStudents = students.Where(s => s.Age == maxAge);
                Console.WriteLine($"e) Hoc sinh co tuoi lon nhat (Age = {maxAge}):");
                foreach (var s in oldestStudents)
                    Console.WriteLine(s);
                Console.WriteLine();

                var sortedByAge = students.OrderBy(s => s.Age).ToList();
                Console.WriteLine("f) Danh sach hoc sinh sau khi sap xep theo tuoi tang dan:");
                foreach (var s in sortedByAge)
                    Console.WriteLine(s);
                Console.WriteLine();
            }
        }
    }
}
