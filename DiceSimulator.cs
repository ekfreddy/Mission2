using System;

namespace Mission2Assignment
{
    internal class DiceSimulator
    {
        // This method does the heavy lifting.
        // It takes 'numRolls' IN, and sends an 'int[]' array OUT.
        public int[] SimulateRolls(int numRolls)
        {
            // 1. Create the Random Number Generator
            Random r = new Random();

            // 2. Create the array to hold the totals.
            // IMPORTANT: We make it size 13 so we have indices 0 through 12.
            // If we made it size 12, index 12 wouldn't exist and the program would crash.
            int[] totals = new int[13];

            // 3. Roll the dice 'numRolls' times
            for (int i = 0; i < numRolls; i++)
            {
                // Roll Die 1 (1-6)
                // Note: r.Next(1, 7) gives numbers 1 to 6. The 7 is exclusive.
                int die1 = r.Next(1, 7);
                
                // Roll Die 2 (1-6)
                int die2 = r.Next(1, 7);

                // Add them together
                int sum = die1 + die2;

                // Add 1 to the correct "bucket" in our array
                totals[sum]++;
            }

            // 4. Return the full list of results back to the Program class
            return totals;
        }
    }
}