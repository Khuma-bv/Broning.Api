using AutoMapper;
using Broning.Models.Domain;
using Broning.Models.DTO;
using Broning.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace Broning.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceRepository serviceRepository;
        private readonly IMapper mapper;
        private readonly IProviderRepository providerRepository;

        public ServicesController(IServiceRepository serviceRepository, IMapper mapper, IProviderRepository providerRepository)
        {
            this.serviceRepository = serviceRepository;
            this.mapper = mapper;
            this.providerRepository = providerRepository;
        }

        // GET ALL
        // GET: /api/Services/
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get()
        {
            var servicesDomain = await serviceRepository.GetAll();
             
            if (servicesDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<List<ServiceDto>>(servicesDomain));
        }

        // GET BY ID
        // GET: /api/Services/{id}
        [HttpGet]
        [Route("{id::Guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var serviceDomain = await serviceRepository.GetByIdAsync(id);

            if (serviceDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<ServiceDto>(serviceDomain));
        }

        // CREATE
        // POST: /api/Services/
        [HttpPost]
        [Authorize(Roles = "SuperAdmin, Admin, Provider")]
        public async Task<IActionResult> Create([FromBody] AddServiceDto addServiceDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var serviceDomain = mapper.Map<Service>(addServiceDto);

            await serviceRepository.CreateAsync(serviceDomain);

            return Ok(mapper.Map<ServiceDto>(serviceDomain));
        }

        // UPDATE
        // PUT: /api/Services/{id}
        [HttpPut]
        [Route("{id::guid}")]
        [Authorize(Roles = "SuperAdmin, Admin, Provider")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateServiceDto updateServiceDto)
        {
            

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var provider = await providerRepository.GetProviderByUserId(userId);

            if (provider == null)
            {
                return BadRequest("Provider not found");
            }

            var serviceDomain = mapper.Map<Service>(updateServiceDto);

            serviceDomain.ProviderId = provider.Id;

            var updatedService = await serviceRepository.UpdateAsync(id, serviceDomain);
            
            if (updatedService == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<ServiceDto>(updatedService));
        }

        // DELETE
        // DELETE: /api/Services/{id}
        [HttpDelete]
        [Route("{id::Guid}")]
        [Authorize(Roles = "SuperAdmin, Admin, Provider")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var serviceDomain = await serviceRepository.DeleteAsync(id);

            if (serviceDomain == null)
            {
                return NotFound();
            }

            return Ok("Successfully deleted");
        }
    }
}
