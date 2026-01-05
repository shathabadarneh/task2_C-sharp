using System;

namespace OrangeTrainingTask2
{
    class Program
    {
        static void Main(string[] args)
        {
            bool stayInTask2 = true;

            while (stayInTask2)
            {
                Console.WriteLine("\n======================================");
                Console.WriteLine("       ORANGE TRAINING - TASK 2       ");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Question 1: Number Counter (Even/Odd)");
                Console.WriteLine("2. Question 2: Grade Classifier");
                Console.WriteLine("3. Question 3: Simple Calculator");
                Console.WriteLine("4. Exit Task 2");
                Console.Write("\nSelect a question to run (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ExecuteQuestion1();
                        break;
                    case "2":
                        ExecuteQuestion2();
                        break;
                    case "3":
                        ExecuteQuestion3();
                        break;
                    case "4":
                        stayInTask2 = false;
                        Console.WriteLine("Exiting Task 2.");
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please select 1, 2, 3, or 4.");
                        break;
                }
            }
        }

        // --- QUESTION 1: Even/Odd Logic ---
        static void ExecuteQuestion1()
        {
            Console.WriteLine("\n--- Question 1: Processing 10 Numbers ---");
            int evenCount = 0;
            int oddCount = 0;

            for (int i = 1; i <= 10; i++)
            {
                Console.Write($"Enter number {i} (0 to stop): ");
                // Convert input to integer
                if (int.TryParse(Console.ReadLine(), out int num))
                {
                    if (num == 0) // Stop condition
                    {
                        Console.WriteLine("Zero entered. Stopping this loop.");
                        break;
                    }

                    if (num < 0) // Skip condition
                    {
                        Console.WriteLine("Negative number detected. Skipping...");
                        continue;
                    }

                    // Count logic
                    if (num % 2 == 0) evenCount++;
                    else oddCount++;
                }
            }
            Console.WriteLine($"Results -> Even Numbers: {evenCount}, Odd Numbers: {oddCount}");
        }

        // --- QUESTION 2: Grade Validation ---
        static void ExecuteQuestion2()
        {
            Console.WriteLine("\n--- Question 2: Student Grade Classifier ---");
            Console.Write("Enter grade (0-100): ");
            int grade;

            // Loop for validation: keep asking if grade is out of range
            while (!int.TryParse(Console.ReadLine(), out grade) || grade < 0 || grade > 100)
            {
                Console.Write("Invalid range! Please enter a grade between 0 and 100: ");
            }

            // Determine letter using If-Else
            string result;
            if (grade >= 90) result = "A";
            else if (grade >= 80) result = "B";
            else if (grade >= 70) result = "C";
            else if (grade >= 60) result = "D";
            else result = "F";

            Console.WriteLine($"The grade is: {result}");
        }

        // --- QUESTION 3: Calculator with Loop ---
        static void ExecuteQuestion3()
        {
            while (true)
            {
                Console.WriteLine("\n--- Question 3: Simple Math Calculator ---");

                Console.Write("Choose operation (+, -, *, /): ");
                char op = Console.ReadKey().KeyChar;
                Console.WriteLine(); // New line for formatting

                Console.Write("Enter first number: ");
                double n1 = double.Parse(Console.ReadLine());

                Console.Write("Enter second number: ");
                double n2 = double.Parse(Console.ReadLine());

                // Perform math using Switch-Case
                switch (op)
                {
                    case '+': Console.WriteLine($"Result: {n1} + {n2} = {n1 + n2}"); break;
                    case '-': Console.WriteLine($"Result: {n1} - {n2} = {n1 - n2}"); break;
                    case '*': Console.WriteLine($"Result: {n1} * {n2} = {n1 * n2}"); break;
                    case '/':
                        if (n2 != 0) Console.WriteLine($"Result: {n1} / {n2} = {n1 / n2}");
                        else Console.WriteLine("Error: Cannot divide by zero.");
                        break;
                    default: Console.WriteLine("Unknown Operation."); break;
                }

                // Check if user wants to continue
                Console.Write("Do you want to perform another calculation? (y/n): ");
                char choice = Console.ReadKey().KeyChar;
                Console.WriteLine();

                if (choice == 'n' || choice == 'N')
                {
                    break; // Exit the calculator loop
                }
            }
        }
    }
}