using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Serilog;
using SMS.Application.DTOs.Academic;
using SMS.Application.DTOs.Auth;
using SMS.Application.Facades.Academic;
using SMS.Application.Interfaces.Repositories;
using SMS.Application.Interfaces.Repositories.Academic;
using SMS.Application.Interfaces.Services;
using SMS.Application.Interfaces.Services.Academic;
using SMS.Application.Validators;
using SMS.Application.Validators.Academic;
using SMS.Infrastructure.Interceptors;
using SMS.Infrastructure.Persistence;
using SMS.Infrastructure.Repositories;
using SMS.Infrastructure.Repositories.Academic;
using SMS.Infrastructure.Services;
using MediatR;
using SMS.Application.Facades;
using SMS.Application.Features.SystemSettings.Commands;
using SMS.Application.Features.SystemSettings.Queries;
using SMS.Application.Interfaces.Repositories.Auth;
using SMS.Application.Interfaces.Repositories.Settings;
using SMS.Application.Interfaces.Services.Auth;
using SMS.Infrastructure.Repositories.Settings;
using SMS.Infrastructure.UnitOfWork;
using System.Text;

namespace SMS.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        // DB
        services.AddDbContext<AppDbContext>((sp, opts) =>
        {
            var cs = config.GetConnectionString("DefaultConnection");
            opts.UseSqlServer(cs);
            opts.AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>());
        });

        // Repositories / UoW
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Auth repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IUserTenantRepository, UserTenantRepository>();
        services.AddScoped<ILinkingCodeRepository, LinkingCodeRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        // Auth services
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITenantSeederService, TenantSeederService>();
        services.AddScoped<IAuthFacade, AuthFacade>();

        // Academic repositories
        services.AddScoped<IAcademicYearRepository, AcademicYearRepository>();
        services.AddScoped<ITermRepository, TermRepository>();
        services.AddScoped<IGradeStageRepository, GradeStageRepository>();
        services.AddScoped<IGradeLevelRepository, GradeLevelRepository>();
        services.AddScoped<IClassSectionRepository, ClassSectionRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IParentRepository, ParentRepository>();
        services.AddScoped<IAdmissionApplicationRepository, AdmissionApplicationRepository>();
        services.AddScoped<IStudentDocumentRepository, StudentDocumentRepository>();
        services.AddScoped<IParentStudentLinkRepository, ParentStudentLinkRepository>();

        // Academic facade
        services.AddScoped<IAcademicFacade, AcademicFacade>();

        // System settings repositories
        services.AddScoped<ISystemSettingRepository, SystemSettingRepository>();
        services.AddScoped<IOfficialHolidayRepository, OfficialHolidayRepository>();

        // File storage
        services.AddScoped<IFileStorageService, FileStorageService>();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(UpdateSystemSettingsCommand).Assembly));

        // FluentValidation validators registered manually (avoids package version ambiguity)
        services.AddScoped<IValidator<InstitutionRegisterRequestDto>, InstitutionRegisterRequestValidator>();
        services.AddScoped<IValidator<SelfRegisterRequestDto>, SelfRegisterRequestValidator>();
        services.AddScoped<IValidator<LoginRequestDto>, LoginRequestValidator>();
        services.AddScoped<IValidator<CreateAcademicYearRequest>, CreateAcademicYearValidator>();
        services.AddScoped<IValidator<UpdateAcademicYearRequest>, UpdateAcademicYearValidator>();
        services.AddScoped<IValidator<CreateTermRequest>, CreateTermValidator>();
        services.AddScoped<IValidator<UpdateTermRequest>, UpdateTermValidator>();
        services.AddScoped<IValidator<CreateGradeStageRequest>, CreateGradeStageValidator>();
        services.AddScoped<IValidator<UpdateGradeStageRequest>, UpdateGradeStageValidator>();
        services.AddScoped<IValidator<CreateGradeLevelRequest>, CreateGradeLevelValidator>();
        services.AddScoped<IValidator<UpdateGradeLevelRequest>, UpdateGradeLevelValidator>();
        services.AddScoped<IValidator<CreateClassSectionRequest>, CreateClassSectionValidator>();
        services.AddScoped<IValidator<UpdateClassSectionRequest>, UpdateClassSectionValidator>();
        services.AddScoped<IValidator<CreateStudentRequest>, CreateStudentValidator>();
        services.AddScoped<IValidator<UpdateStudentRequest>, UpdateStudentValidator>();
        services.AddScoped<IValidator<CreateParentRequest>, CreateParentValidator>();
        services.AddScoped<IValidator<UpdateParentRequest>, UpdateParentValidator>();
        services.AddScoped<IValidator<CreateAdmissionApplicationRequest>, CreateAdmissionApplicationValidator>();
        services.AddScoped<IValidator<UpdateAdmissionApplicationRequest>, UpdateAdmissionApplicationValidator>();

        // System settings validators
        services.AddScoped<IValidator<UpdateSystemSettingsCommand>, UpdateSystemSettingsValidator>();
        services.AddScoped<IValidator<CreateOfficialHolidayCommand>, CreateOfficialHolidayValidator>();

        // Tenant context (request-scoped)
        services.AddScoped<ITenantContext, TenantContext>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // Audit interceptor
        services.AddScoped<AuditSaveChangesInterceptor>();

        // Database seeder (runs on startup)
        services.AddHostedService<DatabaseSeeder>();

        // Redis
        var redisConn = config["Redis:ConnectionString"] ?? "localhost:6379";
        services.AddStackExchangeRedisCache(opts => opts.Configuration = redisConn);
        services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(_ => StackExchange.Redis.ConnectionMultiplexer.Connect(redisConn));

        // Auth
        var jwtKey = config["Jwt:Key"] ?? "dev-secret-key-change-me";
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
                opts.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization(opts =>
        {
            opts.AddPolicy("Settings.Manage", policy => policy.RequireRole("Admin"));
        });

        // Swagger
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "SMS API", Version = "v1" });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header
            });
        });

        services.AddHttpContextAccessor();

        return services;
    }
}





