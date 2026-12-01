
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;

using DoubleStar.Api.IntegrationTests.Fakes;

using DoubleStar.Modules.Identity.Persistence;
using DoubleStar.Modules.Customers.Persistence;
using DoubleStar.Modules.Catalog.Persistence;
using DoubleStar.Modules.Inventory.Persistence;
using DoubleStar.Modules.Sales.Persistence;
using DoubleStar.Modules.Repairs.Persistence;
using DoubleStar.Modules.Payments.Persistence;
using DoubleStar.Modules.Notifications.Persistence;
using DoubleStar.Modules.Orders.Persistence;
using DoubleStar.Modules.Reviews.Persistence;
using DoubleStar.SharedKernel.Abstractions.Payments;


using DoubleStar.SharedKernel.Abstractions.Notifications;

namespace DoubleStar.Api.IntegrationTests;

public sealed class DoubleStarApiFactory
    : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres =
        new PostgreSqlBuilder("postgres:18-alpine")
            .WithDatabase("doublestar_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        using var scope = Services.CreateScope();
        var sp = scope.ServiceProvider;

        await sp.GetRequiredService<ApplicationIdentityDbContext>()
            .Database.MigrateAsync();

        await sp.GetRequiredService<CustomersDbContext>()
            .Database.MigrateAsync();

        await sp.GetRequiredService<CatalogDbContext>()
            .Database.MigrateAsync();

        await sp.GetRequiredService<InventoryDbContext>()
            .Database.MigrateAsync();

        await sp.GetRequiredService<SalesDbContext>()
            .Database.MigrateAsync();

        await sp.GetRequiredService<RepairsDbContext>()
            .Database.MigrateAsync();

        await sp.GetRequiredService<PaymentsDbContext>()
            .Database.MigrateAsync();

        await sp.GetRequiredService<NotificationsDbContext>()
            .Database.MigrateAsync();

        await sp.GetRequiredService<ReviewsDbContext>()
            .Database.MigrateAsync();

        await sp.GetRequiredService<OrdersDbContext>()
            .Database.MigrateAsync();

    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _postgres.DisposeAsync();
        Dispose();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        var settings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = _postgres.GetConnectionString(),

            // JWT
            ["Jwt:Issuer"] = "DoubleStar.Tests",
            ["Jwt:Audience"] = "DoubleStar.Tests",
            ["Jwt:SecretKey"] = "integration-test-secret-key-needs-to-be-long-enough-for-hmac",
            ["Jwt:AccessTokenExpirationMinutes"] = "15",
            ["Jwt:RefreshTokenExpirationDays"] = "7",

            // Test administrator
            ["Admin:Email"] = "admin@doublestar.local",
            ["Admin:Password"] = "ChangeMe123!",
            ["Admin:ResetPassword"] = "true",

            // Frontend
            ["Frontend:BaseUrl"] = "http://localhost:4200",
            ["Frontend:CustomerAppUrl"] = "http://localhost:4201",
            ["Cors:AllowedOrigins:0"] = "http://localhost:4200",

            // Email (IEmailSender is replaced with FakeEmailSender below)
            ["Email:FromAddress"] = "test@doublestar.local",
            ["Email:FromName"] = "DoubleStar Test",

            // SMS
            ["Sms:ApiKey"] = "test_dummy",
            ["Sms:SenderId"] = "DoubleStar",

            // Payments
            ["Paystack:SecretKey"] = "sk_test_dummy",
            // Apply migrations when the app starts, before any startup seeding runs
            ["Database:MigrateOnStartup"] = "true",

            // Hosts
            ["AllowedHosts"] = "*"
        };

        // Program.cs reads configuration while the host is being built,
        // so these values must be applied early, not only as in-memory config.
        foreach (var (key, value) in settings)
        {
            builder.UseSetting(key, value);
        }

        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(settings));

        builder.ConfigureServices(services =>
        {
            /*
             * Production registers IEmailSender -> ResendEmailSender.
             * Integration tests must never call the real Resend API,
             * so replace the production registrations with test fakes.
             */
            services.RemoveAll<IEmailSender>();
            services.RemoveAll<IPaymentGateway>();
            services.AddSingleton<FakePaymentGateway>();
            services.AddSingleton<IPaymentGateway>(sp => sp.GetRequiredService<FakePaymentGateway>());
            services.RemoveAll<ISmsSender>();
            services.AddSingleton<IEmailSender, FakeEmailSender>();
            services.AddSingleton<ISmsSender, FakeSmsSender>();
        });
    }
}