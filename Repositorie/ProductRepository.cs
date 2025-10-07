using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using InventoryApp.Models;

namespace InventoryApp.Repositories
{
    public class ProductRepository
    {
        private readonly string _connectionString = "Data Source=inventory.db";

        public ProductRepository()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var tableCmd = connection.CreateCommand();
            tableCmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    Price DECIMAL NOT NULL
                );";
            tableCmd.ExecuteNonQuery();
        }

        public List<Product> GetAll()
        {
            var products = new List<Product>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var selectCmd = connection.CreateCommand();
            selectCmd.CommandText = "SELECT Id, Name, Quantity, Price FROM Products;";

            using var reader = selectCmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Quantity = reader.GetInt32(2),
                    Price = reader.GetDecimal(3)
                });
            }
            return products;
        }

        public void Add(Product product)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText =
                "INSERT INTO Products (Name, Quantity, Price) VALUES ($name, $quantity, $price);";
            insertCmd.Parameters.AddWithValue("$name", product.Name);
            insertCmd.Parameters.AddWithValue("$quantity", product.Quantity);
            insertCmd.Parameters.AddWithValue("$price", product.Price);

            insertCmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var deleteCmd = connection.CreateCommand();
            deleteCmd.CommandText = "DELETE FROM Products WHERE Id = $id;";
            deleteCmd.Parameters.AddWithValue("$id", id);
            deleteCmd.ExecuteNonQuery();
        }
    }
}
