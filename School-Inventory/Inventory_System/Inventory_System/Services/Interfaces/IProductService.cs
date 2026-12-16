using System.Collections.Generic;
using SchoolInventorySystem.Models;

namespace SchoolInventorySystem.Services.Interfaces
{
    public interface IProductService
    {
        List<Product> GetProducts();

        void AddProduct(Product product);

        void UpdateProduct(Product product);

        void DeleteProduct(int id);
        Product GetByQRCode(string qrcode);
        void DeductQuantity(string qrcode);
    }
}