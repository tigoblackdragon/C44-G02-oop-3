using oop3;

class Program
{
    static void Main()
    {
        Employee[] EmpArr = new Employee[3];

        EmpArr[0] = new Employee(1, "Ali", Gender.M, SecurityLevel.DBA, 25000, new HireDate(10, 1, 2020));
        EmpArr[1] = new Employee(2, "Sara", Gender.F, SecurityLevel.Guest, 8000, new HireDate(5, 6, 2022));
        EmpArr[2] = new Employee(3, "Omar", Gender.M, SecurityLevel.Developer | SecurityLevel.Secretary | SecurityLevel.DBA, 30000, new HireDate(12, 3, 2019));

        Console.WriteLine("Unsorted Employees:\n");
        foreach (var emp in EmpArr)
        {
            Console.WriteLine(emp);
        }

        Console.WriteLine("\nSorted by Hire Date:\n");
        Array.Sort(EmpArr, (a, b) => a.HireDate.CompareTo(b.HireDate));
        foreach (var emp in EmpArr)
        {
            Console.WriteLine(emp);
        }

        // Boxing/Unboxing: Happens in CompareTo when value types (structs) are boxed to interface
        Console.WriteLine("\nBoxing occurs during CompareTo calls on struct HireDate (3 comparisons = 3 boxing operations)");
    }
}
