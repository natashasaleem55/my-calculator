namespace CalculatorProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Basic Calculator";

            Console.WriteLine("=================================");
            Console.WriteLine("       BASIC C# CALCULATOR");
            Console.WriteLine("=================================");

            Console.Write("Enter First Number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Second Number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\nChoose an Operation:");
            Console.WriteLine("1. Addition (+)");
            Console.WriteLine("2. Subtraction (-)");
            Console.WriteLine("3. Multiplication (*)");
            Console.WriteLine("4. Division (/)");
            Console.WriteLine("5. Modulus (%)");

            Console.Write("\nEnter your choice (1-5): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Result = " + (num1 + num2));
                    break;

                case 2:
                    Console.WriteLine("Result = " + (num1 - num2));
                    break;

                case 3:
                    Console.WriteLine("Result = " + (num1 * num2));
                    break;

                case 4:
                    if (num2 != 0)
                        Console.WriteLine("Result = " + (num1 / num2));
                    else
                        Console.WriteLine("Error! Division by zero is not allowed.");
                    break;

                case 5:
                    Console.WriteLine("Result = " + (num1 % num2));
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }

            Console.WriteLine("\nThank you for using the calculator!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
