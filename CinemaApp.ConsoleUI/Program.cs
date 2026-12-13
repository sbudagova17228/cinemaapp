namespace CinemaApp.ConsoleUI;

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Cinema App");
        Console.WriteLine("1. Exit");

        while (true)
        {
            Console.Write("\nSelect an option: ");
            var input = Console.ReadLine();

            if (input == "1")
            {
                return;
            }

            Console.WriteLine("Unknown option. Please try again.");
        }
    }
}
