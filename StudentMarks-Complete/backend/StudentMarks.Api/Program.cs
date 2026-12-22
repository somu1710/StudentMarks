using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StudentMarks.Api;
using StudentMarks.Api.Repositories;
using StudentMarks.Api.Services;

var builder = WebApplication.CreateBuilder(args);

bool isDevelopment =
    builder.Environment.IsDevelopment();

// ---------- 1. Services ----------

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services
    .AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddScoped<
    IStudentRepository, StudentRepository>();
builder.Services.AddScoped<
    IMarksRepository, MarksRepository>();
builder.Services.AddScoped<
    IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<
    IUserRepository, UserRepository>();

builder.Services.AddScoped<
    IStudentService, StudentService>();
builder.Services.AddScoped<
    IMarksImportService, MarksImportService>();
builder.Services.AddScoped<
    IAuthService, AuthService>();
builder.Services.AddScoped<
    IAssistantTools, AssistantTools>();
builder.Services.AddSingleton<
    IPasswordService, PasswordService>();
builder.Services.AddSingleton<
    ITokenService, TokenService>();

builder.Services.AddHttpClient<
    IAssistantService, AssistantService>(http =>
    {
        http.BaseAddress = new Uri(
            builder.Configuration[
                "Anthropic:BaseUrl"]!);
        http.Timeout = TimeSpan.FromSeconds(60);
    });

// ---------- 2. Authentication ----------

var jwtSettings = new JwtSettings(
    ReadJwtKey(builder.Configuration,
        isDevelopment));

builder.Services.AddSingleton(jwtSettings);

const string CookieOrToken = "CookieOrToken";

builder.Services
    .AddAuthentication(CookieOrToken)

    // Look at the request and choose:
    // "Authorization: Bearer ..." means token,
    // everything else means cookie.
    .AddPolicyScheme(CookieOrToken, null, options =>
    {
        options.ForwardDefaultSelector = context =>
        {
            string? header =
                context.Request.Headers
                    .Authorization;

            if (header != null
                && header.StartsWith("Bearer "))
            {
                return JwtBearerDefaults
                    .AuthenticationScheme;
            }

            return CookieAuthenticationDefaults
                .AuthenticationScheme;
        };
    })

    .AddCookie(options =>
    {
        options.Cookie.Name = "StudentMarks.Auth";

        // JavaScript cannot read the cookie.
        options.Cookie.HttpOnly = true;

        // Other websites cannot send it (CSRF).
        options.Cookie.SameSite =
            SameSiteMode.Strict;

        // Real website: only over HTTPS.
        if (!isDevelopment)
        {
            options.Cookie.SecurePolicy =
                CookieSecurePolicy.Always;
        }

        // Log out after 60 minutes of no use.
        options.ExpireTimeSpan =
            TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;

        // This is an API: return a status code
        // instead of redirecting to a login page.
        options.Events.OnRedirectToLogin =
            context =>
            {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            };

        options.Events.OnRedirectToAccessDenied =
            context =>
            {
                context.Response.StatusCode = 403;
                return Task.CompletedTask;
            };
    })

    .AddJwtBearer(options =>
    {
        // Check who made the token, who it is for,
        // the signature and the expiry time.
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidIssuer = JwtSettings.Issuer,
                ValidAudience =
                    JwtSettings.Audience,
                IssuerSigningKey = jwtSettings.Key,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
    });

builder.Services.AddAuthorization();

// ---------- 3. Request pipeline ----------

var app = builder.Build();

app.UseExceptionHandler();

if (!isDevelopment)
{
    app.UseHttpsRedirection();
}

// Order matters: first who, then what.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// On a real server the API also sends the React
// files. On your computer, Vite does this.
if (!isDevelopment)
{
    app.UseDefaultFiles();
    app.UseStaticFiles();

    // Wrong API address: 404, not the page.
    app.Map("/api/{**rest}",
        () => Results.NotFound());
    app.MapFallbackToFile("index.html");
}

app.Run();

static byte[] ReadJwtKey(
    IConfiguration config,
    bool isDevelopment)
{
    string key = config["Jwt:Key"] ?? "";

    if (key.Length >= 32)
    {
        return Encoding.UTF8.GetBytes(key);
    }

    if (isDevelopment)
    {
        // New random key at every start. Old
        // tokens stop working, which is fine here.
        return RandomNumberGenerator.GetBytes(32);
    }

    throw new InvalidOperationException(
        "Set Jwt:Key with 32 or more characters.");
}
