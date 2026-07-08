using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NetEscapades.Configuration.Yaml;
using SportInMe.Data.Db;
using SportInMe.Logic.Activities;
using SportInMe.Logic.Auth;
using SportInMe.Logic.Blogs;
using SportInMe.Logic.Coach;
using SportInMe.Logic.Media;
using SportInMe.Logic.Teams;
using SportInMe.Logic.Training;
using SportInMe.Logic.Workouts;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddYamlFile("appsettings.yml", optional: false, reloadOnChange: true)
    .AddYamlFile("appsettings.user.yml", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

var connStr = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default not configured");

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(connStr, npg => npg.MigrationsHistoryTable("__ef_migrations", "sport")));

builder.Services
    .AddIdentityCore<AppUser>(opt =>
    {
        opt.Password.RequireNonAlphanumeric = false;
        opt.Password.RequireUppercase = false;
        opt.Password.RequireLowercase = false;
        opt.Password.RequireDigit = false;
        opt.Password.RequiredLength = 6;
        opt.User.RequireUniqueEmail = true;
    })
    .AddRoles<AppRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key not configured");
var authBuilder = builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

if (!string.IsNullOrWhiteSpace(builder.Configuration["OAuth:Yandex:ClientId"]))
{
    authBuilder.AddYandex(opt =>
    {
        opt.ClientId = builder.Configuration["OAuth:Yandex:ClientId"]!;
        opt.ClientSecret = builder.Configuration["OAuth:Yandex:ClientSecret"] ?? "";
        opt.CallbackPath = "/api/auth/external/yandex/callback";
    });
}

if (!string.IsNullOrWhiteSpace(builder.Configuration["OAuth:VK:ClientId"]))
{
    authBuilder.AddVkontakte(opt =>
    {
        opt.ClientId = builder.Configuration["OAuth:VK:ClientId"]!;
        opt.ClientSecret = builder.Configuration["OAuth:VK:ClientSecret"] ?? "";
        opt.CallbackPath = "/api/auth/external/vk/callback";
    });
}

builder.Services.AddAuthorization();

builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<WorkoutService>();
builder.Services.AddScoped<TrainingCalendarService>();
builder.Services.AddScoped<MesocycleService>();
builder.Services.AddScoped<ActivityService>();
builder.Services.AddScoped<MetricsService>();
builder.Services.AddScoped<ZonesService>();
builder.Services.AddScoped<CoachNotesService>();
builder.Services.AddScoped<StatisticsService>();
builder.Services.AddScoped<DeviceDataService>();
builder.Services.AddScoped<CoachAccessService>();
builder.Services.AddScoped<CoachService>();
builder.Services.AddScoped<TeamsService>();
builder.Services.AddScoped<BlogService>();
builder.Services.AddScoped<MediaService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SportInMe API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "JWT Bearer token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var frontendUrl = builder.Configuration["FrontendUrl"] ?? "http://localhost:5000";
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.WithOrigins(frontendUrl).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbCtx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    await dbCtx.Database.MigrateAsync();
    await CoachingDemoSeeder.SeedAsync(dbCtx, userManager);
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
