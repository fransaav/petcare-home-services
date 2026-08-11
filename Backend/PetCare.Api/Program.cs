using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using PetCare.Modules.Identity.Domain;
using PetCare.Modules.Identity.Infrastructure;
using PetCare.Modules.Pets.Infrastructure;
using PetCare.Modules.Providers.Infrastructure;
using PetCare.Modules.Booking.Infrastructure;
using PetCare.Modules.Promotions.Infrastructure;
using PetCare.BuildingBlocks.Enums;
using MassTransit;
using PetCare.Core.Interfaces;
using PetCare.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<IdentityModuleDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDbContext<PetsModuleDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ProvidersModuleDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDbContext<BookingModuleDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDbContext<PromotionsModuleDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<IdentityModuleDbContext>();

// If Interfaces exist, we can register them. If they were deleted, we should remove these registrations.
builder.Services.AddControllers();

builder.Services.AddTransient<INotificationService, DummyNotificationService>();
builder.Services.AddTransient<IFileStorageService, LocalFileStorageService>();
builder.Services.AddTransient<IPaymentGatewayService, DummyPaymentGatewayService>();

builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(PetCare.Modules.Booking.Application.Commands.CreateServiceBookingCommand).Assembly);
});

builder.Services.AddMassTransit(x =>
{
    // Set Formatter so all queues end in -queue instead of -event or -command
    x.SetEndpointNameFormatter(new CustomEndpointNameFormatter());

    // Register consumers
    x.AddConsumer<PetCare.Modules.Providers.Application.Consumers.ReserveProviderSlotCommandConsumer>();
    x.AddConsumer<PetCare.Modules.Booking.Application.Consumers.BookingConfirmedEventConsumer>();
    x.AddConsumer<PetCare.Modules.Booking.Application.Consumers.BookingCancelledEventConsumer>();

    // Register Saga
    x.AddSagaStateMachine<PetCare.Modules.Booking.Sagas.BookingStateMachine, PetCare.Modules.Booking.Sagas.BookingState>()
        .EntityFrameworkRepository(r =>
        {
            r.ExistingDbContext<BookingModuleDbContext>();
            r.UseSqlServer();
        });

    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitMqHost = builder.Configuration.GetValue<string>("RabbitMq:Host") ?? "rabbitmq";
        cfg.Host(rabbitMqHost, "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // Configuración de Resiliencia y Rendimiento
        cfg.PrefetchCount = 16;
        cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Allows serving files from wwwroot

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapIdentityApi<ApplicationUser>();

using (var scope = app.Services.CreateScope())
{
    var identityContext = scope.ServiceProvider.GetRequiredService<IdentityModuleDbContext>();
    identityContext.Database.Migrate();

    var petsContext = scope.ServiceProvider.GetRequiredService<PetsModuleDbContext>();
    petsContext.Database.Migrate();

    var providersContext = scope.ServiceProvider.GetRequiredService<ProvidersModuleDbContext>();
    providersContext.Database.Migrate();

    var bookingContext = scope.ServiceProvider.GetRequiredService<BookingModuleDbContext>();
    bookingContext.Database.Migrate();

    var promotionsContext = scope.ServiceProvider.GetRequiredService<PromotionsModuleDbContext>();
    promotionsContext.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roleNames = { "Dueño", "Proveedor", "Administrador" };
    foreach (var roleName in roleNames)
    {
        var roleExist = await roleManager.RoleExistsAsync(roleName);
        if (!roleExist)
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var adminEmail = "admin@petcare.com";
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "PetCare",
            Address = "Oficina Central",
            PhoneNumber = "00000000"
        };
        var result = await userManager.CreateAsync(adminUser, "Admin123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Administrador");
            await userManager.AddClaimAsync(adminUser, new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Administrador"));
        }
    }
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
