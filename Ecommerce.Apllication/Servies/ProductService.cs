using Ecommerce.Apllication.DTOs;
using Ecommerce.Apllication.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Apllication.Servies
{
    class ProductService : IProductService
    {

        private static List<ProductDTO> _products = new List<ProductDTO>();

        public void AddProduct(ProductDTO product)
        {
            _products.Add(product);
        }

        public void DeleteProduct(int id)
        {
            throw new NotImplementedException();
        }

        public List<ProductDTO> GetAllProducts()
        {
            return _products;
        }

        public ProductDTO GetProductById(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateProduct(int id, ProductDTO product)
        {
            throw new NotImplementedException();
        }
    }
}
