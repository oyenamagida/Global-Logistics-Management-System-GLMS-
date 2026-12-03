
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GLMS.API.DTOs;
using Xunit;

namespace GLMS.Tests.Integration
{
    public class ServiceRequestsIntegrationTests : IClassFixture<ApiWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ServiceRequestsIntegrationTests(ApiWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private async Task<string?> GetAdminTokenAsync()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login",
                new LoginDto { Email = "admin@glms.com", Password = "Admin@1234" });

            if (!response.IsSuccessStatusCode) return null;
            var result = await response.Content
                .ReadFromJsonAsync<AuthResponseDto>();
            return result?.Token;
        }

        private void SetAuthHeader(string token) =>
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

        // ── GET /api/servicerequests/contract/{id} ────────────────────────────

        [Fact]
        public async Task GetServiceRequests_Unauthenticated_Returns401()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = null;

            // Act
            var response = await _client
                .GetAsync("/api/servicerequests/contract/1");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetServiceRequests_Authenticated_Returns200()
        {
            // Arrange
            var token = await GetAdminTokenAsync();
            Assert.NotNull(token);
            SetAuthHeader(token!);

            // Act
            var response = await _client
                .GetAsync("/api/servicerequests/contract/1");

            // Assert: returns 200 even for empty list
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetServiceRequests_Authenticated_ReturnsJsonList()
        {
            // Arrange
            var token = await GetAdminTokenAsync();
            Assert.NotNull(token);
            SetAuthHeader(token!);

            // Act
            var response = await _client
                .GetAsync("/api/servicerequests/contract/1");
            var requests = await response.Content
                .ReadFromJsonAsync<List<ServiceRequestDto>>();

            // Assert: valid JSON list returned
            Assert.NotNull(requests);
        }

        // ── POST /api/servicerequests ─────────────────────────────────────────

        [Fact]
        public async Task CreateServiceRequest_Unauthenticated_Returns401()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = null;
            var dto = new CreateServiceRequestDto
            {
                ContractId = 1,
                Description = "Test request",
                CostUSD = 100,
                ExchangeRate = 18.50m
            };

            // Act
            var response = await _client
                .PostAsJsonAsync("/api/servicerequests", dto);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CreateServiceRequest_NonExistentContract_Returns404()
        {
            // Arrange
            var token = await GetAdminTokenAsync();
            Assert.NotNull(token);
            SetAuthHeader(token!);

            var dto = new CreateServiceRequestDto
            {
                ContractId = 99999,
                Description = "Test request",
                CostUSD = 100,
                ExchangeRate = 18.50m
            };

            // Act
            var response = await _client
                .PostAsJsonAsync("/api/servicerequests", dto);

            // Assert: non-existent contract must return 404
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // ── GET /api/clients ──────────────────────────────────────────────────

        [Fact]
        public async Task GetClients_Authenticated_Returns200()
        {
            // Arrange
            var token = await GetAdminTokenAsync();
            Assert.NotNull(token);
            SetAuthHeader(token!);

            // Act
            var response = await _client.GetAsync("/api/clients");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetClients_Unauthenticated_Returns401()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = null;

            // Act
            var response = await _client.GetAsync("/api/clients");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}