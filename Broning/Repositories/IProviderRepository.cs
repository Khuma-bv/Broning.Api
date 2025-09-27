using Broning.Models.Domain;

namespace Broning.Repositories
{
    public interface IProviderRepository
    {
        Task<List<Provider>> GetAll();
        Task<Provider?> GetByIdAsync(Guid id);

        Task<Provider> CreateAsync(Provider provider);

        Task<Provider?> UpdateAsync(Guid id, Provider provider);

        Task<Provider?> DeleteAsync(Guid id);

        Task<Provider?> GetProviderByUserId(string id);
    }
}
