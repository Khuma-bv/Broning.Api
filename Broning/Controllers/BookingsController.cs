using AutoMapper;
using Broning.Models.Domain;
using Broning.Models.DTO;
using Broning.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Broning.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IBookingRepository bookingRepository;
        private readonly IProviderRepository providerRepository;

        public BookingsController(IMapper mapper, IBookingRepository bookingRepository, IProviderRepository providerRepository)
        {
            this.mapper = mapper;
            this.bookingRepository = bookingRepository;
            this.providerRepository = providerRepository;
        }

        // GET ALL
        // GET: /api/Bookings/
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get()
        {
            var bookingDomain = await bookingRepository.GetAll();

            if (bookingDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<List<BookingDto>>(bookingDomain));
        }

        // GET BY ID
        // GET: /api/Bookings/{id}
        [HttpGet]
        [Route("{id::Guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var bookingDomain = await bookingRepository.GetByIdAsync(id);

            if (bookingDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<BookingDto>(bookingDomain));
        }

        // CREATE
        // POST: /api/Bookings/
        [HttpPost]
        [Authorize(Roles = "SuperAdmin, Admin, Customer")]
        public async Task<IActionResult> Create([FromBody] AddBookingDto addBookingDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var bookingDomain = mapper.Map<Booking>(addBookingDto);
            bookingDomain.UserId = userId;

            await bookingRepository.CreateAsync(bookingDomain);

            return Ok(mapper.Map<BookingDto>(bookingDomain));
        }

        // UPDATE
        // PUT: /api/Bookings/{id}
        [HttpPut]
        [Route("{id::Guid}")]
        [Authorize(Roles = "SuperAdmin, Admin, Customer")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateBookingDto updateBookingDto)
        {
            var bookingDomain = mapper.Map<Booking>(updateBookingDto);

            var updatedBooking = await bookingRepository.UpdateAsync(id, bookingDomain);

            if (updatedBooking == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<BookingDto>(updatedBooking));
        }

        // DELETE
        // DELETE: /api/Bookings/{id}
        [HttpDelete]
        [Route("{id::Guid}")]
        [Authorize(Roles = "SuperAdmin, Admin, Customer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var bookingDomain = await bookingRepository.DeleteAsync(id);

            if (bookingDomain == null)
            {
                return NotFound();
            }

            return Ok("Successfully deleted");
        }

        // CANCEL
        // PUT: /api/Bookings/{id}
        [HttpPut]
        [Route("{id::Guid}/cancel")]
        [Authorize(Roles = "SuperAdmin, Admin, Customer")]
        public async Task<IActionResult> Cancel([FromRoute] Guid id)
        {
            var bookingDomain = await bookingRepository.CancelAsync(id);

            if (bookingDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<BookingDto>(bookingDomain));

        }
    }

}

