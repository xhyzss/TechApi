using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TechApi.Models;
namespace TechApi.Controllers
{

[Route("api/[controller]")]
[ApiController]
public class InventoryController : ControllerBase
{
    [HttpPost]
    public ActionResult SaveInventoryData(Inventory  InventoryDto)
    {
        SqlConnection connection = new SqlConnection
        {
            ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=techDb;Trusted_Connection=True;MultipleActiveResultSets=true;"
        };

        SqlCommand command = new SqlCommand
        {
            CommandText = "sp_SaveInventoryData",
            CommandType = System.Data.CommandType.StoredProcedure,
            Connection = connection
        };
        command.Parameters.AddWithValue("@ProductId", InventoryDto.ProductId);
        command.Parameters.AddWithValue("@ProductName", InventoryDto.ProductName);
        command.Parameters.AddWithValue("@StockAvailble", InventoryDto.StockAvailble);
        command.Parameters.AddWithValue("@ReorderStock", InventoryDto.ReorderStock);

        connection.Open();
        command.ExecuteNonQuery();
        connection.Close();
        return Ok("Inventory data saved successfully.");
    }
}
}