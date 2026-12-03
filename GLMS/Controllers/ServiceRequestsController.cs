using GLMS.Core.Interfaces;
using GLMS.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Web.Controllers
{
    [Authorize]
    public class ServiceRequestsController : Controller
    {
        private readonly IServiceRequestRepository _serviceRequestRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly UserManager<IdentityUser> _userManager;

        public ServiceRequestsController(
            IServiceRequestRepository serviceRequestRepository,
            IContractRepository contractRepository,
            IHttpClientFactory httpClientFactory,
            UserManager<IdentityUser> userManager)
        {
            _serviceRequestRepository = serviceRequestRepository;
            _contractRepository = contractRepository;
            _httpClientFactory = httpClientFactory;
            _userManager = userManager;
        }

        // GET: ServiceRequests/Create?contractId=5
        public async Task<IActionResult> Create(int contractId)
        {
            var contract = await _contractRepository.GetWithDetailsAsync(contractId);
            if (contract == null) return NotFound();

            // Clients can only raise requests on their own contracts
            if (User.IsInRole("Client"))
            {
                var userId = _userManager.GetUserId(User);
                if (contract.Client.UserId != userId)
                    return Forbid();
            }

            if (contract.Status == ContractStatus.Expired ||
                contract.Status == ContractStatus.OnHold)
            {
                TempData["Error"] = $"Cannot create a service request for a " +
                    $"contract with status: {contract.Status}. " +
                    $"Only Active contracts are allowed.";
                return RedirectToAction("Details", "Contracts",
                    new { id = contractId });
            }

            ViewBag.Contract = contract;
            ViewBag.ExchangeRate = await GetUsdToZarRateAsync();
            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest request,
            decimal exchangeRate)
        {
            var contract = await _contractRepository.GetWithDetailsAsync(request.ContractId);
            if (contract == null) return NotFound();

            // Double check ownership for clients
            if (User.IsInRole("Client"))
            {
                var userId = _userManager.GetUserId(User);
                if (contract.Client.UserId != userId)
                    return Forbid();
            }

            if (contract.Status == ContractStatus.Expired ||
                contract.Status == ContractStatus.OnHold)
            {
                ModelState.AddModelError("",
                    $"Cannot raise a request against a {contract.Status} contract.");
                ViewBag.Contract = contract;
                ViewBag.ExchangeRate = exchangeRate;
                return View(request);
            }

            request.CostZAR = request.CostUSD * exchangeRate;
            request.ExchangeRateUsed = exchangeRate;
            request.CreatedDate = DateTime.Now;

            await _serviceRequestRepository.AddAsync(request);
            await _serviceRequestRepository.SaveChangesAsync();

            return RedirectToAction("Details", "Contracts",
                new { id = request.ContractId });
        }

        // GET: ServiceRequests/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var request = await _serviceRequestRepository.GetByIdAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        private async Task<decimal> GetUsdToZarRateAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetFromJsonAsync<ExchangeRateResponse>(
                    "https://open.er-api.com/v6/latest/USD");

                if (response?.rates != null &&
                    response.rates.TryGetValue("ZAR", out decimal rate))
                    return rate;
            }
            catch { }
            return 18.50m;
        }
    }

    public class ExchangeRateResponse
    {
        public Dictionary<string, decimal>? rates { get; set; }
    }
}