using System;

namespace NguyenDucDuy_2131200069_Lab1
{
    public class Program
    {
        static void Main(string[] args)
        {
            var running = true;
            /* Check if running is true then still run
             * if false then stop */
            while (running)
            {
                // Print Menu option
                Console.WriteLine("\n==== Menu ====\n"
                    + "Choose option:\n"
                    + "1. Exit\n"
                    + "2. Print string\n"
                    + "3. Sum of 2 numbers\n"
                    + "4. Swap 2 numbers\n"
                    + "5. Classify student score\n"
                    + "6. Print month information\n"
                    + "7. Sum of number from 1 → n\n");

                var option = int.Parse(Console.ReadLine());

                // Check if option in range 1 → 7
                if (1 <= option && option <= 7)
                {
                    // Base on option input, case corresponding to it will be execute
                    switch (option)
                    {
                        case 1:
                            Console.WriteLine("Exiting...");
                            running = false;
                            break;
                        case 2:
                            Console.WriteLine("Enter a string:");
                            var line = Console.ReadLine();
                            Console.WriteLine(line);
                            break;
                        case 3:
                            Console.WriteLine("Enter number A & B:");
                            var numberA = int.Parse(Console.ReadLine());
                            var numberB = int.Parse(Console.ReadLine());
                            var sum = AddTwoNumbers(numberA, numberB);
                            Console.WriteLine(sum);
                            break;
                        case 4:
                            Console.WriteLine("Enter number A & B:");
                            var firstNumber = int.Parse(Console.ReadLine());
                            var secondNumber = int.Parse(Console.ReadLine());
                            SwapNumbers(firstNumber, secondNumber);
                            break;
                        case 5:
                            Console.WriteLine("Enter student score:");
                            var score = double.Parse(Console.ReadLine());
                            Classification(score);
                            break;
                        case 6:
                            Console.WriteLine("Enter month in number type:");
                            var month = int.Parse(Console.ReadLine());
                            PrintMonthInfo(month);
                            break;
                        case 7:
                            Console.WriteLine("Enter n:");
                            var n = int.Parse(Console.ReadLine());
                            SumToN(n);
                            break;
                    }
                }
                else { Console.WriteLine("Invalid option, must in range 1 → 7."); }
            }
        }

        static int AddTwoNumbers(int numberA, int numberB)
        {
            // Return sum of numberA and numberB
            return numberA + numberB;
        }

        static void SwapNumbers(int numberA, int numberB)
        {
            Console.WriteLine("Before swap: A = " + numberA + ", B = " + numberB);
            /* Use a temporary variable "temp" for saving numberA's number
             * then save numberA as numberB
             * and numberB as temp(which saved numberA's number) */
            int temp = numberA;
            numberA = numberB;
            numberB = temp;
            Console.WriteLine("After swap: A = " + numberA + ", B = " + numberB);
        }

        static void Classification(double averageScore)
        {
            string characterScore = "";

            // Check averageScore in each range for classify their rank
            if (90.0 <= averageScore && averageScore <= 100.0)
            {
                characterScore = "Excellent";
            }
            else if (80.0 <= averageScore && averageScore <= 89.0)
            {
                characterScore = "Good";
            }
            else if (70.0 <= averageScore && averageScore <= 79.0)
            {
                characterScore = "Fair";
            }
            else { characterScore = "Average"; }

            Console.WriteLine(characterScore);
        }

        static void PrintMonthInfo(int month)
        {
            // Validate if month in range 1-12
            if (1 <= month && month <= 12)
            {
                // Print month name and their days depends on month number
                switch (month)
                {
                    case 1:
                        Console.WriteLine("January - Have 31 days.");
                        break;
                    case 2:
                        Console.WriteLine("February - Have 28/29 days.");
                        break;
                    case 3:
                        Console.WriteLine("March - Have 31 days.");
                        break;
                    case 4:
                        Console.WriteLine("April - Have 30 days.");
                        break;
                    case 5:
                        Console.WriteLine("May - Have 31 days.");
                        break;
                    case 6:
                        Console.WriteLine("June - Have 30 days.");
                        break;
                    case 7:
                        Console.WriteLine("July - Have 31 days.");
                        break;
                    case 8:
                        Console.WriteLine("August - Have 31 days.");
                        break;
                    case 9:
                        Console.WriteLine("September - Have 30 days.");
                        break;
                    case 10:
                        Console.WriteLine("October - Have 31 days.");
                        break;
                    case 11:
                        Console.WriteLine("November - Have 30 days.");
                        break;
                    case 12:
                        Console.WriteLine("December - Have 31 days.");
                        break;
                }
            }
            else { Console.WriteLine("The month input is invalid"); }
        }

        static void SumToN(int n)
        {
            // Check if n>0
            if (n > 0)
            {
                // Use loop to calculate sum from 1 to n
                int sum = 0;
                for (int i = 1; i <= n; i++)
                {
                    sum += i;
                }

                Console.WriteLine(sum);
            }
        }
    }
}
