using Broning.Models.Domain;

namespace Broning.Repositories
{
    public interface IBookingRepository
    {
        Task<List<Booking>> GetAll();
        Task<Booking?> GetByIdAsync(Guid id);

        Task<Booking> CreateAsync(Booking booking);

        Task<Booking?> UpdateAsync(Guid id, Booking booking);

        Task<Booking?> DeleteAsync(Guid id);

        Task<Booking?> CancelAsync(Guid id);

    }
}
