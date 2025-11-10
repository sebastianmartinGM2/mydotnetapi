using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using mydotnet.Repository.Database;
using mydotnet.Repository.Repositories;
using mydotnet.Repository.Repositories.Interfaces;
using mydotnet.Application.Services.Interfaces;
using mydotnet.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Load .env early if present so config can access vars
try
{
    if (File.Exists(Path.Combine(builder.Environment.ContentRootPath, ".env")))
    {
        DotNetEnv.Env.Load();
    }
}
catch { }

// Add services to the container.
builder.Services.AddControllers();

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(
                builder.Configuration.GetValue<string>("Cors:FrontendOrigin") ?? "http://localhost:3000"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
});

// Add health checks
builder.Services.AddHealthChecks();

// MongoDB registrations
builder.Services.AddSingleton(sp => MongoSettings.FromEnvironment());
builder.Services.AddSingleton(sp =>
{
    var settings = sp.GetRequiredService<MongoSettings>();
    return new MongoDbContext(settings);
});
builder.Services.AddScoped(typeof(IMongoRepository<>), typeof(MongoRepository<>));

// Application services (switch to EF repos later)
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    });
}

app.UseHttpsRedirection();

// Apply CORS before auth & endpoints
app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapHealthChecks("/health");

app.Run();