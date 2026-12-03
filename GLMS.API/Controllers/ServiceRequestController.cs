using GLMS.API.DTOs;
using GLMS.Core.Interfaces;
using GLMS.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly IServiceRequestRepository _serviceRequestRepository;
        private readonly IContractRepository _contractRepository;

        public ServiceRequestsController(
            IServiceRequestRepository serviceRequestRepository,
            IContractRepository contractRepository)
        {
            _serviceRequestRepository = serviceRequestRepository;
            _contractRepository = contractRepository;
        }

        // GET /api/servicerequests/contract/5
        [HttpGet("contract/{contractId}")]
        public async Task<IActionResult> GetByContract(int contractId)
        {
            var requests = await _serviceRequestRepository
                .GetByContractIdAsync(contractId);

            var result = requests.Select(sr => new ServiceRequestDto
            {
                ServiceRequestId = sr.ServiceRequestId,
                ContractId = sr.ContractId,
                Description = sr.Description,
                CostUSD = sr.CostUSD,
                CostZAR = sr.CostZAR,
                ExchangeRateUsed = sr.ExchangeRateUsed,
                Status = sr.Status,
                CreatedDate = sr.CreatedDate
            });

            return Ok(result);
        }

        // POST /api/servicerequests
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceRequestDto dto)
        {
            var contract = await _contractRepository.GetByIdAsync(dto.ContractId);
            if (contract == null) return NotFound();

            if (contract.Status == ContractStatus.Expired ||
                contract.Status == ContractStatus.OnHold)
                return UnprocessableEntity(new
                {
                    message = $"Cannot create a service request for a " +
                              $"{contract.Status} contract."
                });

            var request = new ServiceRequest
            {
                ContractId = dto.ContractId,
                Description = dto.Description,
                CostUSD = dto.CostUSD,
                CostZAR = dto.CostUSD * dto.ExchangeRate,
                ExchangeRateUsed = dto.ExchangeRate,
                CreatedDate = DateTime.Now,
                Status = "Pending"
            };

            await _serviceRequestRepository.AddAsync(request);
            await _serviceRequestRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByContract),
                new { contractId = request.ContractId },
                new ServiceRequestDto
                {
                    ServiceRequestId = request.ServiceRequestId,
                    ContractId = request.ContractId,
                    Description = request.Description,
                    CostUSD = request.CostUSD,
                    CostZAR = request.CostZAR,
                    ExchangeRateUsed = request.ExchangeRateUsed,
                    Status = request.Status,
                    CreatedDate = request.CreatedDate
                });
        }
    }
}