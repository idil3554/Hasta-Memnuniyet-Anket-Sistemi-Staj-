using Microsoft.EntityFrameworkCore;
using HastaAnketSistemi.Data;
using HastaAnketSistemi.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();
    builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
    
// İlk çalıştırmada roller ve admin kullanıcısı oluşturulur
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = { "Admin", "Doktor", "Hasta" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    string adminEmail = "admin@anket.com";
    string adminPassword = "Admin123";

    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, adminPassword);
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }


    string doktorEmail = "doktor@anket.com";
    string doktorPassword = "Doktor123";

    if (await userManager.FindByEmailAsync(doktorEmail) == null)
    {
        var doktorUser = new IdentityUser
        {
            UserName = doktorEmail,
            Email = doktorEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(doktorUser, doktorPassword);
        await userManager.AddToRoleAsync(doktorUser, "Doktor");
    }

    // ---- Doktorlar (toplu, giriş hesaplı) ----
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!dbContext.Doctors.Any())
    {
        var departmentIds = dbContext.Departments.Select(d => d.Id).ToList();

        if (departmentIds.Any())
        {
            var firstNames = new[]
            {
                "Ahmet", "Mehmet", "Ayşe", "Fatma", "Ali", "Zeynep", "Mustafa", "Elif",
                "Hüseyin", "Hatice", "İbrahim", "Emine", "Hasan", "Merve", "Osman", "Esra",
                "Yusuf", "Büşra", "Murat", "Selin"
            };

            var lastNames = new[]
            {
                "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Aydın", "Öztürk",
                "Arslan", "Doğan", "Kılıç", "Aslan", "Çetin", "Kara", "Koç", "Kurt",
                "Özdemir", "Şimşek", "Polat", "Yıldırım"
            };

            var random = new Random();
            int doctorCount = 60;

            for (int i = 1; i <= doctorCount; i++)
            {
                string ad = firstNames[random.Next(firstNames.Length)];
                string soyad = lastNames[random.Next(lastNames.Length)];
                string fullName = $"Dr. {ad} {soyad}";
                int deptId = departmentIds[(i - 1) % departmentIds.Count];

                string email = $"doktor{i}@hastane.local";
                string password = "Doktor1234";

                var identityUser = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(identityUser, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(identityUser, "Doktor");

                dbContext.Doctors.Add(new Doctor
{
    FullName = fullName,
    DepartmentId = deptId,
    IdentityUserId = identityUser.Id,
    InitialPassword = password
});
                }
            }

            await dbContext.SaveChangesAsync();
        }
    }
}
app.Run();