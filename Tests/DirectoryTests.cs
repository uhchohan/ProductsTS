using Xunit;
using Moq;
using Harbor;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
public class DirectoryTests
{
    [Fact]
    public void ProtectAdmin()
    {
        var repo = new Mock<IDirectory>();
        var service = new DirectoryService(repo.Object, new Rules());
        Assert.Throws<InvalidChange>(() => { _ = service.Delete("1", "1"); });
        repo.VerifyNoOtherCalls();
    }
    [Fact]
    public async Task Lifecycle()
    {
        var db = "HarborTests" + Guid.NewGuid().ToString("N");
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseSetting("ConnectionStrings:Default", $@"Server=(localdb)\MSSQLLocalDB;Database={db};Trusted_Connection=True;TrustServerCertificate=True").UseSetting("AdminPassword", "TestOnly!123").UseSetting("AdminEmail", "admin@example.com"));
        using var c = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), HandleCookies = false });
        c.DefaultRequestHeaders.Add("X-Harbor", "1");
        async Task<string> Login(string email)
        {
            var r = await c.PostAsJsonAsync("/api/auth/login", new { email, password = "TestOnly!123" });
            r.EnsureSuccessStatusCode();
            c.DefaultRequestHeaders.Authorization = new("Bearer", (await r.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString());
            return r.Headers.GetValues("Set-Cookie").First().Split(';')[0];
        }
        try
        {
            const string url = "/api/users";
            Assert.Equal(HttpStatusCode.Unauthorized, (await c.GetAsync(url)).StatusCode);
            var input = new Input("Test", "user@example.com", "Admin", "TestOnly!123");
            (await c.PostAsJsonAsync("/api/auth/register", input)).EnsureSuccessStatusCode();
            var cookie = await Login(input.Email);
            Assert.Equal(HttpStatusCode.Forbidden, (await c.GetAsync(url)).StatusCode);
            c.DefaultRequestHeaders.Add("Cookie", cookie);
            (await c.PostAsync("/api/auth/refresh", null)).EnsureSuccessStatusCode();
            Assert.Equal(HttpStatusCode.Unauthorized, (await c.PostAsync("/api/auth/refresh", null)).StatusCode);
            const string products = "/api/products";
            var pen = new ProductInput("Pen", "P-1", 2.50m, 10);
            await Login(input.Email);
            Assert.Equal(HttpStatusCode.Forbidden, (await c.PostAsJsonAsync(products, pen)).StatusCode);
            await Login("admin@example.com");
            var added = await c.PostAsJsonAsync(products, pen);
            added.EnsureSuccessStatusCode();
            var location = added.Headers.Location!;
            Assert.Equal(HttpStatusCode.BadRequest, (await c.PostAsJsonAsync(products, pen)).StatusCode);
            (await c.PutAsJsonAsync(location, pen with { Stock = 9 })).EnsureSuccessStatusCode();
            Assert.Equal(9, (await c.GetFromJsonAsync<JsonElement>(location)).GetProperty("stock").GetInt32());
            (await c.DeleteAsync(location)).EnsureSuccessStatusCode();
            Assert.Equal(HttpStatusCode.NotFound, (await c.GetAsync(location)).StatusCode);
            var created = await c.PostAsJsonAsync(url, input with { Email = "another@example.com" });
            created.EnsureSuccessStatusCode();
            var path = created.Headers.Location!;
            (await c.PutAsJsonAsync(path, input with { Email = "updated@example.com", Role = "Member" })).EnsureSuccessStatusCode();
            Assert.Equal("Member", (await c.GetFromJsonAsync<Member>(path))!.Role);
            (await c.DeleteAsync(path)).EnsureSuccessStatusCode();
            Assert.Equal(HttpStatusCode.NotFound, (await c.GetAsync(path)).StatusCode);
        }
        finally
        {
            using var scope = factory.Services.CreateScope();
            var database = scope.ServiceProvider.GetRequiredService<Database>();
            if (Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.GetDbConnection(database.Database).Database == db) await database.Database.EnsureDeletedAsync();
        }
    }
}

