using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;

namespace Inventory_System.Services
{
    public class QrcodeService
    {
        public static object QrcodeFormat { get; private set; }

        public static void GenerateQRCode(string qrText)
        {
            var writer = new BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,

                Options = new EncodingOptions
                {
                    Width = 1000,
                    Height = 1000,
                    Margin = 8,
                    PureBarcode = true
                }
            };

            Bitmap bitmap = writer.Write(qrText);

            string folder =
                Path.Combine(
                    Application.StartupPath,
                    "QRCodes");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string filePath =
                Path.Combine(
                    folder,
                    qrText + ".png");

            bitmap.Save(
                filePath,
                ImageFormat.Png);

            MessageBox.Show(
                "QR Code saved:\n" +
                filePath);
        }
    }

}