using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SchoolManagementApi.Configuration;
using SchoolManagementApi.Infrastructure.Auth;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Repositories.Admin;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Repositories.Tenant;
using SchoolManagementApi.Services;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMongoDb(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoDbSettings>(configuration.GetSection(MongoDbSettings.SectionName));
        services.AddSingleton<MongoDbContext>();
        services.AddScoped<TenantMongoDbFactory>();
        services.AddSingleton<MongoDbIndexManager>();
        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()!;
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        services.AddAuthentication(options =>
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
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddSingleton<JwtTokenGenerator>();
        return services;
    }

    public static IServiceCollection AddTenantServices(this IServiceCollection services)
    {
        services.AddScoped<TenantContext>();
        services.AddScoped<TenantService>();
        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // Admin repositories (singleton-friendly since MongoDbContext is singleton)
        services.AddScoped<ISuperAdminRepository, SuperAdminRepository>();
        services.AddScoped<ISchoolRepository, SchoolRepository>();

        // Tenant repositories (scoped per request)
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAcademicYearRepository, AcademicYearRepository>();
        services.AddScoped<ICurriculumAreaRepository, CurriculumAreaRepository>();
        services.AddScoped<ISubjectRepository, SubjectRepository>();
        services.AddScoped<IClassRepository, ClassRepository>();
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IGradeRepository, GradeRepository>();
        services.AddScoped<IDevelopmentReportRepository, DevelopmentReportRepository>();

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISchoolService, SchoolService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAcademicYearService, AcademicYearService>();
        services.AddScoped<ICurriculumService, CurriculumService>();
        services.AddScoped<IClassService, ClassService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IGradeService, GradeService>();
        services.AddScoped<IDevelopmentReportService, DevelopmentReportService>();
        services.AddSingleton<PdfGenerationService>();

        return services;
    }
}
