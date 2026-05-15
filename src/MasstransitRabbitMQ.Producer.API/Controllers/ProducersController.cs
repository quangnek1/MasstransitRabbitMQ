using System.Xml.Linq;
using MassTransit;
using MasstransitRabbitMQ.Contract.Constants;
using MasstransitRabbitMQ.Contract.IntegrationEvents;
using Microsoft.AspNetCore.Mvc;

namespace MasstransitRabbitMQ.Producer.API.Controllers
{
	[ApiController]
	[Route("api/[controller]/[action]")]
	public class ProducersController : ControllerBase
	{
		private readonly ILogger<ProducersController> _logger;
		private readonly IPublishEndpoint _publishEndpoint;

		public ProducersController(ILogger<ProducersController> logger, IPublishEndpoint publishEndpoint)
		{
			_logger = logger;
			_publishEndpoint = publishEndpoint;
		}

		[HttpPost]
		public async Task<IActionResult> PublishSmsNotificationEvent()
		{
			var smsEvent = new DomainEvent.SmsNotificationEvent()
			{
				Id = Guid.NewGuid(),
				Description = "SMS notification event.",
				Name = "Sample SMS Notification",
				TimeStamp = DateTime.Now,
				Type = NotificationType.sms,
			};

			using var source = new CancellationTokenSource(TimeSpan.FromSeconds(10));
			await _publishEndpoint.Publish(smsEvent);

			return Accepted();
		}


		[HttpPost]
		public async Task<IActionResult> PublishEmailNotificationEvent()
		{
			var emailEvent = new DomainEvent.EmailNotificationEvent()
			{
				Id = Guid.NewGuid(),
				Description = "Email notification event.",
				Name = "Sample Email Notification",
				TimeStamp = DateTime.Now,
				Type = NotificationType.email,
			};

			using var source = new CancellationTokenSource(TimeSpan.FromSeconds(10));
			await _publishEndpoint.Publish(emailEvent);

			return Accepted();
		}
	}
}
