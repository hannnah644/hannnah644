using System;

namespace SchoolInventorySystem.Services.Interfaces
{
    public interface IHardwareService
    {

        event Action<string> QRCodeReceived;

        string GetStatus();
        void StartWifiScanner();

        void StopWifiScanner();
    }
}