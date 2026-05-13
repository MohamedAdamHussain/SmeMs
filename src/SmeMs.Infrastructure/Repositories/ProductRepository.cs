using Microsoft.EntityFrameworkCore;
using SmeMs.Application.Interfaces;
using SmeMs.Domain.Entities;
using SmeMs.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmeMs.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Products.FindAsync(new object[] {id},cancellationToken);
        }

        public async Task<Product?> GetByBarcodeAsync(string barcode, CancellationToken cancellationToken = default)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Barcode == barcode,cancellationToken);
        }

        public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Products.Where(p => p.IsActive).ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Product entity, CancellationToken cancellationToken = default) =>
            await _context.Products.AddAsync(entity,cancellationToken);
        

        public  Task UpdateAsync(Product entity, CancellationToken cancellationToken = default)
        {
            _context.Products.Update(entity);
            return Task.CompletedTask;
        }

        public  Task DeleteAsync(Product entity, CancellationToken cancellationToken = default)
        {
            _context.Products.Remove(entity);
            return Task.CompletedTask;
        }




    }
}
