namespace Backend.Services;

public class AssignmentReminderWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AssignmentReminderWorker> _logger;

    public AssignmentReminderWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<AssignmentReminderWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(30));

        // Pierwsze sprawdzenie nastąpi po upływie interwału.
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                // Każde sprawdzenie ma własny zakres życia serwisów i DbContext.
                await using var scope = _scopeFactory.CreateAsyncScope();
                await CheckRemindersAsync(scope.ServiceProvider, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Nie udało się sprawdzić przypomnień o zadaniach.");
            }
        }
    }

    private static Task CheckRemindersAsync(IServiceProvider services, CancellationToken stoppingToken)
    {
        // TODO: Pobranie serwisów przez services.GetRequiredService<T>()
        // Tutaj trzba dodac sprawdzanie terminów i wysyłkę przypomnień
        return Task.CompletedTask;
    }
}
