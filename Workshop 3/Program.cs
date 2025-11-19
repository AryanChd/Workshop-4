using System;

class Program
{
    static void Main(string[] args)
    {
        // Student objects
        Student s1 = new Student();
        s1.name = "Aryan";
        s1.age = 16;
        s1.address = "Kathmandu";

        Student s2 = new Student();
        s2.name = "Bishal";
        s2.age = 17;
        s2.address = "Pokhara";

        Console.WriteLine("Student 1:");
        Console.WriteLine(s1.name + " " + s1.age + " " + s1.address);

        Console.WriteLine("\nStudent 2:");
        Console.WriteLine(s2.name + " " + s2.age + " " + s2.address);

        Console.WriteLine("\nSchool Name: " + Student.schoolName);


        // Calculator usage
        Calculator c = new Calculator();
        c.PrintWelcome();

        int sum = c.Add(10, 20);
        Console.WriteLine("Addition: " + sum);

        int mul1 = c.Multiply(5, 4);
        int mul2 = c.Multiply(10); // default value
        Console.WriteLine("Mul 1: " + mul1);
        Console.WriteLine("Mul 2: " + mul2);


        // Parameter usage
        Parameter pd = new Parameter();

        int value = 20;
        pd.Increase(ref value); // ref example
        Console.WriteLine("Increased Value: " + value);

        pd.GetFullName(out string fullName); // out example
        Console.WriteLine("Full Name: " + fullName);

        int totalSum = pd.SumAll(1, 2, 3, 4, 5); // params
        Console.WriteLine("Sum of All: " + totalSum);


        // Player objects
        Player p1 = new Player(); // default constructor
        Player p2 = new Player("Ronaldo", 10, 95); // parameterized

        Console.WriteLine("\nPlayer 1:");
        Console.WriteLine(p1.playerName + " " + p1.level + " " + p1.health);

        Console.WriteLine("\nPlayer 2:");
        Console.WriteLine(p2.playerName + " " + p2.level + " " + p2.health);


        // Enum example
        Console.Write("Enter a day: ");
        string day = Console.ReadLine().ToLower();

        DayType type;

        if (day == "friday" || day == "saturday")
            type = DayType.Weekend;
        else
            type = DayType.Weekday;

        Console.WriteLine("It is: " + type);


        // Record example
        Book b1 = new Book("Harry Potter", "J.K. Rowling", 999);

        Book b2 = b1 with { title = "LOTR", price = 1200 };

        Console.WriteLine("\nBook 1:");
        Console.WriteLine(b1);

        var (title, author, price) = b2;
        Console.WriteLine("\nBook 2 (Deconstructed):");
        Console.WriteLine(title);
        Console.WriteLine(author);
        Console.WriteLine(price);


        //Task 6: Debugging

        // TryParse + percentage
        Console.Write("Enter marks: ");
        int.TryParse(Console.ReadLine(), out int marks);

        Console.Write("Enter total: ");
        int.TryParse(Console.ReadLine(), out int total);

        // Breakpoint 1 here
        double percentage = (double)marks / total * 100;
        // Breakpoint 2 here

        Console.WriteLine("Percentage: " + percentage);

        // Why is the output incorrect ? 
        // Output is incorrect beacause Because marks and total are both integers so marks / total performs integer division and removes decimals.

        // How can we correct the program?
        // We can correct the program by casting either marks or total to double before division to ensure floating-point division.


    }
}
