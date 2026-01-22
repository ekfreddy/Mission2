// See https://aka.ms/new-console-template for more information

using System;

namespace Mission2Assignment
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // 1. Ask the user for input
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.WriteLine("How many dice rolls would you like to simulate?");

            // 2. Read the input safely
            // We use int.Parse to turn the text "1000" into the number 1000.
            int numberOfRolls = int.Parse(Console.ReadLine());

            // 3. Create the "Chef" (the second class)
            DiceSimulator ds = new DiceSimulator();

            // 4. Ask the "Chef" to roll the dice 1000 times
            // This returns an array with the results.
            int[] results = ds.SimulateRolls(numberOfRolls);

            // 5. Print the Header
            Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine("Total number of rolls = " + numberOfRolls + ".");
            Console.WriteLine(); // Just an empty line for spacing

            // 6. The Histogram Loop
            // We start at i = 2 because you can't roll a 0 or 1 with two dice.
            // We go up to 12.
            for (int i = 2; i <= 12; i++)
            {
                // Step A: Get the count (how many times did we roll this number?)
                int count = results[i];

                // Step B: Calculate the percentage
                // CRITICAL: We put (double) in front to force decimal math.
                // If we don't do this, 5 / 100 becomes 0.
                double percentage = ((double)count / numberOfRolls) * 100;

                // Step C: Print the label number (e.g. "2: ")
                Console.Write(i + ": ");

                // Step D: Print the asterisks
                // We run a small loop equal to the percentage number.
                for (int j = 0; j < percentage; j++)
                {
                    Console.Write("*");
                }

                // Step E: Go to the next line
                Console.WriteLine();
            }

            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
    }
}