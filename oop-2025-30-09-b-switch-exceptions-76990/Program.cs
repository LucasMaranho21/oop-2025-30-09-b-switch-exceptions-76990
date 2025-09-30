// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//output the number un words using a switch statement with exceptions.
//

Random random = new Random();
int number = random.Next(1,6);

Console.WriteLine($"Generate number: {number}");

switch(number)
{
    case 1:
        Console.WriteLine("one");
        break;
    case 2: 
        Console.WriteLine("two");
        break;
    case 3:
        Console.WriteLine("three");
        break;
    case 4: 
        Console.WriteLine("four");
        break;  
    case 5: 
        Console.WriteLine("five");
        break;
    case 6: 
        Console.WriteLine("six");
        break;
    default:
        throw new Exception("number is out of range");
    
}

string result = number switch
{
    1 => "one",
    2 => "two",
    3 => "three",
    _ => "number not recognized"
};

Console.WriteLine($"Switch Expression:{result}");


Console.Write("enter a color:");

string colour = Console.ReadLine().ToLower();// normalize input
switch(colour)
{
    case "red":
    case "orange":
    case "yellow":
    case "green":
    case "blue":
    case "indigo":
    case "violet":
        Console.WriteLine($"{colour} is a color in the rainbow");
        break;

    default:
        Console.WriteLine($"{colour} is NOT a color in the rainbow.");
        break;
}
