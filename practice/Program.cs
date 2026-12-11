class Employee
{
    public string Name {get; set;}= string.Empty;
    protected decimal Salary{get; set;}
    private int _id{get; set;}

    public Employee(string name, decimal salary, int id)
    {
        Name = name;
        Salary = salary;
        _id = id;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Salary: {Salary}");
        Console.WriteLine($"ID: {_id}");
    }
}

class Developer : Employee
{
    public string ProgrammingLanguage {get; set;} = string.Empty;
    public Developer(string name, decimal salary, int id, string programmingLanguage): base(name, salary, id)
    {
        ProgrammingLanguage = programmingLanguage;
    }
    public void DisplayDeveloperInfo()
    {
        base.DisplayInfo(); // base can call derived class's methods. And it is used to call derived class's constructor
        Console.WriteLine($"Language: {ProgrammingLanguage}");

    }
}

namespace MyApplication
{
    class Program
    {
        static void Main()
        {
            var developer = new Developer("Ali", 5000m, 101, "C#");
            developer.DisplayInfo();
        }
    }
}