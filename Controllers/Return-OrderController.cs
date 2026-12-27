using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiCoreLecture.Models;

namespace WebApiCoreLecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Return_OrderController : ControllerBase
    {
        [HttpGet]
       public JsonResult OrderStatus()
        {
            return new JsonResult(new { Message = "Order staus is Delivered" });
        }

        [HttpGet("OrderInfo")]
        public ActionResult OrderInfo()
        {
            return Ok(new Orders());
        }

        [HttpGet("DamangedOrderInfo")]
        public ActionResult DamangedOrderInfo()
        {
<<<<<<< Updated upstream
            string? status = "Pending";
=======
            string? orderStatus = "Pending";
>>>>>>> Stashed changes
            return Ok();
        }
    }
}
