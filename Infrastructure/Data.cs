using Harbor;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
public class Account : IdentityUser
{
    public string DisplayName { get; set; } = "";
    public Access Access { get; set; }
    public Member ToMember() => new(Id, DisplayName, Email!, Access.ToString());
}
public class Database(DbContextOptions<Database> options) : IdentityDbContext<Account>(options)
{
    public DbSet<Product> Products => Set<Product>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        var p = builder.Entity<Product>();
        p.Property(x => x.Price).HasPrecision(12, 2);
        p.Property(x => x.Name).HasMaxLength(100);
        p.Property(x => x.Sku).HasMaxLength(32);
        p.HasIndex(x => x.Sku).IsUnique();
        p.HasOne<Account>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.SetNull);
    }
}
public class Repository(UserManager<Account> users) : IDirectory
{
    public async Task<List<Member>> All() => (await users.Users.AsNoTracking().OrderBy(x => x.DisplayName).ToListAsync()).ConvertAll(x => x.ToMember());
    public async Task<Member?> Find(string id) => (await users.FindByIdAsync(id))?.ToMember();
    static void Check(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidChange(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
    async Task<Account> Required(string id) => await users.FindByIdAsync(id) ?? throw new KeyNotFoundException();
    public async Task<Member> Save(string? id, string name, string email, Access role, string? password)
    {
        var a = id == null ? new Account() : await Required(id);
        a.DisplayName = name; a.Email = a.UserName = email; a.Access = role;
        a.SecurityStamp = Guid.NewGuid().ToString();
        Check(id == null ? await users.CreateAsync(a, password!) : await users.UpdateAsync(a));
        return a.ToMember();
    }
    public async Task Delete(string id) => Check(await users.DeleteAsync(await Required(id)));
}

