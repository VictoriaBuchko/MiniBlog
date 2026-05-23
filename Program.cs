using Microsoft.EntityFrameworkCore;
using MiniBlog.Data;
using MiniBlog.Repositories;
using MiniBlog.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IPostService, PostService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

var app = builder.Build();

//створення бази даних
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

//список всіх постів
app.MapGet("/api/posts", async (IPostService postService) =>
{
    var posts = await postService.GetAllAsync();
    return Results.Ok(posts);
});

//пошук постів
app.MapGet("/api/posts/q", async (string? search, IPostService postService) =>
{
    var posts = await postService.SearchAsync(search ?? "");
    return Results.Ok(posts);
});

//пост за ід
app.MapGet("/api/posts/{id:int}", async (int id, IPostService postService) =>
{
    var post = await postService.GetByIdAsync(id);
    return post is null ? Results.NotFound("пост не знайдено") : Results.Ok(post);
});

//пост за slug
app.MapGet("/api/posts/slug/{slug}", async (string slug, IPostService postService) =>
{
    var post = await postService.GetBySlugAsync(slug);
    return post is null ? Results.NotFound("пост не знайдено") : Results.Ok(post);
});

//пости за категорією
app.MapGet("/api/posts/category/{categorySlug}", async (string categorySlug, IPostService postService) =>
{
    var posts = await postService.GetByCategorySlugAsync(categorySlug);
    return Results.Ok(posts);
});

//додати пост
app.MapPost("/api/posts/add", async (PostCreateRequest request, IPostService postService) =>
{
    try
    {
        var post = await postService.CreateAsync(
            request.Title,
            request.Content,
            request.ImageUrl,
            request.CategoryIds);
        return Results.Created($"/api/posts/{post.Id}", post);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

//оновити пост
app.MapPost("/api/posts/edit", async (PostEditRequest request, IPostService postService) =>
{
    try
    {
        var post = await postService.UpdateAsync(
            request.Id,
            request.Title,
            request.Content,
            request.ImageUrl,
            request.CategoryIds);
        return post is null ? Results.NotFound("пост не знайдено") : Results.Ok(post);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

//видалити пост
app.MapDelete("/api/posts/delete/{id:int}", async (int id, IPostService postService) =>
{
    var deleted = await postService.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound("пост не знайдено");
});

//список всіх категорій
app.MapGet("/api/categories", async (ICategoryService categoryService) =>
{
    var categories = await categoryService.GetAllAsync();
    return Results.Ok(categories);
});

//категорія за ID
app.MapGet("/api/categories/{id:int}", async (int id, ICategoryService categoryService) =>
{
    var category = await categoryService.GetByIdAsync(id);
    return category is null ? Results.NotFound("категорію не знайдено") : Results.Ok(category);
});

//додати категорію
app.MapPost("/api/categories/add", async (CategoryCreateRequest request, ICategoryService categoryService) =>
{
    try
    {
        var category = await categoryService.CreateAsync(request.Name, request.Description);
        return Results.Created($"/api/categories/{category.Id}", category);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

//оновити категорію
app.MapPost("/api/categories/edit", async (CategoryEditRequest request, ICategoryService categoryService) =>
{
    try
    {
        var category = await categoryService.UpdateAsync(request.Id, request.Name, request.Description);
        return category is null ? Results.NotFound("категорію не знайдено") : Results.Ok(category);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

//видалити категорію
app.MapDelete("/api/categories/delete/{id:int}", async (int id, ICategoryService categoryService) =>
{
    var deleted = await categoryService.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound("категорію не знайдено");
});

//статична сторінка
app.MapGet("/about", () => Results.Redirect("/about.html"));

//зберегти останній пошук в куці
app.MapPost("/api/preferences/search", (HttpContext context, SearchPreference pref) =>
{
    context.Response.Cookies.Append("lastSearch", pref.Query, new CookieOptions
    {
        Expires = DateTimeOffset.UtcNow.AddDays(7),
        HttpOnly = false,
        SameSite = SameSiteMode.Lax
    });
    return Results.Ok();
});

//зберегти обрану категорію в куці
app.MapPost("/api/preferences/category", (HttpContext context, CategoryPreference pref) =>
{
    context.Response.Cookies.Append("lastCategory", pref.Slug, new CookieOptions
    {
        Expires = DateTimeOffset.UtcNow.AddDays(7),
        HttpOnly = false,
        SameSite = SameSiteMode.Lax
    });
    return Results.Ok();
});

//отримати збережені налаштування з куків
app.MapGet("/api/preferences", (HttpContext context) =>
{
    var lastSearch = context.Request.Cookies["lastSearch"] ?? "";
    var lastCategory = context.Request.Cookies["lastCategory"] ?? "";
    return Results.Ok(new { lastSearch, lastCategory });
});

app.Run();

record PostCreateRequest(string Title, string Content, string ImageUrl, List<int> CategoryIds);
record PostEditRequest(int Id, string Title, string Content, string ImageUrl, List<int> CategoryIds);
record CategoryCreateRequest(string Name, string? Description);
record CategoryEditRequest(int Id, string Name, string? Description);
record SearchPreference(string Query);
record CategoryPreference(string Slug);