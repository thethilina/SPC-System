using Pharmacy_API.Models;
using System;
using System.Web.Http;

namespace Pharmacy_API.Controllers
{
    public class OrdersController : ApiController
    {
        private readonly PharmacyDbContext db = new PharmacyDbContext();

        // --------------------------------------
        // PLACE ORDER
        // --------------------------------------
        [HttpPost]
        [Route("api/orders/place")]
        public IHttpActionResult PlaceOrder(CreateOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newOrder = new Order
            {
                PharmacyID = dto.PharmacyID,
                DrugID = dto.DrugID,
                Quantity = dto.Quantity,
                OrderDate = DateTime.Now,
                Status = "Pending"
            };

            db.Orders.Add(newOrder);
            db.SaveChanges();

            return Ok(new { message = "Order placed successfully", newOrder.OrderID });
        }
    }
}
