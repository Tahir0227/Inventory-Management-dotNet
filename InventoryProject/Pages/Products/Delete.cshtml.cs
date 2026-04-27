using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace InventoryProject.Pages.Products
{
    public class DeleteModel : PageModel
    {
        // Property to store and display the ID of the item being deleted
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        private string connectionString = "Server=localhost; Port=3306; Database=inventory_db; Uid=root; Pwd=manger;";

        public void OnGet()
        {
            // The ID is automatically populated from the URL (?id=...) 
            // because of the [BindProperty(SupportsGet = true)] attribute.
        }

        public IActionResult OnPost()
        {
            if (Id <= 0)
            {
                return RedirectToPage("/Products/Index");
            }

            try 
            {
                using (var connection = new MySqlConnection(connectionString)) 
                {
                    connection.Open();
                    // Using @id parameter to prevent SQL injection
                    string sql = "DELETE FROM products WHERE id=@id";
                    using (var command = new MySqlCommand(sql, connection)) 
                    {
                        command.Parameters.AddWithValue("@id", Id);
                        command.ExecuteNonQuery();
                    }
                }
            } 
            catch (Exception ex) 
            {
                // In a real app, you would log this error
                Console.WriteLine("Error deleting product: " + ex.Message);
            }
            
            // Redirect back to the index page after the delete operation
            return RedirectToPage("/Products/Index");
        }
    }
}