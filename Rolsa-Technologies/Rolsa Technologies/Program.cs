using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rolsa_Technologies.Data;

var builder = WebApplication.CreateBuilder(args); // Creates a builder for the web application

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found."); // Retrieves the connection string

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)); // Registers the database context with SQL Server

builder.Services.AddDatabaseDeveloperPageExceptionFilter(); // Adds detailed error pages for database exceptions during development

builder.Services.AddIdentity<IdentityUser, IdentityRole>() // Adds Identity services for user and role management
    .AddEntityFrameworkStores<ApplicationDbContext>() // Connects Identity to the EF Core database
    .AddDefaultUI() // Adds the default Identity UI
    .AddDefaultTokenProviders(); // Adds token providers for actions like password resets

builder.Services.AddControllersWithViews(); // Enables support for controllers and views
builder.Services.AddRazorPages(); // Enables Razor Pages

var app = builder.Build(); // Builds the app from the configured builder

// Create a scope to access services for seeding data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>(); // Gets the database context

    var userManager = services.GetRequiredService<UserManager<IdentityUser>>(); // Gets the user manager service
    var user = await userManager.FindByEmailAsync("user@example.com"); // Finds a specific user by email

    if (user != null)
    {
        var userId = user.Id; // Gets the user's ID

        // Seeds default data for this user
        SeedData.SeedInstallations(context, userId);
        SeedData.SeedConsultations(context, userId);
        SeedData.SeedEnergyUsage(context, userId);
    }
}

// Create a separate scope for seeding roles and users
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>(); // Gets the role manager service
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>(); // Gets the user manager service
    await SeedData.SeedRoles(services, userManager, roleManager); // Seeds roles and assigns them to users
    var context = scope.ServiceProvider.GetService<ApplicationDbContext>(); // (Optional) Gets the DB context again
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint(); // Shows migration info and database errors during development
}
else
{
    app.UseExceptionHandler("/Home/Error"); // Handles exceptions in production
    app.UseHsts(); // Enables HTTP Strict Transport Security
}

app.UseHttpsRedirection(); // Redirects HTTP requests to HTTPS
app.UseRouting(); // Enables routing

app.UseAuthorization(); // Adds authorization middleware

app.MapStaticAssets(); // Maps static files (e.g. CSS, JS, images)

// Maps the default controller route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets(); // Ensures static files are included

// Maps Razor Pages and static content
app.MapRazorPages()
   .WithStaticAssets();

app.Run(); // Runs the application
