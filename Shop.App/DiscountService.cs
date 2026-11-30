namespace Shop.App;

public class DiscountService
{
    private readonly IDiscountRepository _repository;
    private readonly IClock _clock;

    
    public DiscountService(IDiscountRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public decimal CalculateDiscount(string customerId, decimal orderTotal)
    {
        
        if (string.IsNullOrWhiteSpace(customerId))
            throw new ArgumentException("Customer ID is required.", nameof(customerId));
        if (orderTotal < 0)
            throw new ArgumentOutOfRangeException(nameof(orderTotal), "Order total cannot be negative.");

        decimal discount = _repository.GetBaseDiscount(customerId);

        
        if (orderTotal > 1000)
            discount += 10;
        else if (orderTotal > 500)
            discount += 5;

        
        if (_clock.Now.DayOfWeek == DayOfWeek.Friday)
            discount += 5;

        return Math.Clamp(discount, 0, 50);
    }
}