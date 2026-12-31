using FluentValidation;
namespace Harbor;

public record ProductInput(string Name, string Sku, decimal Price, int Stock);
public class ProductRules : AbstractValidator<ProductInput>
{
    public ProductRules()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Sku).NotEmpty().Matches("^[a-zA-Z0-9_-]{1,32}$").WithMessage("Use 1–32 letters, numbers, underscores or hyphens for SKU.");
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).PrecisionScale(12, 2, true);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
    }
}
public interface IProductService
{
    Task<List<Product>> List();
    Task<Product> Get(Guid id);
    Task<Product> Save(ProductInput input, string actor, Guid? id = null);
    Task Delete(Guid id);
}
public class ProductService(IProductRepository repository, IValidator<ProductInput> rules) : IProductService
{
    public Task<List<Product>> List() => repository.List();
    public async Task<Product> Get(Guid id) => await repository.Find(id) ?? throw new KeyNotFoundException();
    public async Task<Product> Save(ProductInput input, string actor, Guid? id = null)
    {
        await rules.ValidateAndThrowAsync(input);
        var item = id.HasValue ? await Get(id.Value) : new Product(actor);
        item.Revise(input.Name, input.Sku, input.Price, input.Stock);
        await repository.Commit(item, !id.HasValue); return item;
    }
    public async Task Delete(Guid id) => await repository.Commit(await Get(id), false, true);
}
