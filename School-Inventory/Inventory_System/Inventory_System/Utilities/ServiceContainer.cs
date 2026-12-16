using Inventory_System.Repositories;
using MobileHardwareDLL.Interfaces;
using MobileHardwareDLL.Services;
using SchoolInventorySystem.Repositories.Interfaces;
using SchoolInventorySystem.Services;

namespace SchoolInventorySystem.Utilities
{
    public static class ServiceContainer
    {
        public static ProductService ProductService { get; }
        public static HardwareService HardwareService { get; }

        static ServiceContainer()
        {
            IMobileHardware mobileHardware =
                new MobileHardware();

            HardwareService =
                new HardwareService(mobileHardware);

            IProductRepository productRepository =
                new ProductRepository();

            ProductService =
                new ProductService(productRepository);
        }
    }
}