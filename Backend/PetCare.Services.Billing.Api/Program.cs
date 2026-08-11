using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using MassTransit;
using PetCare.Modules.Billing.Application.Consumers;
using PetCare.Modules.Billing.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("BillingConnection");
builder.Services.AddDbContext<BillingModuleDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddControllers();

builder.Services.AddMassTransit(x =>
{
    x.SetEndpointNameFormatter(new CustomEndpointNameFormatter());

    x.AddConsumer<ProcessPaymentCommandConsumer>();
    x.AddConsumer<RefundPaymentCommandConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration.GetValue<string>("RabbitMq:Host") ?? "localhost", "/", h =>
        {
            h.Username(builder.Configuration.GetValue<string>("RabbitMq:Username") ?? "guest");
            h.Password(builder.Configuration.GetValue<string>("RabbitMq:Password") ?? "guest");
        });

        cfg.PrefetchCount = 16;
        cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BillingModuleDbContext>();
    context.Database.Migrate();
}

app.Run();

public class CustomEndpointNameFormatter : KebabCaseEndpointNameFormatter
{
    public CustomEndpointNameFormatter() : base(false)
    {
    }

    public override string Consumer<T>()
    {
        var name = base.Consumer<T>();
        name = name.Replace("-command", "").Replace("-event", "");
        return name + "-queue";
    }
}

