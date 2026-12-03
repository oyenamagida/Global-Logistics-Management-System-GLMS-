using System.Net.Http.Json;
using GLMS.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClientsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly UserManager<IdentityUser> _userManager;


    public ClientsController(
        IHttpClientFactory httpClientFactory,
        UserManager<IdentityUser> userManager)
        {
            _httpClientFactory = httpClientFactory;
            _userManager = userManager;
        }

        // GET: Clients
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var clients = await client.GetFromJsonAsync<List<Client>>(
                "api/clients");

            return View(clients);
        }

        // GET: Clients/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var clientApi = _httpClientFactory.CreateClient("Api");

            var client = await clientApi.GetFromJsonAsync<Client>(
                $"api/clients/{id}");

            if (client == null)
                return NotFound();

            return View(client);
        }

        // GET: Clients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (!ModelState.IsValid)
                return View(client);

            var existingUser =
                await _userManager.FindByEmailAsync(client.ContactEmail);

            if (existingUser != null)
            {
                client.UserId = existingUser.Id;
            }

            var apiClient = _httpClientFactory.CreateClient("Api");

            var response =
                await apiClient.PostAsJsonAsync("api/clients", client);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Unable to create client.");
                return View(client);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Clients/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var apiClient = _httpClientFactory.CreateClient("Api");

            var client =
                await apiClient.GetFromJsonAsync<Client>(
                    $"api/clients/{id}");

            if (client == null)
                return NotFound();

            return View(client);
        }

        // POST: Clients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            if (id != client.ClientId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(client);

            var apiClient = _httpClientFactory.CreateClient("Api");

            var response =
                await apiClient.PutAsJsonAsync(
                    $"api/clients/{id}",
                    client);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Unable to update client.");
                return View(client);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Clients/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var apiClient = _httpClientFactory.CreateClient("Api");

            var client =
                await apiClient.GetFromJsonAsync<Client>(
                    $"api/clients/{id}");

            if (client == null)
                return NotFound();

            return View(client);
        }

        // POST: Clients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var apiClient = _httpClientFactory.CreateClient("Api");

            await apiClient.DeleteAsync($"api/clients/{id}");

            return RedirectToAction(nameof(Index));
        }
    }


}
