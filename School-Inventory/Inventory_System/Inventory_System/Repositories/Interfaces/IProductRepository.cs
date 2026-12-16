using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using SchoolInventorySystem.Models;

namespace SchoolInventorySystem.Repositories.Interfaces
{
    public interface IProductRepository
    {
        List<Product> GetAll();

        void Add(Product product);

        void Update(Product product);

        void Delete(int id);

        Product GetByQRCode(string qrCode);

        void DeductQuantity(string qrCode);
    }
}