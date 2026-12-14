using Alba;
using Microsoft.AspNetCore.Hosting;
using Testcontainers.MsSql;

namespace VetClinic.WebAPI.IntegrationTests;

public sealed class WebAppFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public IAlbaHost Host { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _sqlServer.StartAsync();

        Host = await AlbaHost.For<Program>(builder =>
        {
            builder.UseEnvironment("IntegrationTests");
            builder.UseSetting("ConnectionStrings:VetClinicDb", _sqlServer.GetConnectionString());

            // Replace external services with test doubles here:
            // builder.ConfigureServices(services => services.AddScoped(_ => mock.Object));
        });
    }

    public async Task DisposeAsync()
    {
        await Host.DisposeAsync();
        await _sqlServer.DisposeAsync();
    }
}
