using CarSales.Components;
using CarSales.Components.Account;
using CarSales.Data;
using CarSales.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, 
        new MySqlServerVersion(new Version(8, 0, 21))));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

// Register application services
builder.Services.AddScoped<CarService>();
builder.Services.AddScoped<UserRoleService>();
builder.Services.AddScoped<SeedDataService>();

// Register HttpClient for image uploads
builder.Services.AddHttpClient();
builder.Services.AddScoped<HttpClient>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Configure file upload size limits
app.Use(async (context, next) =>
{
    context.Request.EnableBuffering();
    await next();
});

// Image upload endpoint
app.MapPost("/api/upload-image", async (HttpRequest request) =>
{
    try
    {
        if (!request.HasFormContentType)
            return Results.BadRequest("Expected form data");

        var form = await request.ReadFormAsync();
        var file = form.Files["image"];
        
        if (file == null || file.Length == 0)
            return Results.BadRequest("No file uploaded");

        // Validate file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            return Results.BadRequest("Invalid file type. Allowed: jpg, jpeg, png, gif");

        // Validate file size (max 5MB)
        if (file.Length > 5 * 1024 * 1024)
            return Results.BadRequest("File size exceeds 5MB limit");

        // Create cars directory if it doesn't exist
        var webRootPath = app.Environment.WebRootPath ?? "";
        var carsImagesPath = Path.Combine(webRootPath, "images", "cars");
        Directory.CreateDirectory(carsImagesPath);

        // Generate unique filename
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(carsImagesPath, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Results.Ok(new { fileName, message = "Image uploaded successfully" });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error uploading image: {ex.Message}");
    }
}).DisableAntiforgery();

// Diagnostic endpoint to check static files
app.MapGet("/api/test-images", () =>
{
    var webRootPath = app.Environment.WebRootPath ?? "";
    var imagesPath = Path.Combine(webRootPath, "images");
    var files = new List<string>();
    
    if (Directory.Exists(imagesPath))
    {
        files = Directory.GetFiles(imagesPath, "*.png")
            .Select(f => Path.GetFileName(f) ?? "")
            .ToList();
    }
    
    return Results.Ok(new { 
        WebRootPath = webRootPath,
        ImagesPath = imagesPath,
        ImagesExist = Directory.Exists(imagesPath),
        FileCount = files.Count,
        Files = files
    });
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

// Ensure database is migrated and seeded
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        // Check if database exists, create if it doesn't
        if (!await context.Database.CanConnectAsync())
        {
            logger.LogWarning("Database 'car_sales_blazor' does not exist. Please create it first using the SQL script: create_blazor_database.sql");
            logger.LogWarning("The application will continue, but database operations may fail.");
        }
        else
        {
            // Apply pending migrations
            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully.");
            
            // Seed database
            var seedService = scope.ServiceProvider.GetRequiredService<SeedDataService>();
            await seedService.SeedAsync();
            logger.LogInformation("Database seeded successfully.");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        logger.LogError("Please ensure:");
        logger.LogError("1. MySQL server is running");
        logger.LogError("2. Database 'car_sales_blazor' exists (run create_blazor_database.sql)");
        logger.LogError("3. User 'cars_app' has CREATE, ALTER, DROP permissions");
        // Don't throw - let the app start so user can see the error
    }
}

app.Run();
