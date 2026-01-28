using System.Text;
using Application.Services.Contracts.FindingContracts;
using Application.Services.Contracts.InfrastructureContracts;
using Application.Services.Contracts.UserManagementContracts;
using Application.Services.FindigServices;
using Application.Services.InfrastructureServices;
using Application.Services.UserManagementServices;
using Domain.Aggregates.FindingAggregates;
using Domain.Aggregates.ProductAggregates;
using Domain.Aggregates.UserManagementAggregates;
using EFCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RepositoryDesignPattern.Frameworks.Abstracts;
using RepositoryDesignPattern.Frameworks.Bases;
using RepositoryDesignPattern.Services;

var builder = WebApplication.CreateBuilder(args);
var key = builder.Configuration["Jwt:Key"]; // store secret in appsettings.json
var issuer = builder.Configuration["Jwt:Issuer"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});

#region [- EF Service Configuration -]
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MarketplaceDBContext>(c => c.UseSqlServer(connectionString));
#endregion

#region [- Identity Service Configuration -]
builder.Services.AddIdentity<User, Role>().AddEntityFrameworkStores<MarketplaceDBContext>();
builder.Services.Configure<IdentityOptions>(c =>
{
    c.Password.RequireDigit = false;
    c.Password.RequireNonAlphanumeric = false;
    c.Password.RequiredLength = 3;
    c.Password.RequireUppercase = false;
    c.Password.RequireLowercase = false;
}
);
#endregion

builder.Services.AddControllers();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IFindingTypeService, FindingTypeService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOrderDetailService, OrderDetailService>();
builder.Services.AddScoped<IOrderService, OrderService>();

#region [- Repository Lifetime Configuration -]
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<IRepository<Product, int>>(sp => sp.GetRequiredService<ProductRepository>());
builder.Services.AddScoped<IRepository<Comment, int>, CommentRepository>();
builder.Services.AddScoped<IRepository<FindingType, int>, FindingTypeRepository>();
builder.Services.AddScoped<IRepository<User, string>, UserRepository>();
builder.Services.AddScoped<IRepository<OrderDetail, int>, OrderDetailRepository>();
builder.Services.AddScoped<IRepository<Order, int>, OrderRepository>();

#endregion

#region [- FindingTypeService -]
builder.Services.AddScoped<IProductService, ProductService>()
.AddTransient(provider => new Lazy<IRepository<Comment, int>>(provider.GetRequiredService<IRepository<Comment, int>>));
builder.Services.AddScoped<IUserService, UserService>()
.AddTransient(provider => new Lazy<IRepository<Comment, int>>(provider.GetRequiredService<IRepository<Comment, int>>));
#endregion

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5500") // your frontend origin
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // important
    });
});
var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors("AllowFrontend"); // must be BEFORE authentication
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
