class Employee(string name)
{
    public string Name{get;} = name;
}

class Developer : Employee
{
    public string ProgrammingLanguage = string.Empty;
    public Developer(string name, string programmingLanguge):base(name)
    {
        ProgrammingLanguage = programmingLanguge;
    }
}

class Manager : Employee
{
    public int TeamSize;

    public Manager(string name, int teamSize):base(name)
    {
        TeamSize = teamSize;
    }
}

class Program
{
    static void Main()
    {
        Employee[] employees = 
        [
            new Developer("Ali", "C#"),
            new Manager("Anna", 5),
            new Developer("Husan", "Python"),
            new Manager("John", 7),
            new Developer("Forever", "Java")
        ];

        // foreach(Employee employee in employees)
        // {
        //     if(employee is Developer developer)
        //     {
        //         Console.WriteLine("Name: " + developer.Name);
        //         Console.WriteLine("Language: " + developer.ProgrammingLanguage);
        //     }
        // }

        // foreach(Employee employee in employees)
        // {
        //     Developer? developer = employee as Developer;

        //     if(developer != null)
        //     {
        //         Console.WriteLine("Name: " + developer.Name);
        //         Console.WriteLine("Language: " + developer.ProgrammingLanguage);
        //     }
        // }

        foreach(Employee employee in employees)
        {
            Manager? manager = employee as Manager;

            if(manager != null)
            {
                Console.WriteLine("Name: " + manager.Name);
                Console.WriteLine("Team size: " + manager.TeamSize);
            }
        }

        // foreach(Employee employee in employees)
        // {
        //    if(employee is Manager manager)
        //     {
        //         Console.WriteLine("Name: " + manager.Name);
        //         Console.WriteLine("Team size: " + manager.TeamSize);
        //     }
        // }

    }
}