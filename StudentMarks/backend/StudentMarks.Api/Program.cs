using Microsoft.AspNetCore.Authentication.Cookies;
using StudentMarks.Api.Repositories;
using StudentMarks.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

builder.Services.AddScoped<
    IStudentRepository,
    StudentRepository>();

builder.Services.AddScoped<
    IStudentService,
    StudentService>();

builder.Services.AddScoped<
    IUserRepository,
    UserRepository>();

builder.Services.AddScoped<
    IAuthService,
    AuthService>();

// Authentication: who is the user?
// After login the browser keeps an encrypted
// cookie and sends it with every request.
builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults
            .AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "StudentMarks.Auth";

        // JavaScript cannot read the cookie.
        options.Cookie.HttpOnly = true;

        // Other websites cannot send it (CSRF).
        options.Cookie.SameSite =
            SameSiteMode.Strict;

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
    });

// Authorization: what is this user allowed to do?
builder.Services.AddAuthorization();

var app = builder.Build();

// Any unhandled error returns a clean 500 JSON,
// and the full error goes to the log.
app.UseExceptionHandler();

// Order matters: authentication first,
// then authorization.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
