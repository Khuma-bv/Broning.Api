using AutoMapper;
using Broning.Data;
using Broning.Models.Domain;
using Broning.Models.DTO;
using Broning.Repositories;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Broning.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProvidersController : ControllerBase
    {
        private readonly IProviderRepository repository;
        private readonly IMapper mapper;

        public ProvidersController(IProviderRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        

        // GET ALL
        // GET: /api/Providers/
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var providersDomain = await repository.GetAll();

            return Ok(mapper.Map<List<ProviderDto>>(providersDomain));
        }

        // GET BY ID
        // GET: /api/providers/{id}
        [HttpGet]
        [Route("{id::Guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var providerDomain = await repository.GetByIdAsync(id);

            if (providerDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<ProviderDto>(providerDomain));
        }

        // CREATE
        // POST: /api/Providers/
        [HttpPost]
        [Authorize(Roles = "SuperAdmin, Admin, Provider")]
        public async Task<IActionResult> Create([FromBody] AddProviderDto providerRequestDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var providerDomain = mapper.Map<Provider>(providerRequestDto);
            providerDomain.UserId = userId;

            await repository.CreateAsync(providerDomain);

            var providerDto = mapper.Map<ProviderDto>(providerDomain);

            return Ok(providerDto);
        }

        // UPDATE
        // PUT: /api/providers
        [HttpPut]
        [Authorize(Roles = "SuperAdmin, Admin, Provider")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateProviderDto providerRequestDto)
        {
            var providerDomain = mapper.Map<Provider>(providerRequestDto);

            var updatedProvider = await repository.UpdateAsync(id, providerDomain);

            if (updatedProvider == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<ProviderDto>(updatedProvider));
        }

        // DELETE
        // DELETE: /api/provider/{id}
        [HttpDelete]
        [Route("{id::Guid}")]
        [Authorize(Roles = "SuperAdmin, Admin, Provider")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var provider = await repository.DeleteAsync(id);

            if (provider == null)
            {
                return NotFound();
            }

            return Ok("Successfully deleted");
        }
    }
}
