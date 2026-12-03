using System.Net;
using System.Net.Http.Json;
using GLMS.API.DTOs;
using Xunit;

namespace GLMS.Tests.Integration
{
    public class AuthIntegrationTests : IClassFixture<ApiWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public AuthIntegrationTests(ApiWebApplicationFactory factory)
        {
            factory.InitializeDatabase();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Login_ValidCredentials_Returns200WithToken()
        {
            var loginDto = new LoginDto
            {
                Email = "admin@glms.com",
                Password = "Admin@1234"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

            Assert.NotNull(result);
            Assert.False(string.IsNullOrEmpty(result.Token));
            Assert.Equal("admin@glms.com", result.Email);
            Assert.Equal("Admin", result.Role);
        }

        [Fact]
        public async Task Login_InvalidCredentials_Returns401()
        {
            var loginDto = new LoginDto
            {
                Email = "wrong@glms.com",
                Password = "WrongPassword"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_EmptyPassword_Returns401()
        {
            var loginDto = new LoginDto
            {
                Email = "admin@glms.com",
                Password = ""
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_ClientUser_Returns200WithClientRole()
        {
            var loginDto = new LoginDto
            {
                Email = "client@glms.com",
                Password = "Client@1234"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginDto);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

            Assert.NotNull(result);
            Assert.Equal("Client", result.Role);
        }
    }
}