using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.ComponentModel.DataAnnotations;

namespace InventoryProject.Pages.Products
{
    public class CreateModel : PageModel
    {
        [BindProperty, Required] public string Name { get; set; } = "";
        [BindProperty, Required] public string Category { get; set; } = "";
        [BindProperty, Required] public int Quantity { get; set; }
        [BindProperty, Required] public decimal Price { get; set; }

        private string connectionString = "Server=localhost; Port=3306; Database=inventory_db; Uid=root; Pwd=manger;";

        public void OnPost()
        {
            if (!ModelState.IsValid) return;

            try {
                using (var connection = new MySqlConnection(connectionString)) {
                    connection.Open();
                    string sql = "INSERT INTO products (name, category, quantity, price) VALUES (@name, @cat, @qty, @price)";
                    using (var command = new MySqlCommand(sql, connection)) {
                        command.Parameters.AddWithValue("@name", Name);
                        command.Parameters.AddWithValue("@cat", Category);
                        command.Parameters.AddWithValue("@qty", Quantity);
                        command.Parameters.AddWithValue("@price", Price);
                        command.ExecuteNonQuery();
                    }
                }
                Response.Redirect("/Products/Index");
            } catch (Exception ex) { 
                Console.WriteLine("Create Error: " + ex.Message); 
            }
        }
    }
}