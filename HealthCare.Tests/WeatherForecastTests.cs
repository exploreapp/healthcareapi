using System.Threading.Tasks;
using Xunit;

namespace HealthCare.Tests
{
    public class WeatherForecastTests : IntegrationTestBase
    {
        public WeatherForecastTests(CustomWebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Get_WeatherForecast_ReturnsSuccess()
        {
            // Act
            var response = await _client.GetAsync("/WeatherForecast");

            // Assert
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.NotEmpty(content);
        }
    }
}
