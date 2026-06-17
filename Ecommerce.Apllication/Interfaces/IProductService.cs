using Ecommerce.Apllication.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Apllication.Interfaces
{
   public interface IProductService
    {
        void AddProduct(ProductDTO product);
        List<ProductDTO> GetAllProducts();
        ProductDTO GetProductById(int id);
        void UpdateProduct(int id, ProductDTO product);
        void DeleteProduct(int id);
    }
}
