using Microsoft.Extensions.Logging;
using Sales.Application.Interfaces;

namespace Sales.Infrastructure.Messaging
{
    public class ConsoleEventPublisher : IEventPublisher
    {
        private readonly ILogger<ConsoleEventPublisher> _logger;

        public ConsoleEventPublisher(
            ILogger<ConsoleEventPublisher> logger)
        {
            _logger = logger;
        }

        public Task PublishAsync(string eventName, object data)
        {
            _logger.LogInformation("{Event} => {@Data}", eventName, data);

            return Task.CompletedTask;
        }
    }
}
