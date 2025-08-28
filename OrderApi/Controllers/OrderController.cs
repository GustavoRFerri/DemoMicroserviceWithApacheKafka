using Microsoft.AspNetCore.Mvc;
using OrderApi.OrderService;
using Shared;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OrderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(IOrderService orderService) : ControllerBase
    {
        // GET: api/<ValuesController>
        [HttpGet("start-consuming-service")]
        public async Task<IActionResult> StartService()
        {
            await orderService.StartConsumingService();
            return NoContent();
        }

        // GET api/<ValuesController>/5
        [HttpGet("get-product")]
        public IActionResult GetProducts()
        {
            var products = orderService.GetProducts();
            return Ok(products);
        }        

        // POST api/<ValuesController>
        [HttpPost("add-order")]
        public IActionResult AddOrder(Order order)
        {
            orderService.AddOrder(order);
            return Ok("Order placed");
        }

        [HttpGet("order-summary")]
        public IActionResult GetOrdersSummary() => Ok(orderService.GetOrderSummary());
       
    }
}
