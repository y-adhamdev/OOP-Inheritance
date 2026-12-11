
class Person
{
    public string Name{get; set;}
    public int Age{get; set;}
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
    }
}

class Employee : Person
{
    public decimal Salary{get; protected set;}

    public Employee(string name, int age, decimal salary):base(name, age)
    {
        Salary = salary;
    }
    public void DisplayEmployeeInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Salary: {Salary}");
    }
}

class Developer : Employee
{
    public string ProgrammingLanguage{get; set;}

    public Developer(string name, int age, decimal salary, string programmingLanguage) : base(name, age, salary)
    {
        ProgrammingLanguage = programmingLanguage;
    }
    public void WriteCode()
    {
        Console.WriteLine("Hello World!");
    }
    public void DisplayDeveloperInfo()
    {
        base.DisplayEmployeeInfo();
        Console.WriteLine($"Programming Language: {ProgrammingLanguage}");
    }
}

namespace MyApplication
{
    class Program
    {
        static void Main()
        {
            var developer = new Developer("Ali", 19, 50000m, "C#");
            developer.WriteCode();
            developer.DisplayDeveloperInfo();
        }
    }
}