using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Volonteen.Models;
using Volonteen;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();


builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddDbContext<VolonteenDbContext>(opts =>
{
    opts.UseSqlServer(
        builder.Configuration["ConnectionStrings:VolonteenConnection"],
        sql => sql.MigrationsAssembly("Volonteen") 
    );
});

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration["ConnectionStrings:IdentityConnection"],
        sql => sql.MigrationsAssembly("Volonteen") 
    );
});


builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppIdentityDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IVolonteenRepository, EFVolonteenRepository>();
builder.Services.AddScoped<IFundraisingRepository, EFFundraisingRepository>();
builder.Services.AddScoped<IDonationRepository, EFDonationRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseSession();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

await SeedData.EnsurePopulatedAsync(app);

app.Run();
