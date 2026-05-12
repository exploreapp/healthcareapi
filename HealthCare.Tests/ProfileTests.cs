using HealthCare.Models;
using HealthCare.Models.auth;
using HealthCare.Controllers.Models;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using HealthCare.Models.Context;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Tests
{
    public class ProfileTests : IntegrationTestBase
    {
        public ProfileTests(CustomWebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task UpdateProfile_AuthenticatedUser_ReturnsSuccess()
        {
            // Arrange
            var suffix = System.Guid.NewGuid().ToString().Substring(0, 8);
            var username = "profileuser_" + suffix;
            
            // 1. Register
            var registerModel = new RegisterModel
            {
                UserName = username,
                PhoneNumber = "PH_" + suffix,
                FirstName = "Initial",
                LastName = "Name",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Roles = new List<string> { "Patient" },
                device_id = "test-device"
            };
            var regResponse = await _client.PostAsJsonAsync("/api/Auth/register", registerModel);
            var authData = await regResponse.Content.ReadFromJsonAsync<AuthResponse>();

            // 2. Get Profile Id (it's created during registration)
            long profileId;
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var user = await db.Users.FirstOrDefaultAsync(u => u.UserName == username);
                Assert.NotNull(user);
                var profile = await db.Profiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
                Assert.NotNull(profile);
                profileId = profile.Id.Value;
            }

            var updateModel = new UpdateUserProfileDto
            {
                Id = profileId,
                FirstName = "Updated",
                LastName = "Name",
                Sex = "Male",
                Kilo = 75,
                nssf_number = "NSSF123"
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Profile/update");
            request.Content = JsonContent.Create(updateModel);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authData!.Token);

            // Act
            var response = await _client.SendAsync(request);

            // Assert
            response.EnsureSuccessStatusCode();
            
            // Verify in DB
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var profile = await db.Profiles.FindAsync(profileId);
                Assert.NotNull(profile);
                Assert.Equal("Updated", profile.FirstName);
                Assert.Equal("Name", profile.LastName);
            }
        }
    }
}
