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

        //UnTested Code >>>
        public ActionResult DamangedOrderInfo()
        {
            string? orderStatus = string.Empty;
            return Ok();
        }

        public ActionResult OrderTracker()
        {
            return new JsonResult(new { Message="Order tacker is perform here"});
        }
    }
}
