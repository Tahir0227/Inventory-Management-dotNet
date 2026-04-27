using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using InventoryProject.Models;

namespace InventoryProject.Pages.Products
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public ProductInfo product { get; set; } = new ProductInfo();
        private string connectionString = "Server=localhost; Port=3306; Database=inventory_db; Uid=root; Pwd=manger;";

        public void OnGet(int id)
        {
            try {
                using (var connection = new MySqlConnection(connectionString)) {
                    connection.Open();
                    string sql = "SELECT * FROM products WHERE id=@id";
                    using (var command = new MySqlCommand(sql, connection)) {
                        command.Parameters.AddWithValue("@id", id);
                        using (var reader = command.ExecuteReader()) {
                            if (reader.Read()) {
                                product.Id = reader.GetInt32(0);
                                product.Name = reader.GetString(1);
                                product.Category = reader.GetString(2);
                                product.Quantity = reader.GetInt32(3);
                                product.Price = reader.GetDecimal(4);
                            }
                        }
                    }
                }
            } catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }

        public void OnPost()
        {
            try {
                using (var connection = new MySqlConnection(connectionString)) {
                    connection.Open();
                    string sql = "UPDATE products SET name=@name, category=@cat, quantity=@qty, price=@price WHERE id=@id";
                    using (var command = new MySqlCommand(sql, connection)) {
                        command.Parameters.AddWithValue("@name", product.Name);
                        command.Parameters.AddWithValue("@cat", product.Category);
                        command.Parameters.AddWithValue("@qty", product.Quantity);
                        command.Parameters.AddWithValue("@price", product.Price);
                        command.Parameters.AddWithValue("@id", product.Id);
                        command.ExecuteNonQuery();
                    }
                }
                Response.Redirect("/Products/Index");
            } catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }
    }
}