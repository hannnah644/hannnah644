using System.Net;
using System.Threading.Tasks;
using MobileHardwareDLL.Interfaces;
using System;
using System.Windows.Forms;
using System.Text;

namespace MobileHardwareDLL.Services
{
    public class MobileHardware : IMobileHardware
    {
        public event Action<string> QrCodeReceived;

        private HttpListener listener;
        private bool connected;

        public void StartWifiScanner()
        {
            listener = new HttpListener();
            listener.Prefixes.Add("http://+:5000/");
            listener.Start();

            _ = Task.Run(() =>
            {
                while (listener.IsListening)
                {
                    try
                    {
                        HttpListenerContext context =
                            listener.GetContext();

                        string requestPath =
                            context.Request.Url.AbsolutePath.ToLower();

                        if (requestPath == "/connect")
                        {
                            connected = true;

                            byte[] connectBuffer =
                                Encoding.UTF8.GetBytes("CONNECTED");

                            context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                            context.Response.StatusCode = 200;
                            context.Response.ContentLength64 = connectBuffer.Length;

                            context.Response.OutputStream.Write(connectBuffer, 0, connectBuffer.Length);
                            context.Response.OutputStream.Close();

                            // ✅ SHOW POPUP ONLY WHEN PHONE CONNECTS
                            MessageBox.Show(
                                "Phone successfully connected.",
                                "Connection Status",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            continue;
                        }

                        string barcode =
                            context.Request.QueryString["barcode"];

                        if (string.IsNullOrWhiteSpace(barcode))
                        {
                            barcode =
                                context.Request.QueryString["qrcode"];
                        }

                        if (!string.IsNullOrWhiteSpace(barcode))
                        {
                            QrCodeReceived?.Invoke(barcode);
                        }

                        string response = "OK";

                        byte[] buffer =
                            Encoding.UTF8.GetBytes(response);

                        context.Response.AddHeader("Access-Control-Allow-Origin", "*");
                        context.Response.AddHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
                        context.Response.AddHeader("Access-Control-Allow-Headers", "*");

                        context.Response.StatusCode = 200;
                        context.Response.ContentLength64 = buffer.Length;

                        context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                        context.Response.OutputStream.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            });
        }

        public void StopWifiScanner()
        {
            if (listener != null)
            {
                listener.Stop();
                listener.Close();
            }
        }
    }
}