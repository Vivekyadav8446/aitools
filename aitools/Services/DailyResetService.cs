using Microsoft.EntityFrameworkCore;
using aitools.Data;
using Microsoft.Extensions.DependencyInjection;

namespace aitools.Services
{
    public class DailyResetService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DailyResetService> _logger;

        public DailyResetService(IServiceProvider serviceProvider, ILogger<DailyResetService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                var nextRun = now.Date.AddDays(1).AddHours(0); // Next day at midnight
                var delay = nextRun - now;

                _logger.LogInformation($"Daily reset scheduled for: {nextRun}");

                await Task.Delay(delay, stoppingToken);

                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    // Reset all doctors' appointment counts
                    var doctors = await context.Doctors.ToListAsync();
                    foreach (var doctor in doctors)
                    {
                        doctor.TodaysAppointments = 0;
                        doctor.LastUpdated = DateTime.Now;
                    }

                    await context.SaveChangesAsync();
                    _logger.LogInformation("Daily appointment counts reset successfully");
                }
            }
        }
    }
}