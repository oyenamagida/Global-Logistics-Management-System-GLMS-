using GLMS.Core.Factories;
using GLMS.Core.Interfaces;
using GLMS.Core.Models;
using GLMS.Core.Observers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMS.Web.Controllers
{
    [Authorize]
    public class ContractsController : Controller
    {
        private readonly IContractRepository _contractRepository;
        private readonly IClientRepository _clientRepository;
        private readonly ContractStatusManager _statusManager;
        private readonly IWebHostEnvironment _environment;
        private readonly UserManager<IdentityUser> _userManager;

        public ContractsController(
            IContractRepository contractRepository,
            IClientRepository clientRepository,
            ContractStatusManager statusManager,
            IWebHostEnvironment environment,
            UserManager<IdentityUser> userManager)
        {
            _contractRepository = contractRepository;
            _clientRepository = clientRepository;
            _statusManager = statusManager;
            _environment = environment;
            _userManager = userManager;
        }

        // GET: Contracts — Admins see all, Clients see only theirs
        public async Task<IActionResult> Index(ContractStatus? status,
            DateTime? startDate, DateTime? endDate)
        {
            IEnumerable<Contract> contracts;

            if (User.IsInRole("Client"))
            {
                // Clients only see their own contracts — no filtering allowed
                var userId = _userManager.GetUserId(User);
                contracts = await _contractRepository.GetByClientUserIdAsync(userId!);
            }
            else
            {
                // Admins can filter
                if (status.HasValue)
                    contracts = await _contractRepository.GetByStatusAsync(status.Value);
                else if (startDate.HasValue && endDate.HasValue)
                    contracts = await _contractRepository.GetByDateRangeAsync(
                        startDate.Value, endDate.Value);
                else
                    contracts = await _contractRepository.GetWithClientAsync();
            }

            ViewBag.StatusFilter = status;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.Statuses = Enum.GetValues(typeof(ContractStatus));
            ViewBag.IsAdmin = User.IsInRole("Admin");

            return View(contracts);
        }

        // GET: Contracts
        public async Task<IActionResult> Details(int id)
        {
            var contract = await _contractRepository.GetWithDetailsAsync(id);
            if (contract == null) return NotFound();

            // Clients can only view their own contracts
            if (User.IsInRole("Client"))
            {
                var userId = _userManager.GetUserId(User);
                if (contract.Client.UserId != userId)
                    return Forbid();

                return View("ClientDetails", contract);
            }

            ViewBag.IsAdmin = User.IsInRole("Admin");
            return View(contract);
        }

        // GET: Contracts/Create — FR Admin only
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var clients = await _clientRepository.GetAllAsync();
            ViewBag.Clients = new SelectList(clients, "ClientId", "Name");
            ViewBag.ServiceLevels = new SelectList(
                new[] { "Standard", "Premium", "Enterprise" });
            return View();
        }

        // POST: Contracts/Create —  FR Admin only
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(int clientId, DateTime startDate,
            DateTime endDate, string serviceLevel, IFormFile? signedAgreement)
        {
            var factory = ContractFactoryResolver.Resolve(serviceLevel);
            var contract = factory.CreateContract(clientId, startDate,
                endDate, serviceLevel);

            if (signedAgreement != null && signedAgreement.Length > 0)
            {
                var fileResult = await SaveFileAsync(signedAgreement);
                if (fileResult == null)
                {
                    ModelState.AddModelError("",
                        "Only PDF files are allowed for signed agreements.");
                    await PopulateCreateViewBags();
                    return View();
                }
                contract.SignedAgreementPath = fileResult.Value.path;
                contract.SignedAgreementFileName = fileResult.Value.fileName;
            }

            await _contractRepository.AddAsync(contract);
            await _contractRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Upload PDF — Clients can upload to their own contracts
        [Authorize(Roles = "Admin,Client")]
        public async Task<IActionResult> UploadAgreement(int id)
        {
            var contract = await _contractRepository.GetWithDetailsAsync(id);
            if (contract == null) return NotFound();

            // Clients can only upload to their own contracts
            if (User.IsInRole("Client"))
            {
                var userId = _userManager.GetUserId(User);
                if (contract.Client.UserId != userId)
                    return Forbid();
            }

            return View(contract);
        }

        // POST: Upload PDF — Clients can upload to their own contracts
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Client")]
        public async Task<IActionResult> UploadAgreement(int id, IFormFile signedAgreement)
        {
            var contract = await _contractRepository.GetByIdAsync(id);
            if (contract == null) return NotFound();

            // Clients can only upload to their own contracts
            if (User.IsInRole("Client"))
            {
                var fullContract = await _contractRepository.GetWithDetailsAsync(id);
                var userId = _userManager.GetUserId(User);
                if (fullContract?.Client.UserId != userId)
                    return Forbid();
            }

            if (signedAgreement == null || signedAgreement.Length == 0)
            {
                ModelState.AddModelError("", "Please select a file.");
                return View(contract);
            }

            var fileResult = await SaveFileAsync(signedAgreement);
            if (fileResult == null)
            {
                ModelState.AddModelError("", "Only PDF files are allowed.");
                return View(contract);
            }

            contract.SignedAgreementPath = fileResult.Value.path;
            contract.SignedAgreementFileName = fileResult.Value.fileName;

            await _contractRepository.UpdateAsync(contract);
            await _contractRepository.SaveChangesAsync();

            TempData["Message"] = "Agreement uploaded successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: UpdateStatus — Admin only
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id)
        {
            var contract = await _contractRepository.GetByIdAsync(id);
            if (contract == null) return NotFound();
            ViewBag.Statuses = Enum.GetValues(typeof(ContractStatus));
            return View(contract);
        }

        // POST: UpdateStatus — Admin only
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, ContractStatus newStatus)
        {
            var contract = await _contractRepository.GetByIdAsync(id);
            if (contract == null) return NotFound();

            await _statusManager.UpdateStatusAsync(contract, newStatus);
            await _contractRepository.UpdateAsync(contract);
            await _contractRepository.SaveChangesAsync();

            TempData["Message"] = $"Contract status updated to {newStatus}.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Download agreement
        public async Task<IActionResult> DownloadAgreement(int id)
        {
            var contract = await _contractRepository.GetWithDetailsAsync(id);
            if (contract == null || contract.SignedAgreementPath == null)
                return NotFound();

            // Clients can only download their own contracts
            if (User.IsInRole("Client"))
            {
                var userId = _userManager.GetUserId(User);
                if (contract.Client.UserId != userId)
                    return Forbid();
            }

            var filePath = Path.Combine(_environment.WebRootPath,
                contract.SignedAgreementPath);

            if (!System.IO.File.Exists(filePath)) return NotFound();

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/pdf",
                contract.SignedAgreementFileName ?? "agreement.pdf");
        }

        // GET: Delete — Admin only
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var contract = await _contractRepository.GetWithDetailsAsync(id);
            if (contract == null) return NotFound();
            return View(contract);
        }

        // POST: Delete — Admin only
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _contractRepository.DeleteAsync(id);
            await _contractRepository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ===== PRIVATE HELPERS =====

        private async Task<(string path, string fileName)?> SaveFileAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension != ".pdf") return null;

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return ($"uploads/{uniqueFileName}", file.FileName);
        }

        private async Task PopulateCreateViewBags()
        {
            var clients = await _clientRepository.GetAllAsync();
            ViewBag.Clients = new SelectList(clients, "ClientId", "Name");
            ViewBag.ServiceLevels = new SelectList(
                new[] { "Standard", "Premium", "Enterprise" });
        }
    }
}