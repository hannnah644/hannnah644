using MySql.Data.MySqlClient;
using SchoolInventorySystem.Models;
using SchoolInventorySystem.Repositories.Interfaces;
using SchoolInventorySystem.Utilities;
using System;
using System.Collections.Generic;
using ZXing.QrCode.Internal;

namespace Inventory_System.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private object qrcode;

        public List<Product> GetAll()
        {
            List<Product> products = new List<Product>();

            try
            {
                using (MySqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT * FROM products";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                products.Add(new Product
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    QRCode = reader["qrcode"].ToString(),
                                    ProductName = reader["product_name"].ToString(),
                                    Quantity = Convert.ToInt32(reader["quantity"]),
                                    Category = reader["category"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                throw new Exception(
                    "Database Error: " + exception.Message);
            }

            return products;
        }

        public void Add(Product product)
        {
            try
            {
                using (MySqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query =
                    @"INSERT INTO products
(qrcode, product_name, quantity, category)
VALUES
(@qrcode, @product_name, @quantity, @category)";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@product_name",
                            product.ProductName);

                        command.Parameters.AddWithValue(
                            "@quantity",
                            product.Quantity);

                        command.Parameters.AddWithValue(
                            "@category",
                            product.Category);

                        command.Parameters.AddWithValue(
                            "@qrcode",
                            product.QRCode);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception exception)
            {
                throw new Exception(
                    "Insert Error: " + exception.Message);
            }
        }

        public void Update(Product product)
        {
            try
            {
                using (MySqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query =
                        @"UPDATE products
                        
                        SET
                            qrcode=@qrcode,
                            product_name=@product_name,
                            quantity=@quantity,
                            category=@category
                        WHERE id=@id";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@id",
                            product.Id);

                        command.Parameters.AddWithValue(
                            "@product_name",
                            product.ProductName);

                        command.Parameters.AddWithValue(
                            "@quantity",
                            product.Quantity);

                        command.Parameters.AddWithValue(
                            "@category",
                            product.Category);

                        command.Parameters.AddWithValue(
                            "@qrcode",
                            product.QRCode);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception exception)
            {
                throw new Exception(
                    "Update Error: " + exception.Message);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (MySqlConnection connection =
                    DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query =
                        "DELETE FROM products WHERE id=@id";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@id",
                            id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception exception)
            {
                throw new Exception(
                    "Delete Error: " + exception.Message);
            }
        }

        public Product GetByQRCode(string qrcode)
        {
            Product product = null;

            using (MySqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query =
                    "SELECT * FROM products WHERE qrcode=@qrcode";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@qrcode",
                        qrcode);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            product = new Product
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                ProductName =
                                    reader["product_name"].ToString(),
                                Quantity =
                                    Convert.ToInt32(reader["quantity"]),
                                Category =
                                    reader["category"].ToString(),
                                QRCode =
                                    reader["qrcode"].ToString()
                            };
                        }
                    }
                }
            }

            return product;
        }

        public void DeductQuantity(string qrcode)
        {
            using (MySqlConnection connection =
                DatabaseHelper.GetConnection())
            {
                connection.Open();

                string query =
                    @"UPDATE products
              SET quantity = quantity - 1
              WHERE qrcode=@qrcode
              AND quantity > 0";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@qrcode",
                        qrcode);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}