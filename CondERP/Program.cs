using CondERP.Authentication.Services;
using CondERP.Common.Services.Session;
using CondERP.Data;
using CondERP.Domains.Companies.Customers.Services;
using CondERP.Domains.Companies.Suppliers.Services;
using CondERP.Domains.Notifications.Services;
using CondERP.Domains.Orders.Buys.Dtos;
using CondERP.Domains.Orders.Buys.Services;
using CondERP.Domains.Orders.Buys.Validators;
using CondERP.Domains.Orders.Production.Dtos;
using CondERP.Domains.Orders.Production.Services;
using CondERP.Domains.Orders.Production.Validators;
using CondERP.Domains.Orders.Sales.Services;
using CondERP.Domains.Personnel.Users.Models;
using CondERP.Domains.Personnel.Users.Services;
using CondERP.Domains.Stock.Organics.Dtos;
using CondERP.Domains.Stock.Organics.Services;
using CondERP.Domains.Stock.Organics.Validators;
using CondERP.Domains.Stock.Packaging.Services;
using CondERP.Domains.Stock.Products.Dtos;
using CondERP.Domains.Stock.Products.Services;
using CondERP.Domains.Stock.Products.Validators;
using CondERP.Events;
using CondERP.Events.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Load configurations from different sources.
builder.Configuration.AddEnvironmentVariables();

// Configure Serilog for logging.
builder.Logging.ClearProviders();
builder.Host.UseSerilog((context, services, config) =>
  config
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
);

// Register application services.
ConfigureServices(builder.Services, builder.Configuration);

// Downgrade Kestrel to HTTP/1.1
builder.WebHost.ConfigureKestrel(options =>
{
  options.ConfigureEndpointDefaults(lo => lo.Protocols = HttpProtocols.Http1);
});

// Build application.
WebApplication app = builder.Build();

// Configure middleware.
ConfigureMiddleware(app);

// Seed default Administrator user.
await DataSeeder.SeedDefaultAdministratorUserAsync(app.Services, app.Lifetime.ApplicationStopping);

// Run application async.
await RunApplicationAsync(app);

void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
  // Localization.
  services.AddLocalization();
  CultureInfo[] supportedCultures =
  [
    new("en-US"),
    new("pt-BR")
  ];
  services.Configure<RequestLocalizationOptions>(options =>
  {
    options.DefaultRequestCulture = new RequestCulture("en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
  });

  // FluentValidation.
  services
    .AddTransient<IValidator<BuyPutDto>, BuyPutDtoValidator>()
    .AddTransient<IValidator<OrganicPostDto>, OrganicPostDtoValidator>()
    .AddTransient<IValidator<ProductPostDto>, ProductPostDtoValidator>()
    .AddTransient<IValidator<ProductionPostDto>, ProductionPostDtoValidator>();

  // Database (SQL Server).
  services.AddDbContextPool<DataContext>(options =>
    options.UseSqlServer(
      configuration.GetConnectionString("Default"),
      sqlOptions =>
      {
        sqlOptions.EnableRetryOnFailure(
          maxRetryCount: configuration.GetValue<int>("Database:Retry:MaxRetryCount"),
          maxRetryDelay: TimeSpan.FromSeconds(configuration.GetValue<int>("Database:Retry:MaxRetryDelay")),
          errorNumbersToAdd: null
        );
      }
    ).ConfigureWarnings(warnings =>
      warnings.Log(
        (RelationalEventId.ConnectionOpened, LogLevel.Information),
        (RelationalEventId.ConnectionError, LogLevel.Error),
        (RelationalEventId.CommandExecuted, LogLevel.Information),
        (RelationalEventId.CommandError, LogLevel.Error)
      )
    )
  );

  // Controllers.
  services
    .AddControllers()
    .AddJsonOptions(options =>
    {
      options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
      options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
      options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

  // Password hasher service.
  services.AddScoped<IPasswordHasher<UserModel>, PasswordHasher<UserModel>>();

  // Session context.
  services.AddHttpContextAccessor();
  services.AddScoped<ISessionContext, SessionContext>();

  // Application domains.
  services
    .AddScoped<IAuthenticationService, AuthenticationService>()
    .AddScoped<IBuyService, BuyService>()
    .AddScoped<ICustomerService, CustomerService>()
    .AddScoped<ICustomerGetterService, CustomerGetterService>()
    .AddScoped<INotificationService, NotificationService>()
    .AddScoped<IOrganicService, OrganicService>()
    .AddScoped<IOrganicGetterService, OrganicGetterService>()
    .AddScoped<IPackagingService, PackagingService>()
    .AddScoped<IPackagingGetterService, PackagingGetterService>()
    .AddScoped<IProductService, ProductService>()
    .AddScoped<IProductGetterService, ProductGetterService>()
    .AddScoped<IProductionService, ProductionService>()
    .AddScoped<ISaleService, SaleService>()
    .AddScoped<ISupplierService, SupplierService>()
    .AddScoped<ISupplierGetterService, SupplierGetterService>()
    .AddScoped<IUserService, UserService>()
    .AddScoped<IUserGetterService, UserGetterService>();

  // Domain event dispatcher.
  services
    .AddScoped<IDomainEventDispatcher, DomainEventDispatcher>()
    .AddScoped<IDomainEventHandler<DomainEvent>, DomainEventHandler>();

  // JWT authentication.
  services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
      options.TokenValidationParameters = new()
      {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = configuration["Jwt:Issuer"],
        ValidAudience = configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
      };

      options.Events = new()
      {
        OnMessageReceived = context =>
        {
          string? token = context.Request.Cookies["auth_token"];

          if (!string.IsNullOrEmpty(token))
            context.Token = token;

          return Task.CompletedTask;
        }
      };
    });

  // CORS policy.
  services.AddCors(options =>
    options.AddPolicy(
      "CorsPolicy",
      builder =>
      {
        builder
          .WithOrigins("https://localhost:5200")
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials();
      }
    )
  );

  // Swagger (API documentation).
  services.AddEndpointsApiExplorer();
  services.AddSwaggerGen();
}

// Configure middleware pipeline.
void ConfigureMiddleware(WebApplication app)
{
  // Global exception handling.
  app.UseExceptionHandler(builder =>
  {
    builder.Run(async context =>
    {
      Exception? exception = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;

      if (exception == null)
      {
        Log.Error("Unhandled exception occurred but details are unavailable.");
        return;
      }

      Log.Error(exception, "Unhandled exception while processing request at {Path}", context.Request.Path);

      ProblemDetails problemDetails = new()
      {
        Status = StatusCodes.Status500InternalServerError,
        Title = "Internal server error occurred.",
        Detail = app.Environment.IsDevelopment() ? exception.ToString() : null,
        Instance = context.Request.Path
      };

      context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
      context.Response.ContentType = "application/json";
      await context.Response.WriteAsJsonAsync(problemDetails);
    });
  });

  // Enable Swagger in development.
  if (app.Environment.IsDevelopment())
  {
    app.UseSwagger();
    app.UseSwaggerUI();
  }

  // Middleware setup.
  app.UseHttpsRedirection();
  app.UseCors("CorsPolicy");
  app.UseRequestLocalization();
  app.UseAuthentication();
  app.UseAuthorization();
  app.MapControllers();
}

// Run application async pipeline.
async Task RunApplicationAsync(WebApplication app)
{
  try
  {
    Log.Information("Application is starting.");
    await app.RunAsync();
  }
  catch (Exception e)
  {
    Log.Fatal(e, "Application startup failed.");
  }
  finally
  {
    Log.Information("Application is shutting down.");
    Log.CloseAndFlush();
  }
}
