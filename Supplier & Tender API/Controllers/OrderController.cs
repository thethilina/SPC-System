using SupplierTender_API.Models;
using System;
using System.Linq;
using System.Web.Http;

namespace SupplierTender_API.Controllers
{
    public class OrderController : ApiController
    {
        SPCContext db = new SPCContext();

   
        [HttpGet]
        [Route("api/orders")]
        public IHttpActionResult GetAllOrders()
        {
            var orders = db.Orders
                .Select(o => new
                {
                    o.OrderID,
                    o.PharmacyID,
                    o.DrugID,
                    o.Quantity,
                    o.OrderDate,
                    o.Status,
                    DrugName = o.Drug.DrugName 
                })
                .ToList();

            return Ok(orders);
        }

        [HttpPut]
        [Route("api/orders/update-status/{id}")]
        public IHttpActionResult UpdateOrderStatus(int id, [FromBody] string status)
        {
            var order = db.Orders.Find(id);
            if (order == null)
                return NotFound();

            order.Status = status;
            db.SaveChanges();

            return Ok(new { Message = "Order status updated!", OrderID = order.OrderID, order.Status });
        }
    }
}
