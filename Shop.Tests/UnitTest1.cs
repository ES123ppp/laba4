using Moq;
using Shop.App;
using Xunit;

namespace Shop.Tests;

public class DiscountServiceTests
{
    [Fact]
    public void CalculateDiscount_ThrowsException_WhenCustomerIdIsEmpty()
    {
        var repoMock = new Mock<IDiscountRepository>();
        var clockMock = new Mock<IClock>();
        var service = new DiscountService(repoMock.Object, clockMock.Object);

        Assert.Throws<ArgumentException>(() => service.CalculateDiscount("", 100));
    }

    [Fact]
    public void CalculateDiscount_ThrowsException_WhenOrderTotalIsNegative()
    {
        var repoMock = new Mock<IDiscountRepository>();
        var clockMock = new Mock<IClock>();
        var service = new DiscountService(repoMock.Object, clockMock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(() => service.CalculateDiscount("user1", -10));
    }

    [Theory]
    [InlineData(100, 10)]  // Скидка 10, сумма < 500
    [InlineData(600, 15)]  // Скидка 10 + 5 (сумма > 500)
    [InlineData(1500, 20)] // Скидка 10 + 10 (сумма > 1000)
    public void CalculateDiscount_AppliesOrderVolumeBonus(decimal orderTotal, decimal expectedDiscount)
    {
        var repoMock = new Mock<IDiscountRepository>();
        repoMock.Setup(r => r.GetBaseDiscount(It.IsAny<string>())).Returns(10);
        
        var clockMock = new Mock<IClock>();
        clockMock.Setup(c => c.Now).Returns(new DateTime(2024, 1, 1)); // Понедельник

        var service = new DiscountService(repoMock.Object, clockMock.Object);
        var result = service.CalculateDiscount("user1", orderTotal);

        Assert.Equal(expectedDiscount, result);
    }

    [Fact]
    public void CalculateDiscount_AddsFridayBonus()
    {
        var repoMock = new Mock<IDiscountRepository>();
        repoMock.Setup(r => r.GetBaseDiscount(It.IsAny<string>())).Returns(10);
        
        var clockMock = new Mock<IClock>();
        clockMock.Setup(c => c.Now).Returns(new DateTime(2024, 1, 5)); // Пятница

        var service = new DiscountService(repoMock.Object, clockMock.Object);
        var result = service.CalculateDiscount("user1", 100);

        Assert.Equal(15, result);
    }
}