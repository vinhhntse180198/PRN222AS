using CKFS_Management.Services.VinhHNT;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IRecipeVinhHntService, RecipeVinhHntService>();
builder.Services.AddScoped<ProductTaiLdService>();
builder.Services.AddScoped<UserAccountService>();

var assemblyService = typeof(IAssemblyReference).Assembly;
builder.Services.AddAutoMapper(cfg => { }, assemblyService);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        long expireTime = long.TryParse(configuration["Authentication:CookieAuthTTL"], out var ttl) ? ttl : 3600000;
        options.ExpireTimeSpan = TimeSpan.FromMilliseconds(expireTime);
        options.SlidingExpiration = true;
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/AccessDenied";
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
