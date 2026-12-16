using System;

namespace MobileHardwareDLL.Interfaces
{
    public interface IMobileHardware
    {

        event Action<string> QrCodeReceived;

        void StartWifiScanner();

        void StopWifiScanner();
    }
}