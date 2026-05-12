using HealthCare.Models;
using HealthCare.Models.auth;
using HealthCare.Controllers.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using System.Collections.Generic;

namespace HealthCare.Tests
{
    public class AuthTests : IntegrationTestBase
    {
        public AuthTests(CustomWebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Register_NewUser_ReturnsSuccess()
        {
            // Arrange
            var suffix = System.Guid.NewGuid().ToString().Substring(0, 8);
            var registerModel = new RegisterModel
            {
                UserName = "user_" + suffix,
                PhoneNumber = "PH_" + suffix,
                FirstName = "Test",
                LastName = "User",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Roles = new List<string> { "Patient" },
                device_id = "test-device",
                device_name = "test-device-name",
                fcm_token = "test-fcm-token",
                plate_form = "ios"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/Auth/register", registerModel);

            // Assert
            response.EnsureSuccessStatusCode();
            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            Assert.NotNull(authResponse?.Token);
        }

        [Fact]
        public async Task Login_ExistingUser_ReturnsToken()
        {
            // Arrange - First Register
            var suffix = System.Guid.NewGuid().ToString().Substring(0, 8);
            var username = "loginuser_" + suffix;
            var registerModel = new RegisterModel
            {
                UserName = username,
                PhoneNumber = "PH_" + suffix,
                FirstName = "Login",
                LastName = "User",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Roles = new List<string> { "Patient" },
                device_id = "test-device",
                device_name = "test-device-name",
                fcm_token = "test-fcm-token",
                plate_form = "ios"
            };
            var regResponse = await _client.PostAsJsonAsync("/api/Auth/register", registerModel);
            regResponse.EnsureSuccessStatusCode();

            var loginRequest = new LoginRequest(
                username,
                "Password123!",
                "test-device",
                "test-device-name",
                "test-fcm-token",
                "ios"
            );

            // Act
            var response = await _client.PostAsJsonAsync("/api/Auth/login", loginRequest);

            // Assert
            response.EnsureSuccessStatusCode();
            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
            Assert.NotNull(authResponse?.Token);
        }

        [Fact]
        public async Task UpdateUsername_AuthenticatedUser_ReturnsSuccess()
        {
            // Arrange
            var suffix = System.Guid.NewGuid().ToString().Substring(0, 8);
            var username = "user_" + suffix;
            var registerModel = new RegisterModel
            {
                UserName = username,
                PhoneNumber = "PH_" + suffix,
                FirstName = "Update",
                LastName = "Test",
                Password = "Password123!",
                ConfirmPassword = "Password123!",
                Roles = new List<string> { "Patient" },
                device_id = "test-device"
            };
            var regResponse = await _client.PostAsJsonAsync("/api/Auth/register", registerModel);
            var authData = await regResponse.Content.ReadFromJsonAsync<AuthResponse>();

            var newUsername = "new_" + suffix;
            var updateRequest = new { newUsername = newUsername };

            var request = new HttpRequestMessage(HttpMethod.Post, "/api/Auth/edit-username");
            request.Content = JsonContent.Create(updateRequest);
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authData!.Token);

            // Act
            var response = await _client.SendAsync(request);

            // Assert
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginRequest = new LoginRequest(
                "nonexistentuser",
                "WrongPassword!",
                "test-device",
                "",
                "",
                ""
            );

            // Act
            var response = await _client.PostAsJsonAsync("/api/Auth/login", loginRequest);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
