namespace Harbor;

public class Product
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = "";
    public string Sku { get; private set; } = "";
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public string? OwnerId { get; private set; } = "";
    private Product() { }
    public Product(string ownerId) { OwnerId = ownerId; }
    public void Revise(string name, string sku, decimal price, int stock)
    {
        if (price < 0 || stock < 0) throw new InvalidChange("Price and stock must be nonnegative.");
        Name = name.Trim(); Sku = sku.Trim().ToUpperInvariant(); Price = price; Stock = stock;
    }
}
public interface IProductRepository
{
    Task<List<Product>> List();
    Task<Product?> Find(Guid id);
    Task Commit(Product product, bool create, bool delete = false);
}

