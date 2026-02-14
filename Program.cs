namespace COMP003A.Assignment5;

class Program
{
    static void PutIntroduction()
    {
        Console.WriteLine("Welcome to the Program Organizer!");
    }
    static int DoCalculation(int value)
    {
        return 2*value;
    }
    static void Main()
    {
        PutIntroduction();
        do
        {
            /* Prompt for name and number */
            Console.Write("\nEnter your name: ");
            string name = Console.ReadLine();
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());
            
            /* Perform calculation */
            int result = DoCalculation(number);
            
            /* Show calculation result */
            Console.WriteLine($"\nCalculated result: {result}");
            if (result > 10)
            {
                Console.WriteLine("The result is greater than 10.");
            }
            else
            {
                Console.WriteLine("The result is 10 or less.");
            }
            
            /* Ask if should run again */
            Console.Write("\nWould you like to run the program again? (y/n): ");
        } while (Console.ReadLine().ToUpper().StartsWith("Y"));

        Console.WriteLine("\nProgram ended.");
    }
}