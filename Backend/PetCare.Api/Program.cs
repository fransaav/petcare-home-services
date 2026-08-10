using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using PetCare.Modules.Identity.Domain;
using PetCare.Modules.Pets.Domain;
using PetCare.Modules.Providers.Domain;
using PetCare.Modules.Services.Domain;
using PetCare.Modules.Booking.Domain;
using PetCare.Modules.Billing.Domain;
using PetCare.Modules.Promotions.Domain;
using PetCare.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

builder.Services.AddDbContext<PetCareDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PetCareDbContext>();

builder.Services.AddScoped<PetCare.Core.Interfaces.IPaymentGatewayService, PetCare.Infrastructure.Services.DummyPaymentGatewayService>();
builder.Services.AddScoped<PetCare.Core.Interfaces.IFileStorageService, PetCare.Infrastructure.Services.LocalFileStorageService>();
builder.Services.AddScoped<PetCare.Core.Interfaces.INotificationService, PetCare.Infrastructure.Services.DummyNotificationService>();

builder.Services.AddControllers();
// Optional: Add controllers if we want standard API endpoints instead of just Minimal APIs.
// Now using Controllers for CRUD.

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

