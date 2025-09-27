using Broning.Models.Domain;

namespace Broning.Repositories
{
    public interface IServiceRepository
    {
        Task<List<Service>> GetAll();
        Task<Service?> GetByIdAsync(Guid id);

        Task<Service> CreateAsync(Service service);

        Task<Service?> UpdateAsync(Guid id, Service service);

        Task<Service?> DeleteAsync(Guid id);

    }
}
