using System;

namespace Dotnet.Code
{
    public class BalloonOrder
    {
        private String colour = "RED";
        private int count = 0;

        public BalloonOrder(int count) : this("RED", count)
        {
        }

        public BalloonOrder(String? colour, int count)
        {
            if (colour == null)
            {
                colour = "RED";
            }
            else
            {
                colour = colour.ToUpper();
            }

            if (!(colour.Equals("RED") || colour.Equals("GREEN")))
            {
                colour = "RED";
            }

            this.colour = colour;
            this.count = count;
        }

        public String Colour
        {
            get { return colour; }
        }

        public int Count
        {
            get { return count; }
        }
    }
}
