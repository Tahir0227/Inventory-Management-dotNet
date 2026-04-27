using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using InventoryProject.Models;

namespace InventoryProject.Pages.Products
{
    public class IndexModel : PageModel
    {
        public List<ProductInfo> listProducts = new List<ProductInfo>();
        
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = "";

        private string connectionString = "Server=localhost; Port=3306; Database=inventory_db; Uid=root; Pwd=manger;";

        public void OnGet()
        {
            try {
                using (var connection = new MySqlConnection(connectionString)) {
                    connection.Open();
                    
                    // Modified SQL to allow searching
                    string sql = "SELECT * FROM products";
                    if (!string.IsNullOrEmpty(SearchTerm)) {
                        sql += " WHERE name LIKE @search OR category LIKE @search";
                    }

                    using (var command = new MySqlCommand(sql, connection)) {
                        if (!string.IsNullOrEmpty(SearchTerm)) {
                            command.Parameters.AddWithValue("@search", "%" + SearchTerm + "%");
                        }

                        using (var reader = command.ExecuteReader()) {
                            while (reader.Read()) {
                                listProducts.Add(new ProductInfo {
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
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}