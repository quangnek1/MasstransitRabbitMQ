using MasstransitRabbitMQ.Contract.IntegrationEvents;
using MediatR;
using ILogger = Serilog.ILogger;

namespace MasstransitRabbitMQ.Consumer.API.UseCases.Events;

public class SendEmailEventConsumerHandler : IRequestHandler<DomainEvent.EmailNotificationEvent>
{
	private readonly ILogger _logger;

	public SendEmailEventConsumerHandler(ILogger logger)
	{
		_logger = logger;
	}
	public async Task Handle(DomainEvent.EmailNotificationEvent request, CancellationToken cancellationToken)
	{
		_logger.Information("Received Email Notification Event: {@Event}", request);
	}
}
