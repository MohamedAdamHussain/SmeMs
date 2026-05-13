using Microsoft.EntityFrameworkCore;
using SmeMs.Application.Interfaces;

namespace SmeMs.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DbContext _dbContext;
        public UnitOfWork(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> SaveChangesAsync(CancellationToken token) => await _dbContext.SaveChangesAsync(token);
    }
}
