using System.Reflection;
using MassTransit;
using MasstransitRabbitMQ.Consumer.API.DependencyInjecttion.Options;

namespace MasstransitRabbitMQ.Consumer.API.DependencyInjecttion.Extensions;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddMediatR(this IServiceCollection services)
		=> services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

	public static IServiceCollection AddConfigureMasstransitRabbitMQ(this IServiceCollection services, IConfiguration configuration)
	{
		var masstransitConfiguration = new MasstransitConfiguration();
		configuration.GetSection(nameof(MasstransitConfiguration)).Bind(masstransitConfiguration);
		services.AddMassTransit(cfg =>
		{
			cfg.AddConsumers(Assembly.GetExecutingAssembly());

			// Rename endpoints to kebab-case (e.g., "SmsQueue" becomes "sms-queue")
			/**
			 * Exchange: SendEmailWhenReceived -> send-email-when-received
			 */
			cfg.SetKebabCaseEndpointNameFormatter();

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

				bus.ConfigureEndpoints(context);
			});

		});


		return services;
	}
}