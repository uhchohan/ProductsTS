using Harbor;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using FluentValidation;
using System.Security.Cryptography;
var b = WebApplication.CreateBuilder(args);
b.Host.UseSerilog((ctx, c) => c.MinimumLevel.Warning().WriteTo.Console());
var services = b.Services;
services.AddDbContext<Database>(o => o.UseSqlServer(b.Configuration.GetConnectionString("Default") ?? @"Server=(localdb)\MSSQLLocalDB;Database=HarborProducts;Trusted_Connection=True;TrustServerCertificate=True"));
services.AddIdentityCore<Account>(o => { o.Password.RequiredLength = 10; o.User.RequireUniqueEmail = true; }).AddEntityFrameworkStores<Database>().AddSignInManager();
services.AddScoped<IDirectory, Repository>();
services.AddScoped<IValidator<Input>, Rules>();
services.AddScoped<IUserService, DirectoryService>();
services.AddScoped<IAuthService, AuthService>();
services.AddScoped<ITokenService, TokenService>();
services.AddScoped<IProductRepository, ProductRepository>();
services.AddScoped<IValidator<ProductInput>, ProductRules>();
services.AddScoped<IProductService, ProductService>();
var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(64));
services.AddSingleton(key);
services.AddDataProtection();
services.AddAuthentication("Bearer").AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new() { ValidIssuer = "Harbor", ValidAudience = "HarborWeb", IssuerSigningKey = key, RoleClaimType = "role", NameClaimType = "sub", ClockSkew = TimeSpan.Zero };
    o.Events = new JwtBearerEvents
    {
        OnTokenValidated = async ctx =>
        {
            var user = await ctx.HttpContext.RequestServices.GetRequiredService<UserManager<Account>>().FindByIdAsync(ctx.Principal!.Identity!.Name!);
            if (user == null || user.SecurityStamp != ctx.Principal.FindFirst("stamp")?.Value) ctx.Fail("Session expired");
        }
    };
});
services.AddAuthorization(o => o.AddPolicy("Manage", p => p.RequireRole("Admin")));
services.AddControllers();
services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the token returned by POST /api/auth/login without the Bearer prefix."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
var app = b.Build();
app.UseExceptionHandler(handler => handler.Run(async ctx =>
{
    var e = ctx.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()!.Error;
    var msg = e switch { InvalidChange => e.Message, ValidationException v => v.Errors.First().ErrorMessage, KeyNotFoundException => "Record not found.", _ => "Unexpected server error." };
    await Results.Problem(detail: msg, statusCode: e is KeyNotFoundException ? 404 : e is InvalidChange or ValidationException ? 400 : 500).ExecuteAsync(ctx);
}));
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.UseDefaultFiles(); app.UseStaticFiles();
app.UseAuthentication(); app.UseAuthorization();
app.MapControllers(); app.MapFallbackToFile("index.html");
using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    await sp.GetRequiredService<Database>().Database.MigrateAsync();
    if (b.Configuration["AdminPassword"] is string password && !await sp.GetRequiredService<Database>().Users.AnyAsync())
        await sp.GetRequiredService<IUserService>().Save(new("Workspace Admin", b.Configuration["AdminEmail"] ?? "admin@example.com", "Admin", password));
}
app.Run();
public partial class Program { }


