namespace FunctionAssigmentV1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Everything is intentionally inside Main before refactoring to functions
            //Your job is to refactor this code to use functions for better readability and reusability.
            //Check learn on how to do this
            string name = Askname();
            int age = Askage();
            PrintUserInfo(name, age);
            IsAdult(age);
            CompareName(name, "Matti");
        }

        // Ask for name and ensure it is not empty
        private static string Askname()
        {  
            while (true)
            {
                Console.Write("Enter your name: ");
                string name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name))
                    return name;
                else
                    Console.WriteLine("Name cannot be empty.");
            }
        }

        // Ask for age and ensure it is a positive integer
        static int Askage()
        {
            int age;
            while (true)
            {
                Console.Write("Enter your age: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out age) && age > 0)
                    return age;
                else
                    Console.WriteLine("Please enter a positive integer.");
            }
        }

            // Print name and age
            static void PrintUserInfo(string name, int age)
        {
            Console.WriteLine($"Your name is {name} and your age is {age}.");

            // Check if the user is an adult
            if (age >= 18)
                Console.WriteLine("You are an adult.");
            else
                Console.WriteLine("You are not an adult.");
        }

        // Check if the user is an adult and print the result
        private static void IsAdult(int age)
        {
            if (age >= 18)
                Console.WriteLine("You are an adult.");
            else
                Console.WriteLine("You are not an adult.");
        }

        // Compare the name to another string (e.g., "Matti")
        static void CompareName(string name, string compareName)
        {
            // Comparison ignoring case
            if (name.Equals(compareName, StringComparison.OrdinalIgnoreCase))
                Console.WriteLine("Your name matches 'Matti' (case-insensitive).");

            // Exact match comparison (case-sensitive)
            if (name.Equals(compareName))
                Console.WriteLine("Your name is exactly 'Matti' (case-sensitive).");
        }
    }
}