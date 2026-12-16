using MySql.Data.MySqlClient;
using SchoolInventorySystem.Models;
using SchoolInventorySystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing.QrCode.Internal;

namespace SchoolInventorySystem.Controllers
{
    public class ProductController
    {
        private readonly IProductService productService;
        private readonly IHardwareService hardwareService;
        private string QRCode;

        public ProductController(
            IProductService productService,
            IHardwareService hardwareService)
        {
            this.productService = productService;
            this.hardwareService = hardwareService;
        }

        public List<Product> GetProducts()
        {
            return productService.GetProducts();
        }

        public void AddProduct(Product product)
        {
            productService.AddProduct(product);
        }

        public void UpdateProduct(Product product)
        {
            productService.UpdateProduct(product);
        }

        public void DeleteProduct(int id)
        {
            productService.DeleteProduct(id);
        }

        public Product GetByQRCode(string qrcode)
        {
            return productService.GetByQRCode(qrcode);
        }

        public void DeductQuantity(string qrcode)
        {
            productService.DeductQuantity(qrcode);
        }

        public void StartWifiScanner()
        {
            hardwareService.StartWifiScanner();
        }

        public void StopWifiScanner()
        {
            hardwareService.StopWifiScanner();
        }

        public event Action<string> QRCodeReceived
        {
            add { hardwareService.QRCodeReceived += value; }
            remove { hardwareService.QRCodeReceived -= value; }
        }


    }
}
