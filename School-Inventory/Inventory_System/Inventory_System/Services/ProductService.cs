using MySql.Data.MySqlClient;
using SchoolInventorySystem.Models;
using SchoolInventorySystem.Repositories.Interfaces;
using SchoolInventorySystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing.QrCode.Internal;


namespace SchoolInventorySystem.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository productRepository;

        public ProductService(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public List<Product> GetProducts()
        {
            return productRepository.GetAll();
        }

        public void AddProduct(Product product)
        {
            productRepository.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            productRepository.Update(product);
        }

        public void DeleteProduct(int id)
        {
            productRepository.Delete(id);
        }

        public Product GetByQRCode(string qrcode)
        {
            return productRepository.GetByQRCode(qrcode);
        }

        public void DeductQuantity(string qrcode)
        {
            productRepository.DeductQuantity(qrcode);
        }
    }
}