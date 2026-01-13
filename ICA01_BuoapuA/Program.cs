using System;
using System.Runtime.Remoting.Messaging;
using System.Threading;

namespace ICA01_BuoapuA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Title text shown at the top of the console
            string title = "ICA01 - Array Generation and Search (Buoapu)";
            
            int consoleWidth = Console.WindowWidth;
            int leftPadding = (consoleWidth - title.Length) / 2;
            // Print centered title
            Console.WriteLine($"{new string(' ' , leftPadding) + title};");
            Console.WriteLine(" ");
            // Declare variables used later
            int[] arrayOfInt;
            bool isValid;
            int valueToSearch;
            string response;
            // Ask user for array size (must be between 10 and 100)
            int sizeOfArray = GetValue("Enter the size of the array you want to generate (10 - 100) ? ", 10, 100);
            // Create the array but without elements
            arrayOfInt = new int[sizeOfArray];

            // Ask user for min/max range and return them as a tuple
            (int min, int max) = GetRange();

            // Generate an array of random ints of length sizeOfArray in [min, max]
            arrayOfInt = GenerateArrray(sizeOfArray, min, max);
            
            // Show the generated numbers
            DisplayArray(arrayOfInt);
            // Outer loop: keeps running as long as user answers "Y"
            do
            {
                // Inner loop: keep asking until a valid integer is entered
                do
                {
                    Console.Write($"Enter the value to be searched for ({min} , {max})");
                    isValid = int.TryParse(Console.ReadLine(), out valueToSearch);

                } while (!isValid);
                int occurence = CountOccurences(arrayOfInt, valueToSearch);

                Console.WriteLine($"The number of occurence is {occurence}");
                // Ask user if they want to search again (must be Y or N)

                do
                { 
                    Console.Write($"Do you want to search for another value. (Y/N)");
                     response = Console.ReadLine().ToUpper();
                    isValid = response == "Y" || response == "N";
                    if (!isValid)
                    {
                        Console.WriteLine("Invalid input. Please enter Y or N.");
                    }
                } while (!isValid);
            } while (response == "Y");
            
            Console.Write("Press any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Prompts the user for an integer between min and max (inclusive).
        /// Keeps prompting until valid input is entered.
        /// </summary>
        static int GetValue(string prompt, int min, int max)
        {
            int value;
            bool isValid;
            do
            {
                Console.Write(prompt);
                isValid = int.TryParse(Console.ReadLine(), out value) && value <= max && value >= min;
                if (!isValid)
                {
                    Console.WriteLine($"Invalid input. Please enter an integer between ({min} and {max}).");
                }
            } while (!isValid);
            return value;

        }

        /// <summary>
        /// Gets a valid (min, max) range from the user.
        /// Ensures max > min.
        /// Returns the pair as a tuple.
        /// </summary>
        static (int, int) GetRange()
        {
            bool isValid;
            int max;
            int min;
            do
            {
                
                 min = GetValue("Enter the minimum value: ", 0 , 100);
                max = GetValue("Enter the maximum value: ", 0, 100);
                isValid = max > min;
                if (!isValid)
                {
                    Console.WriteLine("Invalid input. Maximum must be greater than Minimum.");
                }
            } while (!isValid);
            return (min, max);
        }
        /// <summary>
        /// Generates an array of random integers.
        /// numGenerated = size of array
        /// lowerLimit..upperLimit inclusive
        /// </summary>
        static int[] GenerateArrray(int numGenerated, int lowerLimit, int upperLimit)
        {
            Random random = new Random();
            int[] numbers = new int[numGenerated];
            for (int i = 0; i < numGenerated; i++)
            {
                numbers[i] = random.Next(lowerLimit, upperLimit +1 );
            }
            return numbers;
        }
        /// <summary>
        /// Prints all values in the array to the console.
        /// </summary>
        static void DisplayArray(int[] numbers)
        {
            Console.Write($"The values generated are :");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"{numbers[i]}  , ");
            }
            Console.WriteLine();
        }
        /// <summary>
        /// Counts how many times intVariable appears in arrayInt.
        /// </summary>
        static int CountOccurences(int[] arrayInt, int intVariable)
        {
            int occurences = 0;
            for (int i = 0; i < arrayInt.Length; i++)
            {
                if (arrayInt[i] == intVariable)
                {
                    occurences++;
                }

            }
            return occurences;
        }
    }
}
