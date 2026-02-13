using System.Text;
using Kripton.Erp.Modules.Auth.Application.Services;
using Kripton.Erp.Modules.Auth.Application.Services.Interfaces;
using Kripton.Erp.Modules.Auth.Infra.Data;
using Kripton.Erp.Modules.Auth.Infra.Repositories;
using Kripton.Erp.Modules.Auth.Infra.Services;
using Kripton.Erp.Modules.Companies.Application.Services;
using Kripton.Erp.Modules.Companies.Application.Services.Interfaces;
using Kripton.Erp.Modules.Companies.Infra.Data;
using Kripton.Erp.Modules.Companies.Infra.Repositories;
using Kripton.Erp.Modules.Auth.Domain.Repositories;
using Kripton.Erp.Modules.Companies.Domain.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Add configuration sources (appsettings.* already loaded)

// Register DbContexts
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<CompaniesDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<Kripton.Erp.Modules.Clients.Infra.Data.ClientsDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<Kripton.Erp.Modules.Clients.Domain.Repositories.IClientRepository, Kripton.Erp.Modules.Clients.Infra.Repositories.ClientRepository>();
builder.Services.AddDbContext<Kripton.Erp.Modules.Products.Infra.Data.ProductsDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<Kripton.Erp.Modules.Products.Domain.Repositories.IProductRepository, Kripton.Erp.Modules.Products.Infra.Repositories.ProductRepository>();
builder.Services.AddDbContext<Kripton.Erp.Modules.Inventory.Infra.Data.InventoryDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<Kripton.Erp.Modules.Inventory.Domain.Repositories.IStockRepository, Kripton.Erp.Modules.Inventory.Infra.Repositories.StockRepository>();

// Register application services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<Kripton.Erp.Modules.Clients.Application.Services.Interfaces.IClientService, Kripton.Erp.Modules.Clients.Application.Services.ClientService>();
builder.Services.AddScoped<Kripton.Erp.Modules.Products.Application.Services.Interfaces.IProductService, Kripton.Erp.Modules.Products.Application.Services.ProductService>();
builder.Services.AddScoped<Kripton.Erp.Modules.Inventory.Application.Services.Interfaces.IInventoryService, Kripton.Erp.Modules.Inventory.Application.Services.InventoryService>();
builder.Services.AddDbContext<Kripton.Erp.Modules.Orders.Infra.Data.OrdersDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<Kripton.Erp.Modules.Orders.Domain.Repositories.IOrderRepository, Kripton.Erp.Modules.Orders.Infra.Repositories.OrderRepository>();
builder.Services.AddScoped<Kripton.Erp.Modules.Orders.Application.Services.Interfaces.IOrderService, Kripton.Erp.Modules.Orders.Application.Services.OrderService>();
// Finance / Accounts Receivable
builder.Services.AddDbContext<Kripton.Erp.Modules.Finance.Infra.Data.FinanceDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<Kripton.Erp.Modules.Finance.Domain.Repositories.IAccountsReceivableRepository, Kripton.Erp.Modules.Finance.Infra.Repositories.AccountsReceivableRepository>();
builder.Services.AddScoped<Kripton.Erp.Modules.Finance.Application.Services.Interfaces.IAccountsReceivableService, Kripton.Erp.Modules.Finance.Application.Services.AccountsReceivableService>();
builder.Services.AddScoped<Kripton.Erp.Modules.Finance.Domain.Repositories.IJournalRepository, Kripton.Erp.Modules.Finance.Infra.Repositories.JournalRepository>();
// Auth / Users
builder.Services.AddScoped<Kripton.Erp.Modules.Auth.Domain.Repositories.IUserRepository, Kripton.Erp.Modules.Auth.Infra.Repositories.UserRepository>();
builder.Services.AddDbContext<Kripton.Erp.Modules.Auth.Infra.Data.AuthDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// Email sender (SMTP) - configuration based
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

// JWT Authentication
var jwtKey = configuration["Jwt:Key"];
var jwtIssuer = configuration["Jwt:Issuer"];
var jwtAudience = configuration["Jwt:Audience"];

if (string.IsNullOrEmpty(jwtKey))
    throw new Exception("Jwt:Key is not configured in appsettings.");

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateLifetime = true,
            ClockSkew = System.TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();

    // Serve static files and enable HTTPS redirection only in Development
    app.UseStaticFiles();
    app.UseHttpsRedirection();
}
else
{
    // In Production, avoid serving static files from the app folder by default
    // and skip HTTPS redirection here (configure reverse proxy / deployment to handle HTTPS).
}
app.UseAuthentication();
app.UseAuthorization();

// Business exception middleware should run before endpoints
app.UseMiddleware<Kripton.Erp.Common.Middleware.BusinessExceptionMiddleware>();

app.MapControllers();

// Start the app. In Development, start non-blocking, open browser, then wait for shutdown.
if (app.Environment.IsDevelopment())
{
    // Start the web host
    await app.StartAsync();

    // Try to get the first bound URL (fallback to localhost:5000) and open the UI directly (index.html)
    var url = app.Urls.FirstOrDefault() ?? "http://localhost:5000";
    var uiUrl = url.TrimEnd('/') + "/index.html";

    try
    {
        // Open default browser to the frontend index page
        var psi = new System.Diagnostics.ProcessStartInfo
        {
            FileName = uiUrl,
            UseShellExecute = true
        };
        System.Diagnostics.Process.Start(psi);
    }
    catch
    {
        // Best-effort: ignore failures to open browser
    }

    // Wait until shutdown (blocks here)
    await app.WaitForShutdownAsync();
}
else
{
    app.Run();
}

// Expose Program class for WebApplicationFactory in integration tests
public partial class Program { }

