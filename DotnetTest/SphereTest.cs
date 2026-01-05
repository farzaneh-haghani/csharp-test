using System;
using Xunit;
using Dotnet.Code;

namespace DotnetTest
{
    public class SphereTest
    {
        [Fact]
        public void GetVolume_PositiveRadiusOneHundred_ReturnsCorrectVolume()
        {
            //arrange
            double radius = 100;
            double expected = 4176200.00;

            //act
            double volume = Sphere.GetVolume(radius);

            //assert
            Assert.Equal(expected, volume);
        }

        // [Fact(Skip="Remove to run test")]
        [Fact]
        public void GetVolume_RadiusTenPointFive_ReturnsCorrectVolumeToTwoDecimalPlaces()
        {
            //arrange
            double radius = 10.5;
            double expected = 4834.47;

            //act
            double volume = Sphere.GetVolume(radius);

            //assert
            Assert.Equal(expected, volume);
        }

        // [Fact(Skip="Remove to run test")]
        [Fact]
        public void GetVolume_PositiveRadiusGreaterThan1000_ReturnsZeroVolume()
        {
            //hint: this tests an arbitary rule - radius > 1000 should return 0

            //arrange
            double radius = 1100;
            double expected = 0;

            //act
            double volume = Sphere.GetVolume(radius);

            //assert
            Assert.Equal(expected, volume);
        }

        // [Fact(Skip="Remove to run test")]
        [Fact]
        public void GetVolume_ZeroRadius_ReturnsZeroVolume()
        {
            //arrange
            double radius = 0;
            double expected = 0;

            //act
            double volume = Sphere.GetVolume(radius);

            //assert
            Assert.Equal(expected, volume);
        }

        // [Fact(Skip="Remove to run test")]
        [Fact]
        public void GetVolume_NegativeRadius_ThrowsIllegalArgumentException()
        {
            //arrange
            double radius = -100;

            //assert
            Assert.Throws<ArgumentException>(() => Sphere.GetVolume(radius));
        }
    }
}