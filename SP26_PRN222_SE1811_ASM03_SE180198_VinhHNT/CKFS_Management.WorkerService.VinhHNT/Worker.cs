using CKFS_Management.Services.VinhHNT.Interface;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CKFS_Management.WorkerService.VinhHNT;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IRecipesVinhHntService _recipesService;

    public Worker(ILogger<Worker> logger, IRecipesVinhHntService recipesService)
    {
        _logger = logger;
        _recipesService = recipesService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await WriteToFile();
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "WriteToFile failed: {Message}", ex.Message);
                // Khi lỗi thì đợi lâu hơn rồi thử lại, tránh log lặp liên tục
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }

    protected async Task WriteToFile()
    {
        var items = await _recipesService.GetAllAsync();
        var opt = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        var content = JsonSerializer.Serialize(items, opt);
        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CKFS_Management");
        Directory.CreateDirectory(directory);
        var filePath = Path.Combine(directory, "DataLog_Recipes_VinhHNT.txt");
        await using (var file = File.Open(filePath, FileMode.Append, FileAccess.Write, FileShare.None))
        {
            using (var writer = new StreamWriter(file))
            {
                await writer.WriteLineAsync(content);
                await writer.FlushAsync();
            }

        }
    }
}
