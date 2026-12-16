using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace SchoolInventorySystem.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string QRCode { get; set; }
        public string ProductName { get; set; }

        public int Quantity { get; set; }

        public string Category { get; set; }
    }
}
