using Broning.Data;
using Broning.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Broning.Repositories
{
    public class SQLBookingRepository : IBookingRepository
    {
        private readonly BroningDbContext dbContext;

        public SQLBookingRepository(BroningDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Booking>> GetAll()
        {
            return await dbContext.Bookings.ToListAsync();

        }

        public async Task<Booking?> GetByIdAsync(Guid id)
        {
            var booking = await dbContext.Bookings.FirstOrDefaultAsync(x => x.Id == id);

            if (booking == null)
            {
                return null;
            }

            return booking;
        }

        public async Task<Booking> CreateAsync(Booking booking)
        {
            await dbContext.Bookings.AddAsync(booking);
            await dbContext.SaveChangesAsync();

            return booking;
        }

        public async Task<Booking?> UpdateAsync(Guid id, Booking booking)
        {
            var existingBooking = await dbContext.Bookings.FirstOrDefaultAsync(x => x.Id == id);

            if (existingBooking == null)
            {
                return null;
            }

            existingBooking.StartTime = booking.StartTime ?? existingBooking.StartTime;
            existingBooking.EndTime = booking.EndTime ?? existingBooking.EndTime;
            //existingBooking.ResourceId = booking.ResourceId;
            existingBooking.Details = booking.Details;
            existingBooking.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return existingBooking;
        }

        public async Task<Booking?> DeleteAsync(Guid id)
        {
            var booking = await dbContext.Bookings.FirstOrDefaultAsync(x => x.Id == id);

            if (booking == null)
            {
                return null;
            }

            dbContext.Bookings.Remove(booking);
            await dbContext.SaveChangesAsync();

            return booking;
        }

        public async Task<Booking?> CancelAsync(Guid id)
        {
            var booking = await dbContext.Bookings.FirstOrDefaultAsync(x => x.Id == id);

            if (booking == null)
            {
                return null;
            }

            if (booking.Status == BookingStatus.Completed)
            {
                throw new InvalidOperationException("It's impossible to cancel completed booking");
            }

            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return booking;
        }
    }
}
