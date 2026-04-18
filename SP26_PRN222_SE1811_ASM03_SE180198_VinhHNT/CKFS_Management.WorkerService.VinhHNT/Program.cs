using CKFS_Management.Repositories.VinhHNT;
using CKFS_Management.Services.VinhHNT;
using CKFS_Management.Services.VinhHNT.Interface;
using CKFS_Management.WorkerService.VinhHNT;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "Vu632";
});

builder.Services.AddSingleton<IRecipesVinhHntService, RecipesVinhHntService>();
builder.Services.AddScoped<UserAccountRepositories>();
builder.Services.AddScoped<UserAccountService>();

var host = builder.Build();
host.Run();
