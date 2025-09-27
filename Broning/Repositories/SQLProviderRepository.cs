using Broning.Data;
using Broning.Models.Domain;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Broning.Repositories
{
    public class SQLProviderRepository : IProviderRepository
    {
        private readonly BroningDbContext dbContext;

        public SQLProviderRepository(BroningDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Provider> CreateAsync(Provider provider)
        {
            await dbContext.Providers.AddAsync(provider);
            await dbContext.SaveChangesAsync();
            return provider;
        }

        public async Task<Provider?> DeleteAsync(Guid id)
        {
            var provider = await dbContext.Providers.FirstOrDefaultAsync(x => x.Id == id);

            if (provider == null)
            {
                return null;
            }

            dbContext.Providers.Remove(provider);
            await dbContext.SaveChangesAsync();

            return provider;
        }

        public async Task<List<Provider>> GetAll()
        {
            return await dbContext.Providers.ToListAsync();
        }

        public async Task<Provider?> GetByIdAsync(Guid id)
        {
            return await dbContext.Providers.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Provider?> UpdateAsync(Guid id, Provider provider)
        {
            var existingProvider = await dbContext.Providers.FirstOrDefaultAsync(x => x.Id == id);

            if (existingProvider == null)
            {
                return null;
            }

            existingProvider.Address = provider.Address;
            existingProvider.Description = provider.Description;
            existingProvider.Name = provider.Name;
            existingProvider.Latitude = provider.Latitude;
            existingProvider.Longitude = provider.Longitude;

            await dbContext.SaveChangesAsync();

            return existingProvider;
        }

        public async Task<Provider?> GetProviderByUserId(string userId)
        {
            return await dbContext.Providers.FirstOrDefaultAsync(x => x.UserId == userId);
        }
    }
}
