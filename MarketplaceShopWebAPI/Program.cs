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
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RepositoryDesignPattern.Frameworks.Abstracts;
using RepositoryDesignPattern.Frameworks.Bases;
using RepositoryDesignPattern.Services;

var builder = WebApplication.CreateBuilder(args);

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
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOrderDetailService, OrderDetailService>();

#region [- Repository Lifetime Configuration -]

builder.Services.AddScoped<IRepository<Comment, int>, CommentRepository>();
builder.Services.AddScoped<IRepository<User, string>, UserRepository>();
builder.Services.AddScoped<IRepository<OrderDetail, int>, OrderDetailRepository>();

#endregion

#region [- FindingTypeService -]
builder.Services.AddScoped<IProductService, ProductService>()
.AddTransient(provider => new Lazy<IRepository<Comment, int>>(provider.GetRequiredService<IRepository<Comment, int>>));
builder.Services.AddScoped<IUserService, UserService>()
.AddTransient(provider => new Lazy<IRepository<Comment, int>>(provider.GetRequiredService<IRepository<Comment, int>>));
#endregion

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p =>
        p.AllowAnyOrigin()
         .AllowAnyMethod()
         .AllowAnyHeader());
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.MapControllers();

app.Run();