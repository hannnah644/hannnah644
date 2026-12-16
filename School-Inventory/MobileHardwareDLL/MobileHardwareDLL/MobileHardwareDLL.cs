using System;

namespace MobileHardwareDLL
{
    public class MobileHardwareDLL
    {
        private bool _connected;

        public string Connect()
        {
            _connected = true;
            return "Mobile device connected successfully.";
        }

        public string Disconnect()
        {
            _connected = false;
            return "Mobile device disconnected.";
        }

        public bool IsConnected()
        {
            return _connected;
        }

        public string GetDeviceName()
        {
            if (!_connected)
                return "No Device Connected";

            return "USB Barcode Scanner";
        }

        public string GetStatus()
        {
            return _connected ? "Connected" : "Disconnected";
        }
    }
}