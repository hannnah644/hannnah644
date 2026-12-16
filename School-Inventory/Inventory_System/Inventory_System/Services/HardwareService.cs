using MobileHardwareDLL.Interfaces;
using SchoolInventorySystem.Services.Interfaces;
using System;

namespace SchoolInventorySystem.Services
{
    public class HardwareService : IHardwareService
    {
        private readonly IMobileHardware hardware;

        public HardwareService(IMobileHardware hardware)
        {
            this.hardware = hardware;
        }


        public event Action<string> QRCodeReceived
        {
            add { hardware.QrCodeReceived += value; }
            remove { hardware.QrCodeReceived -= value; }
        }

        public string GetStatus()
        {
            throw new NotImplementedException();
        }

        public void StartWifiScanner()
        {
            hardware.StartWifiScanner();
        }

        public void StopWifiScanner()
        {
            hardware.StopWifiScanner();
        }
    }
}