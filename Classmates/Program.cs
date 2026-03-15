using System;
using System.Text;
namespace Classmates;
class ClassmatesArray
{
    static void Main(string[] args)
    {
        string[] classmates = { "Cris", "Raine", "James", "Mario", "Charls", "Dwayne" };

        Console.WriteLine("=== Classmates Names ===");
        foreach (string name in classmates)
        {
            Console.WriteLine(name);
        }

        string[,] letters = new string[2, 3]
        {
            { "A", "B", "C" },
            { "D", "E", "F" }
        };

        Console.WriteLine("\n=== 2D Array ===");
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                Console.Write(letters[row, col] + " ");
            }
            Console.WriteLine();
        }

        string message = "hello, how are you?";

        Console.WriteLine("\n=== String Check ===");
        Console.WriteLine("Message: " + message);

        if (message.Contains("hello"))
        {
            Console.WriteLine("The message contains the string \"hello\".");
        }
        else
        {
            Console.WriteLine("The message does NOT contain the string \"hello\".");
        }

        Console.ReadKey();
    }
}