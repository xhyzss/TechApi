using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace TechApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        public ActionResult SaveInventoryData()
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Server;DataBase;"
            };
            return Ok("Inventory data saved successfully.");
        }
    }
}
