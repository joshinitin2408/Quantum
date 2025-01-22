public class SchedulerService : BackgroundService
{
    private readonly ILogger<SchedulerService> _logger;
    private readonly HttpClient _httpClient;

    public SchedulerService(ILogger<SchedulerService> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Scheduled Task Service is running.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;

            // Check if today is Thursday or Sunday
            if (now.DayOfWeek == DayOfWeek.Wednesday || now.DayOfWeek == DayOfWeek.Sunday)
            {
                // Execute the GET API call
                await CallApiAsync();

                // Wait until the next day to avoid multiple calls on the same day
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }

            // Check every hour
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }

    private async Task CallApiAsync()
    {
        try
        {
            // Use today's date as the endDate
            var endDate = DateTime.Now.ToString("yyyy-MM-dd");
            var apiUrl = $"https://localhost:44343/api/Subscription/GetSubscriptionDetails?endDate={endDate}";

            _logger.LogInformation("Calling GET API: {ApiUrl}", apiUrl);

            var response = await _httpClient.GetAsync(apiUrl);
            response.EnsureSuccessStatusCode();

            _logger.LogInformation("GET API called successfully. Status Code: {StatusCode}, Response: {ResponseContent}",
                response.StatusCode, await response.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            _logger.LogError("Error calling GET API: {Message}", ex.Message);
        }
    }
}
