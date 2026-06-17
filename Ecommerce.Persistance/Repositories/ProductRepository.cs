using Ecommerce.Domain.Entities;
using Ecommerce.Persistance.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Persistance.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDBcontext _contect;

        public ProductRepository(AppDBcontext contect)
        {
            _contect = contect;
        }   

        public async Task AddAsync(Product product)
        {
            await _contect.Products.AddAsync(product);
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _contect.Products.FindAsync(id);
            if (product != null)
            {
                _contect.Products.Remove(product);
            }
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _contect.Products.ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _contect.Products.FindAsync(id);
        }

        public async Task UpdateAsync(Product product)
        {
            await  _contect.Products.Where(p => p.Id == product.Id).ExecuteUpdateAsync
                (setters => setters
                .SetProperty(p => p.Name, product.Name)
                .SetProperty(p => p.Price, product.Price)
                .SetProperty(p => p.stock, product.stock));
        }
    }
}
