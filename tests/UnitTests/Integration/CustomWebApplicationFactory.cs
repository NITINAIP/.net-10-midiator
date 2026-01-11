using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using top.carservices.Application.Common.Context;
using Moq;

namespace top.carservices.UnitTests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing IApplicationDbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IApplicationDbContext));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add mock IApplicationDbContext for testing
            var mockContext = new Mock<IApplicationDbContext>();
            services.AddScoped(_ => mockContext.Object);
        });
    }
}
