using Xunit;
using Moq;
using Harbor;
using FluentValidation;
public class ProductTests
{
    [Fact]
    public async Task InvalidPriceNeverSaved()
    {
        var repo = new Mock<IProductRepository>();
        await Assert.ThrowsAsync<ValidationException>(() => new ProductService(repo.Object, new ProductRules()).Save(new("Pen", "P", -1, 1), "user"));
        repo.VerifyNoOtherCalls();
    }
    [Fact]
    public void NormalizesSku()
    {
        var item = new Product("me"); item.Revise(" Pen ", "pen-1", 1, 2); Assert.Equal("PEN-1", item.Sku);
    }
    [Fact]
    public async Task ControllerReturnsProduct()
    {
        var service = new Mock<IProductService>(); var p = new Product("me");
        service.Setup(s => s.Get(p.Id)).ReturnsAsync(p);
        Assert.Same(p, await new ProductsController(service.Object).Get(p.Id));
    }
}
