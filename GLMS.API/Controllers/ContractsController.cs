using GLMS.API.DTOs;
using GLMS.Core.Factories;
using GLMS.Core.Interfaces;
using GLMS.Core.Models;
using GLMS.Core.Observers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ContractsController : ControllerBase
    {
        private readonly IContractRepository _contractRepository;
        private readonly ContractStatusManager _statusManager;

        public ContractsController(
            IContractRepository contractRepository,
            ContractStatusManager statusManager)
        {
            _contractRepository = contractRepository;
            _statusManager = statusManager;
        }

        // GET /api/contracts
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            IEnumerable<Contract> contracts;

            if (!string.IsNullOrEmpty(status) &&
                Enum.TryParse<ContractStatus>(status, out var parsedStatus))
                contracts = await _contractRepository.GetByStatusAsync(parsedStatus);
            else if (startDate.HasValue && endDate.HasValue)
                contracts = await _contractRepository
                    .GetByDateRangeAsync(startDate.Value, endDate.Value);
            else
                contracts = await _contractRepository.GetWithClientAsync();

            var result = contracts.Select(c => new ContractDto
            {
                ContractId = c.ContractId,
                ClientId = c.ClientId,
                ClientName = c.Client?.Name ?? string.Empty,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Status = c.Status.ToString(),
                ServiceLevel = c.ServiceLevel,
                HasSignedAgreement = c.SignedAgreementPath != null
            });

            return Ok(result);
        }

        // GET /api/contracts/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contract = await _contractRepository.GetWithDetailsAsync(id);
            if (contract == null) return NotFound();

            return Ok(new ContractDto
            {
                ContractId = contract.ContractId,
                ClientId = contract.ClientId,
                ClientName = contract.Client?.Name ?? string.Empty,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status.ToString(),
                ServiceLevel = contract.ServiceLevel,
                HasSignedAgreement = contract.SignedAgreementPath != null
            });
        }

        // POST /api/contracts
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateContractDto dto)
        {
            var factory = ContractFactoryResolver.Resolve(dto.ServiceLevel);
            var contract = factory.CreateContract(
                dto.ClientId, dto.StartDate, dto.EndDate, dto.ServiceLevel);

            await _contractRepository.AddAsync(contract);
            await _contractRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = contract.ContractId },
                new ContractDto
                {
                    ContractId = contract.ContractId,
                    ClientId = contract.ClientId,
                    StartDate = contract.StartDate,
                    EndDate = contract.EndDate,
                    Status = contract.Status.ToString(),
                    ServiceLevel = contract.ServiceLevel
                });
        }

        // PATCH /api/contracts/5/status
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(
            int id, [FromBody] UpdateContractStatusDto dto)
        {
            var contract = await _contractRepository.GetByIdAsync(id);
            if (contract == null) return NotFound();

            if (!Enum.TryParse<ContractStatus>(dto.Status, out var newStatus))
                return BadRequest(new { message = "Invalid status value." });

            await _statusManager.UpdateStatusAsync(contract, newStatus);
            await _contractRepository.UpdateAsync(contract);
            await _contractRepository.SaveChangesAsync();

            return Ok(new { message = $"Status updated to {newStatus}." });
        }

        // DELETE /api/contracts/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var contract = await _contractRepository.GetByIdAsync(id);

            if (contract == null)
                return NotFound();

            await _contractRepository.DeleteAsync(id);
            await _contractRepository.SaveChangesAsync();

            return NoContent();
        }

        // POST /api/contracts/{id}/upload
        [HttpPost("{id}/upload")]
        [Authorize(Roles = "Admin,Client")]
        public async Task<IActionResult> UploadAgreement(
            int id,
            IFormFile signedAgreement,
            [FromServices] IWebHostEnvironment environment)
        {
            var contract = await _contractRepository.GetByIdAsync(id);

            if (contract == null)
                return NotFound();

            if (signedAgreement == null || signedAgreement.Length == 0)
                return BadRequest(new { message = "No file uploaded." });

            var extension = Path.GetExtension(signedAgreement.FileName)
                .ToLowerInvariant();

            if (extension != ".pdf")
                return BadRequest(new { message = "Only PDF files are allowed." });

            var uploadsFolder = Path.Combine(
                environment.WebRootPath,
                "uploads");

            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}.pdf";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await signedAgreement.CopyToAsync(stream);
            }

            contract.SignedAgreementPath = $"uploads/{uniqueFileName}";
            contract.SignedAgreementFileName = signedAgreement.FileName;

            await _contractRepository.UpdateAsync(contract);
            await _contractRepository.SaveChangesAsync();

            return Ok(new
            {
                message = "Agreement uploaded successfully."
            });
        }


        // GET /api/contracts/{id}/download
        [HttpGet("{id}/download")]
        [Authorize]
        public async Task<IActionResult> DownloadAgreement(
            int id,
            [FromServices] IWebHostEnvironment environment)
        {
            var contract =
                await _contractRepository.GetWithDetailsAsync(id);

            if (contract == null ||
                string.IsNullOrEmpty(contract.SignedAgreementPath))
                return NotFound();

            var filePath = Path.Combine(
                environment.WebRootPath,
                contract.SignedAgreementPath);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var fileBytes =
                await System.IO.File.ReadAllBytesAsync(filePath);

            return File(
                fileBytes,
                "application/pdf",
                contract.SignedAgreementFileName ?? "agreement.pdf");
        }

        // PUT /api/contracts/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] CreateContractDto dto)
        {
            var contract = await _contractRepository.GetByIdAsync(id);

            if (contract == null)
                return NotFound();

            contract.ClientId = dto.ClientId;
            contract.StartDate = dto.StartDate;
            contract.EndDate = dto.EndDate;
            contract.ServiceLevel = dto.ServiceLevel;

            await _contractRepository.UpdateAsync(contract);
            await _contractRepository.SaveChangesAsync();

            return NoContent();
        }

        // GET /api/contracts/client/5
        [HttpGet("client/{userId}")]
        public async Task<IActionResult> GetByClient(string userId)
        {
            var contracts = await _contractRepository
                .GetByClientUserIdAsync(userId);

            var result = contracts.Select(c => new ContractDto
            {
                ContractId = c.ContractId,
                ClientId = c.ClientId,
                ClientName = c.Client?.Name ?? string.Empty,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Status = c.Status.ToString(),
                ServiceLevel = c.ServiceLevel,
                HasSignedAgreement = c.SignedAgreementPath != null
            });

            return Ok(result);
        }
    }
}