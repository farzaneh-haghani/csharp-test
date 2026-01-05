using System;
using Xunit;
using Dotnet.Code;

namespace DotnetTest
{
    public class BulkDiscounterTest
    {

        [Fact]
        public void GetVolumeDiscount_2500Balloons_ReturnsCorrectDiscountedPrice()
        {
            //arrange
            BalloonOrder order1 = new BalloonOrder(2500);
            BalloonOrder order2 = new BalloonOrder("RED", 2500);
            BalloonOrder order3 = new BalloonOrder("GREEN", 2500);
            double expected = 5250;

            //act
            double cost1 = BulkDiscounter.GetVolumeDiscount(order1);
            double cost2 = BulkDiscounter.GetVolumeDiscount(order2);
            double cost3 = BulkDiscounter.GetVolumeDiscount(order3);

            //assert
            Assert.Equal(expected, cost1);
            Assert.Equal(expected, cost2);
            Assert.Equal(expected, cost3);
        }

        // [Fact(Skip="Remove to run test")]
        [Fact]
        public void GetVolumeDiscount_4000RedBalloons_ReturnsCorrectDiscountedPrice()
        {
            //arrange
            BalloonOrder order = new BalloonOrder("RED", 4000);
            double expected = 7750;

            //act
            double cost = BulkDiscounter.GetVolumeDiscount(order);

            //assert
            Assert.Equal(expected, cost);
        }

        // [Fact(Skip="Remove to run test")]
        [Fact]
        public void GetVolumeDiscount_4000GreenBalloons_ReturnsCorrectDiscountedPrice()
        {
            //arrange
            BalloonOrder order = new BalloonOrder("GREEN", 4000);
            double expected = 7550;

            //act
            double cost = BulkDiscounter.GetVolumeDiscount(order);

            //assert
            Assert.Equal(expected, cost);
        }

        // [Fact(Skip="Remove to run test")]
        [Fact]
        public void GetVolumeDiscount_4000GreenLowercaseBalloons_ReturnsCorrectDiscountedPrice()
        {
            //arrange
            BalloonOrder order = new BalloonOrder("green", 4000);
            double expected = 7550;

            //act
            double cost = BulkDiscounter.GetVolumeDiscount(order);

            //assert
            Assert.Equal(expected, cost);
        }

        // [Fact(Skip="Remove to run test")]
        [Fact]
        public void GetVolumeDiscount_1000NullColourBalloons_ReturnsCorrectDiscountedPriceForRedBalloons()
        {
            //arrange
            BalloonOrder order = new BalloonOrder(null, 1000);
            double expected = 2250;

            //act
            double cost = BulkDiscounter.GetVolumeDiscount(order);

            //assert
            Assert.Equal(expected, cost);
        }

        // [Fact(Skip="Remove to run test")]
        [Fact]
        public void GetVolumeDiscount_1000InvalidColourBalloons_ReturnsCorrectDiscountedPriceForRedBalloons()
        {
            //arrange
            BalloonOrder order = new BalloonOrder("YELLOW", 1000);
            double expected = 2250;

            //act
            double cost = BulkDiscounter.GetVolumeDiscount(order);

            //assert
            Assert.Equal(expected, cost);
        }

    }
}