using System;

// 1. INTERFACE
// Defines the methods that every class implementing IPayable must provide.
interface IPayable
{
    double CalculateSalary();
    void PrintPaySlip();
}

// 2. BASE CLASS
// Employee implements IPayable and provides the common employee information.
class Employee : IPayable
{
    protected int empID;
    protected string empName;

    // Parameterized constructor initializes the employee's ID and name.
    public Employee(int empID, string empName)
    {
        this.empID = empID;
        this.empName = empName;
    }

    // virtual allows derived classes to provide their own salary calculation.
    public virtual double CalculateSalary()
    {
        return 5000;
    }

    // virtual allows derived classes to customize the payslip.
    public virtual void PrintPaySlip()
    {
        Console.WriteLine("Employee ID: " + empID);
        Console.WriteLine("Employee Name: " + empName);
    }
}

// 3. FULL-TIME EMPLOYEE
// Inherits from Employee. This is one branch of hierarchical inheritance.
class FullTimeEmployee : Employee
{
    private double monthlyBonus;

    public FullTimeEmployee(int empID, string empName, double monthlyBonus)
        : base(empID, empName) // base passes the ID and name to the Employee constructor.
    {
        this.monthlyBonus = monthlyBonus;
    }

    // override replaces the inherited salary calculation.
    public override double CalculateSalary()
    {
        return base.CalculateSalary() + monthlyBonus; // Adds the bonus to the base salary.
    }

    public override void PrintPaySlip()
    {
        base.PrintPaySlip(); // Reuses the ID and name printing from Employee.
        Console.WriteLine("Employee Type: Full-Time");
        Console.WriteLine("Monthly Bonus: " + monthlyBonus);
        Console.WriteLine("Total Salary: " + CalculateSalary());
    }
}

// 4. PART-TIME EMPLOYEE
// Also inherits from Employee, forming the second branch of hierarchical inheritance.
class PartTimeEmployee : Employee
{
    private int hoursWorked;
    private double hourlyRate;

    public PartTimeEmployee(int empID, string empName, int hoursWorked, double hourlyRate)
        : base(empID, empName) // Calls the Employee constructor.
    {
        this.hoursWorked = hoursWorked;
        this.hourlyRate = hourlyRate;
    }

    // Calculates salary using hours worked multiplied by hourly rate.
    public override double CalculateSalary()
    {
        return hoursWorked * hourlyRate;
    }

    public override void PrintPaySlip()
    {
        base.PrintPaySlip(); // Reuses the parent class's employee details.
        Console.WriteLine("Employee Type: Part-Time");
        Console.WriteLine("Hours Worked: " + hoursWorked);
        Console.WriteLine("Hourly Rate: " + hourlyRate);
        Console.WriteLine("Total Salary: " + CalculateSalary());
    }
}

// 5. BONUS CALCULATOR
// Method overloading means using the same method name with different parameter signatures.
class BonusCalculator
{
    // Overload 1: One parameter.
    public double ComputeBonus(double salary)
    {
        return salary * 0.10;
    }

    // Overload 2: Same parameter count, but a different parameter type (int instead of double).
    public double ComputeBonus(int salary)
    {
        return salary * 0.15;
    }

    // Overloads 3 and 4: Same parameter types, but in a different order.
    public double ComputeBonus(double salary, int percentage)
    {
        return salary * percentage / 100;
    }

    public double ComputeBonus(int percentage, double salary)
    {
        return salary * percentage / 100;
    }
}

// 6. MAIN PROGRAM
class Program
{
    static void Main(string[] args)
    {
        // Create one full-time employee and one part-time employee.
        FullTimeEmployee fullTime = new FullTimeEmployee(101, "Abebe", 2000);
        PartTimeEmployee partTime = new PartTimeEmployee(102, "Kebede", 80, 100);

        Console.WriteLine("===== FULL-TIME EMPLOYEE PAYSLIP =====");
        fullTime.PrintPaySlip();

        Console.WriteLine();

        Console.WriteLine("===== PART-TIME EMPLOYEE PAYSLIP =====");
        partTime.PrintPaySlip();

        Console.WriteLine();

        // POLYMORPHISM: base-class references hold derived-class objects.
        // The overridden method belonging to the actual object is called at runtime.
        Employee emp1 = fullTime;
        Employee emp2 = partTime;

        Console.WriteLine("===== POLYMORPHISM =====");
        Console.WriteLine("Full-Time Salary: " + emp1.CalculateSalary());
        Console.WriteLine("Part-Time Salary: " + emp2.CalculateSalary());

        Console.WriteLine();

        // METHOD OVERLOADING: each call selects an overload based on its arguments.
        BonusCalculator bonus = new BonusCalculator();

        Console.WriteLine("===== BONUS CALCULATIONS =====");
        Console.WriteLine("10% Bonus: " + bonus.ComputeBonus(10000.0));
        Console.WriteLine("15% Bonus: " + bonus.ComputeBonus(10000));
        Console.WriteLine("20% Bonus: " + bonus.ComputeBonus(10000.0, 20));
        Console.WriteLine("25% Bonus: " + bonus.ComputeBonus(25, 10000.0));

        Console.ReadLine();
    }
}
