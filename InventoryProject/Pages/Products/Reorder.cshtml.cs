using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using InventoryProject.Models;

namespace InventoryProject.Pages.Products
{
    public class ReorderModel : PageModel
    {
        public List<ProductInfo> lowStockProducts = new List<ProductInfo>();
        private string connectionString = "Server=localhost; Port=3306; Database=inventory_db; Uid=root; Pwd=manger;";

        public void OnGet()
        {
            try {
                using (var connection = new MySqlConnection(connectionString)) {
                    connection.Open();
                    // FILTER: Less than 5 units
                    string sql = "SELECT * FROM products WHERE quantity < 10";
                    using (var command = new MySqlCommand(sql, connection)) {
                        using (var reader = command.ExecuteReader()) {
                            while (reader.Read()) {
                                lowStockProducts.Add(new ProductInfo {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Category = reader.GetString(2),
                                    Quantity = reader.GetInt32(3),
                                    Price = reader.GetDecimal(4)
                                });
                            }
                        }
                    }
                }
            } catch (Exception ex) { 
                Console.WriteLine("Reorder List Error: " + ex.Message); 
            }
        }
    }
}