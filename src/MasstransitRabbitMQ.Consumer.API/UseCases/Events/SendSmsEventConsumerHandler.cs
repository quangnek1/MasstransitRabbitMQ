using MasstransitRabbitMQ.Contract.IntegrationEvents;
using MediatR;
using ILogger = Serilog.ILogger;

namespace MasstransitRabbitMQ.Consumer.API.UseCases.Events;

public class SendSmsEventConsumerHandler : IRequestHandler<DomainEvent.SmsNotificationEvent>
{
	private readonly ILogger _logger;

	public SendSmsEventConsumerHandler(ILogger logger)
	{
		_logger = logger;
	}

	public async Task Handle(DomainEvent.SmsNotificationEvent request, CancellationToken cancellationToken)
	{
		_logger.Information("Received SMS Notification Event: {@Event}", request);
	}
}
