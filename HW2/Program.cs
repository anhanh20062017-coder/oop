using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW2
{
    class Person
    {
        private string name;
        private string address;
        private double salary;

        public Person(string name, string address, double salary)
        {
            this.name = name;
            this.address = address;
            this.salary = salary;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public double Salary
        {
            get { return salary; }
            set { salary = value; }
        }

        // Function 1: Input Person information with validation
        public static Person InputPersonInfo()
        {
            Console.WriteLine("Input Information of Person");

            Console.Write("Please input name: ");
            string name = Console.ReadLine();

            Console.Write("Please input address: ");
            string address = Console.ReadLine();

            double salary;
            while (true)
            {
                Console.Write("Please input salary: ");
                string sSalary = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(sSalary))
                {
                    Console.WriteLine("You must input Salary.");
                    continue;
                }

                if (!double.TryParse(sSalary, out salary))
                {
                    Console.WriteLine("You must input digit.");
                    continue;
                }

                if (salary <= 0)
                {
                    Console.WriteLine("Salary is greater than zero");
                    continue;
                }

                break; // valid input
            }

            return new Person(name, address, salary);
        }

        // Function 2: Display Person information
        public void DisplayPersonInfo()
        {
            Console.WriteLine("Information of Person you have entered:");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Salary: {Salary}");
            Console.WriteLine();
        }

        // Function 3: Sort Person array by salary (BubbleSort)
        public static Person[] SortBySalary(Person[] persons)
        {
            try
            {
                for (int i = 0; i < persons.Length - 1; i++)
                {
                    for (int j = 0; j < persons.Length - i - 1; j++)
                    {
                        if (persons[j].Salary > persons[j + 1].Salary)
                        {
                            Person temp = persons[j];
                            persons[j] = persons[j + 1];
                            persons[j + 1] = temp;
                        }
                    }
                }
                return persons;
            }
            catch
            {
                throw new Exception("Can't Sort Person");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====Management Person Program=====");

            // Create an array of 3 persons
            Person[] persons = new Person[3];

            for (int i = 0; i < persons.Length; i++)
            {
                persons[i] = Person.InputPersonInfo();
            }

            Console.WriteLine("\nInformation of Person you have entered (unsorted):");
            foreach (var person in persons)
            {
                person.DisplayPersonInfo();
            }

            // Sort by salary
            persons = Person.SortBySalary(persons);

            Console.WriteLine("\nInformation of Person sorted by salary (ascending):");
            foreach (var person in persons)
            {
                person.DisplayPersonInfo();
            }
        }
    }
}

