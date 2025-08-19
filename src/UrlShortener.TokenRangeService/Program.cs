using UrlShortener.TokenRangeService;
using UrlShortener.TokenRangeService.Data;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register repository
builder.Services.AddScoped<ITokenRangeRepository>(provider =>
{
    string? connectionString = builder.Configuration.GetConnectionString(name: "DefaultConnection");
    return new TokenRangeRepository(connectionString!);
});

// Register TokenRangeManager as scoped service
builder.Services.AddScoped<TokenRangeManager>();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.MapGet(pattern: "/", () => "TokenRanges Service");

app.MapGet(pattern: "/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow });

app.MapPost(pattern: "/assign", async (AssignTokenRangeRequest request, TokenRangeManager manager) =>
    {
        TokenRangeResponse range = await manager.AssignRangeAsync(request.Key);
        return range;
    });

app.Run();

