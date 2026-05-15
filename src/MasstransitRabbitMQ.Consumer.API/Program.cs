using MasstransitRabbitMQ.Consumer.API.DependencyInjecttion.Extensions;
using MasstransitRabbitMQ.Contract.Logging;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(Serilogger.Configure);
Log.Information(messageTemplate: $"Starting {builder.Environment.EnvironmentName}...");

try
{
	// Add services to the container.

	builder.Services.AddControllers();
	// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
	builder.Services.AddEndpointsApiExplorer();
	builder.Services.AddSwaggerGen();

	// Add Masstransit RabbitMQ configuration
	builder.Services.AddConfigureMasstransitRabbitMQ(builder.Configuration);

	// Add MediatR configuration
	builder.Services.AddMediatR();

	var app = builder.Build();

	// Configure the HTTP request pipeline.
	if (app.Environment.IsDevelopment())
	{
		app.UseSwagger();
		app.UseSwaggerUI();
	}

	//app.UseHttpsRedirection();

	app.UseAuthorization();

	app.MapControllers();

	await app.RunAsync();

}
catch (Exception ex)
{
	string type = ex.GetType().Name;
	if (type.Equals("StopTheHostException", StringComparison.Ordinal))
		throw;

	Log.Fatal(ex, messageTemplate: "Unhandled exception");
}
finally
{
	Log.Information(messageTemplate: $"Shut down {builder.Environment.EnvironmentName} complete");
	Log.CloseAndFlush();
}

