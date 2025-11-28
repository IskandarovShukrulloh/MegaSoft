using MegaSoft.Data;
using MegaSoft.Data.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ======================================================================
// 1. SERVICES (IoC Container)
// ======================================================================

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<MegaSoftContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 2, 0))));

builder.Services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<MegaSoftContext>()
                .AddDefaultUI()
                .AddDefaultTokenProviders();

builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddControllersWithViews();

// Опционально: поддержка локализации
// builder.Services.Configure<RequestLocalizationOptions>(options => { ... });

// Опционально: логирование
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// ======================================================================
// 2. MIDDLEWARE PIPELINE
// ======================================================================

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseRequestLocalization(); // если используешь локализацию
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();
app.MapStaticAssets();

// ======================================================================
// 3. DATABASE SEEDING
// ======================================================================

// using (var scope = app.Services.CreateScope())
// {
//     await DbSeeder.SeedRolesAndAdminAsync(scope.ServiceProvider);
// }

app.Run();
