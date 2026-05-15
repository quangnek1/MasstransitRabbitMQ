using MassTransit;

namespace MasstransitRabbitMQ.Contract.Abstractions.Messages;

[ExcludeFromTopology]
public interface INotificationEvent : IMessage
{
}
