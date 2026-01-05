using System;

namespace Dotnet.Code
{
    public class BulkDiscounter
    {
        private const double COST_FIRST_1000 = 2.25;
        private const double COST_NEXT_2000 = 2.00;
        private const double COST_REST_RED = 1.5;
        private const double COST_REST_GREEN = 1.3;

        public static double GetVolumeDiscount(BalloonOrder order)
        {
            //Note: you must reuse the provided partial implementation above without changing it
            //Hint 1: first 1000 balloons sold at 2.25 per item
            //Hint 2: next 2000 balloons sold at 2.00 per item
            //Hint 3.1: all remaining balloons charged at 1.50 per item - when order is for RED balloons
            //Hint 3.1: all remaining balloons charged at 1.30 per item - when order is for GREEN balloons
            //Hint 4: open the integrated terminal and run the command "gradle test" to execute all tests

            double sum = 0;
            int items = order.Count;
            String colour = order.Colour;

            //your implementation goes here
            if (items <= 1000)
            {
                sum = items * COST_FIRST_1000;
            }
            else if (items <= 3000)
            {
                sum = 1000 * COST_FIRST_1000 + (items - 1000) * COST_NEXT_2000;
            }
            else if (colour == "RED")
            {
                sum = 1000 * COST_FIRST_1000 + 2000 * COST_NEXT_2000 + (items - 3000) * COST_REST_RED;
            }
            else
            {
                sum = 1000 * COST_FIRST_1000 + 2000 * COST_NEXT_2000 + (items - 3000) * COST_REST_GREEN;
            }
            return sum;
        }
    }
}
