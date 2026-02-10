using Landing.Api.Configurations;

#region Application bootstrap

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureServices();

var app = builder.Build();

app.ConfigureApplication();

app.Run();

#endregion

// Make Program class accessible for WebApplicationFactory in tests
namespace Landing.Api
{
    #region Test support

    public partial class Program
    {
    }

    #endregion
}