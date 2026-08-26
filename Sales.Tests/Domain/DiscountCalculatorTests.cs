using Sales.Domain.Exceptions;
using Sales.Domain.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Tests.Domain
{
    public class DiscountCalculatorTests
    {
        [Fact]
        public void Should_Return_No_Discount_When_Less_Than_4_Items()
        {
            var result = DiscountCalculator.Calculate(3, 100);

            Assert.Equal(0, result);
        }

        [Fact]
        public void Should_Return_10_Percent_Discount()
        {
            var result = DiscountCalculator.Calculate(4, 100);

            Assert.Equal(40, result);
        }

        [Fact]
        public void Should_Return_20_Percent_Discount()
        {
            var result = DiscountCalculator.Calculate(10, 100);

            Assert.Equal(200, result);
        }

        [Fact]
        public void Should_Throw_When_More_Than_20_Items()
        {
            Assert.Throws<DomainException>(() =>
                DiscountCalculator.Calculate(21, 100));
        }
    }
}
