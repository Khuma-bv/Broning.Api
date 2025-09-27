using Broning.Data;
using Broning.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Broning.Repositories
{
    public class SQLServiceRepository : IServiceRepository
    {
        private readonly BroningDbContext dbContext;

        public SQLServiceRepository(BroningDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Service> CreateAsync(Service service)
        {
            await dbContext.Services.AddAsync(service);
            await dbContext.SaveChangesAsync();
            return service;
        }

        public async Task<Service?> DeleteAsync(Guid id)
        {
            var service = await dbContext.Services.FirstOrDefaultAsync(x => x.Id == id);

            if (service == null)
            {
                return null;
            }

            dbContext.Services.Remove(service);
            await dbContext.SaveChangesAsync();

            return service;
        }

        public async Task<List<Service>> GetAll()
        {
            return await dbContext.Services.ToListAsync();
        }

        public async Task<Service?> GetByIdAsync(Guid id)
        {
            return await dbContext.Services.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Service?> UpdateAsync(Guid id, Service service)
        {
            var existingService = await dbContext.Services.FirstOrDefaultAsync(x => x.Id == id);

            if (existingService == null)
            {
                return null;
            }

            existingService.Name = service.Name;
            existingService.Price = service.Price;
            existingService.DurationMinutes = service.DurationMinutes;
            existingService.ProviderId = service.ProviderId;
            existingService.Description = service.Description;

            await dbContext.SaveChangesAsync();

            return existingService;
        }
    }
}
