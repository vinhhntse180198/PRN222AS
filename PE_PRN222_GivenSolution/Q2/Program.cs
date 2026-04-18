using Microsoft.EntityFrameworkCore;
using Q2.Data;

var pipeline = WebApplication.CreateBuilder(args);

pipeline.Services.AddControllersWithViews();
pipeline.Services.AddDbContext<AppDbContext>(ef =>
    ef.UseSqlServer(pipeline.Configuration.GetConnectionString("MyCnn")));

var hostInstance = pipeline.Build();

hostInstance.UseStaticFiles();
hostInstance.UseRouting();

hostInstance.MapControllerRoute(
    name: "default",
    pattern: "{controller=Student}/{action=List}/{id?}");

hostInstance.Run();
