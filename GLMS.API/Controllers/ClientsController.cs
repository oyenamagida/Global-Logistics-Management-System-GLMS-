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
    public class ClientsController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;

        public ClientsController(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        // GET /api/clients
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _clientRepository.GetAllAsync();
            var result = clients.Select(c => new ClientDto
            {
                ClientId = c.ClientId,
                Name = c.Name,
                ContactEmail = c.ContactEmail,
                ContactPhone = c.ContactPhone,
                Region = c.Region,
                IsLinked = c.UserId != null
            });
            return Ok(result);
        }

        // GET /api/clients/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            if (client == null) return NotFound();

            return Ok(new ClientDto
            {
                ClientId = client.ClientId,
                Name = client.Name,
                ContactEmail = client.ContactEmail,
                ContactPhone = client.ContactPhone,
                Region = client.Region,
                IsLinked = client.UserId != null
            });
        }
        // PUT /api/clients/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateClientDto dto)
        {
            var client = await _clientRepository.GetByIdAsync(id);

            if (client == null)
                return NotFound();

            client.Name = dto.Name;
            client.ContactEmail = dto.ContactEmail;
            client.ContactPhone = dto.ContactPhone;
            client.Region = dto.Region;

            await _clientRepository.UpdateAsync(client);
            await _clientRepository.SaveChangesAsync();

            return NoContent();
        }

        // DELETE /api/clients/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);

            if (client == null)
                return NotFound();

            await _clientRepository.DeleteAsync(id);
            await _clientRepository.SaveChangesAsync();

            return NoContent();
        }

        // POST /api/clients
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateClientDto dto)
        {
            var client = new Client
            {
                Name = dto.Name,
                ContactEmail = dto.ContactEmail,
                ContactPhone = dto.ContactPhone,
                Region = dto.Region
            };

            await _clientRepository.AddAsync(client);
            await _clientRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = client.ClientId },
                new ClientDto
                {
                    ClientId = client.ClientId,
                    Name = client.Name,
                    ContactEmail = client.ContactEmail,
                    ContactPhone = client.ContactPhone,
                    Region = client.Region
                });
        }
    }
}