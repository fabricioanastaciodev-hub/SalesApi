using Sales.Domain.Exceptions;

namespace Sales.Domain.Services
{
    public static class DiscountCalculator
    {
        public static decimal Calculate(int quantity, decimal unitPrice)
        {
            if (quantity > 20)
                throw new DomainException(
                    "Maximum quantity per product is 20.");

            if (quantity >= 10)
                return quantity * unitPrice * 0.20m;

            if (quantity >= 4)
                return quantity * unitPrice * 0.10m;

            return 0;
        }
    }
}
