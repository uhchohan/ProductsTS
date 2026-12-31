using Harbor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
public class ProductRepository(Database db) : IProductRepository
{
    public Task<List<Product>> List() => db.Products.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    public async Task<Product?> Find(Guid id) => await db.Products.FindAsync(id);
    public async Task Commit(Product product, bool create, bool delete = false)
    {
        if (create) db.Products.Add(product);
        if (delete) db.Products.Remove(product);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { throw new InvalidChange("Product changed. Reload and try again."); }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 }) { throw new InvalidChange("This SKU is already in use."); }
    }
}
