addressMenu:
Console.Clear();
Console.WriteLine("==== Welcoe my Geometry Gru project ===");
Console.WriteLine("1. SimpleCalculations");
Console.WriteLine("2. Shapies");


Console.Write("Select an option (1 or 2): "); 
int choice = int.Parse(Console.ReadLine());

string exitProject;

if (choice == 1)
{
    Console.Clear();
    Console.WriteLine("=== Simple calculations ====");

    double numberOne, numberTwo;
    char operation;
    Console.Write("Enter first number: ");
    numberOne = double.Parse(Console.ReadLine());
    Console.Write("Enter first number: ");
    numberTwo = double.Parse(Console.ReadLine());
    Console.WriteLine("\n+ -> addation");
    Console.WriteLine("- -> subtraction");
    Console.WriteLine("* -> multiplication");
    Console.WriteLine("/ -> division");
    Console.Write("% -> modulus");

    Console.Write("Enter operation: ");
    operation = char.Parse(Console.ReadLine());


    switch (operation)
    {
        case '+':
            Console.WriteLine($"{numberOne} + {numberTwo} = {numberOne + numberTwo}");
            break;
        case '-':
            Console.WriteLine($"{numberOne} - {numberTwo} = {numberOne - numberTwo}");
            break;
        case '*':
            Console.WriteLine($"{numberOne} * {numberTwo} = {numberOne * numberTwo}");
            break;
        case '/':
            Console.WriteLine($"{numberOne} / {numberTwo} = {numberOne / numberTwo}");
            break;
        case '%':
            Console.WriteLine($"{numberOne} % {numberTwo} = {numberOne % numberTwo}");
            break;
        default:
            Console.WriteLine("Invalid operation selected.");
            break;
    }
    Console.Write("]\nCommand chose to exit(y/n): ");
    exitProject = Console.ReadLine();

    if (exitProject.ToLower() == "n" || exitProject.ToLower() == "no")
    {
        goto addressMenu;

    }
}
else if (choice == 2)

    Console.Clear();
    Console.WriteLine("=== Shapies ====");
    Console.WriteLine("1. Rectangle");
    Console.WriteLine("2. Tryingle");
    Console.WriteLine("3. Square");
    Console.Write("Select an option (1, 2 or 3): ");
    int shapeChoice = int.Parse(Console.ReadLine());
    if (shapeChoice == 1)
    {
        Console.Write(@"

     -------------
     |            |
     |            |
     -------------");

    }
    else if (shapeChoice == 2)
    {
        Console.WriteLine(@"

         / \
        /   \
       /     \
       -------");

    }
    else if (shapeChoice == 3)
    {
        Console.WriteLine(@"
     -------------
     |            |
     |            |
     -------------");
    }
    Console.Write("]\nCommand chose to exit(y/n): ");
    exitProject = Console.ReadLine();

    if (exitProject.ToLower() == "n" || exitProject.ToLower() == "no")
    {
        goto addressMenu;
    }
