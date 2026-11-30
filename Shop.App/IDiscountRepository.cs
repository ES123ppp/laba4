namespace Shop.App;

public interface IDiscountRepository
{
    decimal GetBaseDiscount(string customerId);
}

public class DiscountRepository : IDiscountRepository
{
    public decimal GetBaseDiscount(string customerId)
    {
        return customerId == "vip" ? 15 : 5;
    }
}
