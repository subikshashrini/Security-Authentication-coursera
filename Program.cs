using SafeVault.Data;
using SafeVault.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddOpenApi();
builder.Services.AddControllers();
// InMemory EF for Identity demo (replace with persistent DB in production)
builder.Services.AddDbContext<IdentityContext>(o => o.UseInMemoryDatabase("SafeVaultIdentity"));
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
}).AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<IdentityContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var key = builder.Configuration["Jwt:Key"] ?? "DEV_ONLY_REPLACE_ME_1234567890";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization(opts =>
{
    opts.AddPolicy("AdminOnly", p => p.RequireRole("admin"));
    opts.AddPolicy("UserOrAdmin", p => p.RequireRole("admin", "user"));
});
builder.Services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

// Simple refresh token store (in-memory) for demo
builder.Services.AddSingleton<IRefreshTokenStore, InMemoryRefreshTokenStore>();

// Register DB + repository (will use parameterized queries)
builder.Services.AddSingleton<IDbConnectionFactory>(sp =>
    new SqlConnectionFactory(builder.Configuration.GetConnectionString("Default") ??
                             "Server=localhost;Database=SafeVault;Trusted_Connection=True;TrustServerCertificate=True;"));
builder.Services.AddScoped<IUserRepository, UserRepository>();

var app = builder.Build();

// Security headers (basic hardening)
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["X-XSS-Protection"] = "0"; // rely on CSP & sanitization
    await next();
});

app.UseHttpsRedirection();
app.UseHsts();
app.UseStaticFiles(); // serve webform.html under wwwroot

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
