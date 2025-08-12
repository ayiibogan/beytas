using AspnetCoreMvcFull.Data;
using AspnetCoreMvcFull.Models.Entities;
using AspnetCoreMvcFull.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Veritabanı bağlantısı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity servisleri - GÜNCELLENMIŞ
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
  options.SignIn.RequireConfirmedAccount = false;
  options.Password.RequiredLength = 5;
  options.Password.RequireDigit = false;
  options.Password.RequireLowercase = false;
  options.Password.RequireUppercase = false;
  options.Password.RequireNonAlphanumeric = false;
  options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

// Login path ayarları
builder.Services.ConfigureApplicationCookie(options =>
{
  options.LoginPath = "/Account/Login";
  options.LogoutPath = "/Account/Logout";
  options.AccessDeniedPath = "/Account/AccessDenied";
});

// Custom servisler
builder.Services.AddScoped<IJobApplicationService, JobApplicationService>();
builder.Services.AddScoped<IApplicantService, ApplicantService>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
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

// Admin kullanıcı oluşturma
using (var scope = app.Services.CreateScope())
{
  await SeedAdminUser(scope.ServiceProvider);
}

app.Run();

// Admin kullanıcı oluşturma metodu
static async Task SeedAdminUser(IServiceProvider serviceProvider)
{
  var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
  var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

  // Admin rolü oluştur
  if (!await roleManager.RoleExistsAsync("Admin"))
  {
    await roleManager.CreateAsync(new IdentityRole("Admin"));
  }

  // Admin kullanıcı oluştur
  var adminUser = await userManager.FindByEmailAsync("admin@admin.com");
  if (adminUser == null)
  {
    adminUser = new ApplicationUser
    {
      UserName = "admin",
      Email = "admin@admin.com",
      FirstName = "Admin",
      LastName = "User",
      EmailConfirmed = true,
      IsActive = true
    };

    var result = await userManager.CreateAsync(adminUser, "admin");
    if (result.Succeeded)
    {
      await userManager.AddToRoleAsync(adminUser, "Admin");
    }
  }
}
