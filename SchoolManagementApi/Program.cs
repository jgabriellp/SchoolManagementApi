using System.Text.Json.Serialization;
using QuestPDF.Infrastructure;
using SchoolManagementApi.Configuration;
using SchoolManagementApi.Extensions;
using SchoolManagementApi.Infrastructure.Auth;
using SchoolManagementApi.Infrastructure.Middleware;
using SchoolManagementApi.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// QuestPDF License
QuestPDF.Settings.License = LicenseType.Community;

// Configuration
builder.Services.Configure<SuperAdminSettings>(builder.Configuration.GetSection(SuperAdminSettings.SectionName));

// Add services
builder.Services.AddMongoDb(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddTenantServices();
builder.Services.AddRepositories();
builder.Services.AddApplicationServices();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "SchoolManagement API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// CORS
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? new[] { "*" };
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy(name: "AllowSpecificOrigin",
//        builder =>
//        {
//            builder.WithOrigins("*")
//                   .AllowAnyHeader()  // Permite qualquer cabecalho na requisicao
//                   .AllowAnyMethod(); // Permite GET, POST, PUT, DELETE, etc.
//        });
//});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (allowedOrigins.Contains("*"))
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        else
            policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
    });
});

var app = builder.Build();

// Seed SuperAdmin & create admin DB indexes
await SeedSuperAdmin(app.Services);
await CreateAdminIndexes(app.Services);

// Middleware pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<TenantResolutionMiddleware>();

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

app.Run();

static async Task SeedSuperAdmin(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var superAdminRepo = scope.ServiceProvider.GetRequiredService<ISuperAdminRepository>();

    var email = config["SuperAdmin:DefaultEmail"];
    var password = config["SuperAdmin:DefaultPassword"];

    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        return;

    var existing = await superAdminRepo.GetByEmailAsync(email);
    if (existing != null)
        return;

    var admin = new SchoolManagementApi.Models.Admin.SuperAdminUser
    {
        FullName = "Super Admin",
        Email = email,
        PasswordHash = PasswordHasher.Hash(password)
    };

    await superAdminRepo.CreateAsync(admin);
    Console.WriteLine($"[Seed] SuperAdmin created: {email}");
}

static async Task CreateAdminIndexes(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var indexManager = scope.ServiceProvider.GetRequiredService<SchoolManagementApi.Infrastructure.MongoDb.MongoDbIndexManager>();
    var adminContext = scope.ServiceProvider.GetRequiredService<SchoolManagementApi.Infrastructure.MongoDb.MongoDbContext>();
    await indexManager.CreateAdminIndexesAsync(adminContext.Database);
}
