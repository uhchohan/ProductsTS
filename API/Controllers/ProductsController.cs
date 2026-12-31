using Harbor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
[Authorize, ApiController, Route("api/products")]
public class ProductsController(IProductService products) : ControllerBase
{
    [HttpGet] public Task<List<Product>> List() => products.List();
    [HttpGet("{id:guid}")] public Task<Product> Get(Guid id) => products.Get(id);
    [HttpPost, Authorize(Policy = "Manage")]
    public async Task<IActionResult> Create(ProductInput input)
    {
        var p = await products.Save(input, User.Identity!.Name!);
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }
    [HttpPut("{id:guid}"), Authorize(Policy = "Manage")] public Task<Product> Update(Guid id, ProductInput input) => products.Save(input, User.Identity!.Name!, id);
    [HttpDelete("{id:guid}"), Authorize(Roles = "Admin")] public async Task<IActionResult> Delete(Guid id) { await products.Delete(id); return NoContent(); }
}
