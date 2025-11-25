using System;
using System.Data;

namespace Adu
{
    class Adu1
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Person person1 = new Person() { Name = "Q", Id = 1};

            Person person2 = new Person();
            person2.Name = "T";
            person2.Id = 2;

            Console.WriteLine($"Person 1: {person1.Name} - {person1.Id} - {person1.Age()}");
            Console.WriteLine($"Person 2: {person2.Name} - {person2.Id} - {person2.Age()}");

            Console.ReadKey();
        }
    }

    class Person
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public int Age()
        {
            return 10;
        }
    }
}


