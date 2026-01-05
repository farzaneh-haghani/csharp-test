using System;

namespace Dotnet.Code
{
    public class Sphere
    {
        public static double GetVolume(double j)
        {
            double volume = 0;
            double fourThirds = 1.33;
            double pi = 3.14;

            //Note: you must reuse the provided partial implementation above without changing it
            //Hint 1: volume of a sphere is: 4/3*pi*radius^3
            //Hint 2: open the integrated terminal and run the command "dotnet test" to execute all tests

            //your implementation goes here
            if (j > 1000 || j == 0)
                return 0;
            if (j < 0)
                throw new ArgumentException();
            volume = fourThirds * pi * Math.Pow(j, 3);
            var volumeString = volume.ToString("#.##");
            return double.Parse(volumeString);
        }

    }
}
