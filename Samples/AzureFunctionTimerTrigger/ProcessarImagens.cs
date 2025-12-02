using System;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Mind.Az204;

public class ProcessarImagens
{
    private readonly ILogger _logger;

    public ProcessarImagens(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<ProcessarImagens>();
    }

    [Function("ProcessarImagens")]
    public void Run([TimerTrigger("0 */1 * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);
        
        if (myTimer.ScheduleStatus is not null)
        {
            _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
        }
    }
}