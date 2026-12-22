using InventoryDispatch.API.Configurations;
using InventoryDispatch.API.Data;
using InventoryDispatch.API.Interfaces.Auth;
using InventoryDispatch.API.Interfaces.Dashboard;
using InventoryDispatch.API.Interfaces.Inventories;
using InventoryDispatch.API.Interfaces.Inventory;
using InventoryDispatch.API.Interfaces.Master;
using InventoryDispatch.API.Interfaces.Orders;
using InventoryDispatch.API.Interfaces.Packaging;
using InventoryDispatch.API.Interfaces.Products;
using InventoryDispatch.API.Interfaces.Returns;
using InventoryDispatch.API.Interfaces.Users;
using InventoryDispatch.API.Repositories.Dashboard;
using InventoryDispatch.API.Repositories.Inventory;
using InventoryDispatch.API.Repositories.Master;
using InventoryDispatch.API.Repositories.Orders;
using InventoryDispatch.API.Repositories.Packaging;
using InventoryDispatch.API.Repositories.Products;
using InventoryDispatch.API.Repositories.Returns;
using InventoryDispatch.API.Repositories.Users;
using InventoryDispatch.API.Services.Auth;
using InventoryDispatch.API.Services.Dashboard;
using InventoryDispatch.API.Services.Inventory;
using InventoryDispatch.API.Services.Master;
using InventoryDispatch.API.Services.Orders;
using InventoryDispatch.API.Services.Packaging;
using InventoryDispatch.API.Services.Products;
using InventoryDispatch.API.Services.Returns;
using InventoryDispatch.API.Services.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

var jwtSettings =
    builder.Configuration.GetSection("Jwt").Get<JwtSettings>();

// Development CORS policy for Flutter Web
builder.Services.AddCors(options =>
{
    options.AddPolicy("FlutterWeb", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings!.Issuer,

                ValidAudience = jwtSettings.Audience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Key))
            };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<IProductSkuRepository, ProductSkuRepository>();
builder.Services.AddScoped<IProductSkuService, ProductSkuService>();

builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

builder.Services.AddScoped<IPackagingInventoryRepository, PackagingInventoryRepository>();
builder.Services.AddScoped<IPackagingInventoryService, PackagingInventoryService>();

builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();
builder.Services.AddScoped<IStockMovementService, StockMovementService>();

builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();

builder.Services.AddScoped<IChannelRepository, ChannelRepository>();
builder.Services.AddScoped<IChannelService, ChannelService>();

builder.Services.AddScoped<IPackagingChannelReservationRepository, PackagingChannelReservationRepository>();
builder.Services.AddScoped<IPackagingChannelReservationService, PackagingChannelReservationService>();

builder.Services.AddScoped<IChannelSkuMappingRepository, ChannelSkuMappingRepository>();
builder.Services.AddScoped<IChannelSkuMappingService, ChannelSkuMappingService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContextService, UserContextService>();

builder.Services.AddScoped<IReturnReasonRepository, ReturnReasonRepository>();
builder.Services.AddScoped<IReturnReasonService, ReturnReasonService>();

builder.Services.AddScoped<IReturnRepository, ReturnRepository>();
builder.Services.AddScoped<IReturnService, ReturnService>();

// =========================================================
// ORDERS
// =========================================================

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<OrderReservationService>();

builder.Services.AddScoped<
    IOrderItemReservationRepository,
    OrderItemReservationRepository>();

builder.Services.AddScoped<
    IOrderItemReservationService,
    OrderItemReservationService>();

builder.Services.AddScoped<IOrderDispatchService, OrderDispatchService>();

builder.Services.AddScoped<
    IOrderCancellationService,
    OrderCancellationService>();

builder.Services.AddScoped<
    IOrderProcessingService,
    OrderProcessingService>();

builder.Services.AddScoped<
    IOrderCompletionService,
    OrderCompletionService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Token only"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Apply CORS policy for Flutter Web before authentication/authorization
app.UseCors("FlutterWeb");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();