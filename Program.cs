Console.WriteLine("Enter a number (1 - 7):");
string input = Console.ReadLine();

switch (input)
{
    case "1":
        Console.WriteLine("Sunday");
        break;
    case "2":
        Console.WriteLine("Monday");
        break;
    case "3":
        Console.WriteLine("Teusday");
        break;
    case "4":
        Console.WriteLine("Wednesday");
        break;
    case "5":
        Console.WriteLine("Thursday");
        break;
    case "6":
        Console.WriteLine("Friday");
        break;
    case "7":
        Console.WriteLine("Saturday");
        break;
    default:
        Console.WriteLine("Invalid input");
        break;


}