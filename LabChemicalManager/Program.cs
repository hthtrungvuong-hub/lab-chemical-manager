using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LabChemicalManager.Data;
using Serilog;

// Cấu hình Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplicationBuilder.CreateBuilder(args);

// Thêm Serilog
builder.Host.UseSerilog();

// Thêm Database Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Thêm Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Thêm Controllers và Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Migrate Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    // Tạo Database nếu chưa tồn tại
    context.Database.Migrate();

    // Seed Data
    await SeedData(context, userManager, roleManager);
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();

// Hàm Seed Data
async Task SeedData(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
{
    // Tạo Roles
    var roles = new[] { "Admin", "User" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Tạo Admin User
    var adminUser = await userManager.FindByEmailAsync("admin@lab.com");
    if (adminUser == null)
    {
        adminUser = new IdentityUser
        {
            UserName = "admin@lab.com",
            Email = "admin@lab.com",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, "Admin@123");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    // Tạo Regular User
    var regularUser = await userManager.FindByEmailAsync("user@lab.com");
    if (regularUser == null)
    {
        regularUser = new IdentityUser
        {
            UserName = "user@lab.com",
            Email = "user@lab.com",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(regularUser, "User@123");
        await userManager.AddToRoleAsync(regularUser, "User");
    }

    await context.SaveChangesAsync();
}