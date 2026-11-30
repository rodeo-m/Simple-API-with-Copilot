using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Middleware;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IUserService, InMemoryUserService>();

var app = builder.Build();

// Middleware pipeline order matters:
// 1. Error handling (outermost, so it catches everything below)
// 2. Authentication (reject bad tokens before doing any work)
// 3. Logging (logs the final status code of every authenticated/rejected request)
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

var users = app.MapGroup("/users");

// GET /users?page=1&pageSize=20
users.MapGet("/", (IUserService svc, int page = 1, int pageSize = 20) =>
{
    if (page < 1 || pageSize < 1 || pageSize > 100)
        return Results.BadRequest(new { error = "page must be >= 1 and pageSize must be between 1 and 100." });

    return Results.Ok(svc.GetAll(page, pageSize));
});

// GET /users/{id}
users.MapGet("/{id:int}", (int id, IUserService svc) =>
    svc.GetById(id) is { } user
        ? Results.Ok(user)
        : Results.NotFound(new { error = $"User {id} not found." }));

// POST /users
users.MapPost("/", (UserRequest request, IUserService svc) =>
{
    if (!TryValidate(request, out var errors))
        return Results.ValidationProblem(errors);

    var (user, error) = svc.Create(request);
    return user is null
        ? Results.Conflict(new { error })
        : Results.Created($"/users/{user.Id}", user);
});

// PUT /users/{id}
users.MapPut("/{id:int}", (int id, UserRequest request, IUserService svc) =>
{
    if (!TryValidate(request, out var errors))
        return Results.ValidationProblem(errors);

    var (user, error, notFound) = svc.Update(id, request);
    if (notFound) return Results.NotFound(new { error = $"User {id} not found." });
    if (user is null) return Results.Conflict(new { error });
    return Results.Ok(user);
});

// DELETE /users/{id}
users.MapDelete("/{id:int}", (int id, IUserService svc) =>
    svc.Delete(id)
        ? Results.NoContent()
        : Results.NotFound(new { error = $"User {id} not found." }));

app.Run();

// Runs DataAnnotations validation and returns errors in a ValidationProblem-friendly shape.
static bool TryValidate(UserRequest request, out Dictionary<string, string[]> errors)
{
    var results = new List<ValidationResult>();
    var valid = Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);

    errors = results
        .SelectMany(r => (r.MemberNames.Any() ? r.MemberNames : new[] { "" }).Select(m => (Member: m, r.ErrorMessage)))
        .GroupBy(x => x.Member)
        .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage ?? "Invalid value.").ToArray());

    return valid;
}
