using MassTransit;
using MasstransitRabbitMQ.Producer.API.DependencyInjecttion.Options;

namespace MasstransitRabbitMQ.Producer.API.DependencyInjecttion.Extensions
{
	public static class ServiceCollectionExtensions
	{
		public static IServiceCollection AddConfigureMasstransitRabbitMQ(this IServiceCollection services, IConfiguration configuration)
		{
			var masstransitConfiguration = new MasstransitConfiguration();
			configuration.GetSection(nameof(MasstransitConfiguration)).Bind(masstransitConfiguration);

			services.AddMassTransit(cfg =>
			{
				cfg.UsingRabbitMq((context, bus) =>
				{
					bus.Host(masstransitConfiguration.Host, masstransitConfiguration.VHost, h =>
					{
						h.Username(masstransitConfiguration.UserName);
						h.Password(masstransitConfiguration.Password);
					});

					// Set the entity name formatter to kebab-case for both queues and exchanges
					// Exchange: SendEmailWhenReceived -> send-email-when-received
					bus.MessageTopology.SetEntityNameFormatter(new KebabCaseEntityNameFormatter());
				});
			});


			return services;
		}
	}
}
