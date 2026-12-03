
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GLMS.API.DTOs;
using Xunit;

namespace GLMS.Tests.Integration
{
    public class ContractsIntegrationTests : IClassFixture<ApiWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ContractsIntegrationTests(ApiWebApplicationFactory factory)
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

        // ── GET /api/contracts ────────────────────────────────────────────────

        [Fact]
        public async Task GetContracts_Unauthenticated_Returns401()
        {
            // Arrange: clear any existing auth header
            _client.DefaultRequestHeaders.Authorization = null;

            // Act
            var response = await _client.GetAsync("/api/contracts");

            // Assert: protected endpoint must reject unauthenticated requests
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetContracts_Authenticated_Returns200()
        {
            // Arrange
            var token = await GetAdminTokenAsync();
            Assert.NotNull(token);
            SetAuthHeader(token!);

            // Act
            var response = await _client.GetAsync("/api/contracts");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetContracts_Authenticated_ReturnsJsonList()
        {
            // Arrange
            var token = await GetAdminTokenAsync();
            Assert.NotNull(token);
            SetAuthHeader(token!);

            // Act
            var response = await _client.GetAsync("/api/contracts");
            var contracts = await response.Content
                .ReadFromJsonAsync<List<ContractDto>>();

            // Assert: response is valid JSON list (may be empty)
            Assert.NotNull(contracts);
        }

        [Fact]
        public async Task GetContracts_WithStatusFilter_Returns200()
        {
            // Arrange
            var token = await GetAdminTokenAsync();
            Assert.NotNull(token);
            SetAuthHeader(token!);

            // Act: filter by Active status
            var response = await _client
                .GetAsync("/api/contracts?status=Active");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        // ── GET /api/contracts/{id} ───────────────────────────────────────────

        [Fact]
        public async Task GetContractById_NonExistent_Returns404()
        {
            // Arrange
            var token = await GetAdminTokenAsync();
            Assert.NotNull(token);
            SetAuthHeader(token!);

            // Act: request a contract that doesn't exist
            var response = await _client.GetAsync("/api/contracts/99999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // ── POST /api/contracts ───────────────────────────────────────────────

        [Fact]
        public async Task CreateContract_Unauthenticated_Returns401()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = null;
            var dto = new CreateContractDto
            {
                ClientId = 1,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(12),
                ServiceLevel = "Standard"
            };

            // Act
            var response = await _client
                .PostAsJsonAsync("/api/contracts", dto);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}