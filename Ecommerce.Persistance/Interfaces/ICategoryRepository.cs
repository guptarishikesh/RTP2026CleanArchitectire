using Ecommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Persistance.Interfaces
{
    interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();    
        Task<Category> GetCategoryByIdAsync(int id);
         Task AddAsync(Category category);
         Task UpdateAsync(Category category);
        Task DeleteAsync(int id);   
    }
}
