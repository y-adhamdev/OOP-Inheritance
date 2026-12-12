abstract class Person
{
    public string Name =  string.Empty;
    public int Age;

    public Person(string name, int age){
        Name = name;
        Age = age;
    }
}

abstract class Employee : Person
{
    public decimal Salary;

    public Employee(string name, int age, decimal salary):base(name, age)
    {
        Salary = salary;
    }

    public abstract void Work();
}

class Developer : Employee
{
    public string ProgrammingLanguage = string.Empty;
    public Developer(string name, int age, decimal salary, string progLanguage):base(name, age, salary)
    {
        ProgrammingLanguage = progLanguage;
    }

    public override void Work()
    {
        System.Console.WriteLine("He works as a Developer!");
    }
    
}

class Manager: Employee
{
    public int TeamSize;
    public Manager(string name, int age, decimal salary, int teamSize):base(name, age, salary)
    {
        TeamSize = teamSize;
    }
    public override void Work()
    {
        System.Console.WriteLine("He works as a Manager!");
    }
}

namespace MyApplication
{
    class Program
    {
        static void Main()
        {
            Employee developer = new Developer("Ali", 19, 50000m, "C#");
            Employee manager = new Manager("Anna", 21, 4000m, 25);

            Employee[] employees = [developer, manager];
            foreach (Employee employe in employees)
            {
                employe.Work();
            }
        }
    }
}