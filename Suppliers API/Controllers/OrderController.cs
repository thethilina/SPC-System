using Suppliers_API.Models;
using System.Linq;
using System.Web.Http;

namespace Suppliers_API.Controllers
{
    public class OrderController : ApiController
    {
        private readonly SPCDbContext db = new SPCDbContext();

        [HttpGet]
        [Route("api/orders/all")]
        public IHttpActionResult GetAllOrders()
        {
            var orders = db.Orders.Select(o => new
            {
                o.OrderID,
                o.PharmacyID,
                o.DrugID,
                DrugName = o.Drug.DrugName,
                o.Quantity,
                o.OrderDate,
                o.Status
            }).ToList();

            return Ok(orders);
        }

    
        [HttpGet]
        [Route("api/orders/{id}")]
        public IHttpActionResult GetOrder(int id)
        {
            var order = db.Orders.Where(o => o.OrderID == id)
                                 .Select(o => new
                                 {
                                     o.OrderID,
                                     o.PharmacyID,
                                     o.DrugID,
                                     DrugName = o.Drug.DrugName,
                                     o.Quantity,
                                     o.OrderDate,
                                     o.Status
                                 })
                                 .FirstOrDefault();

            if (order == null) return NotFound();
            return Ok(order);
        }

     
        [HttpPost]
        [Route("api/orders/create")]
        public IHttpActionResult CreateOrder(OrderRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var drug = db.Drugs.Find(req.DrugID);
            if (drug == null) return BadRequest("Drug not found.");

            var order = new Order
            {
                PharmacyID = req.PharmacyID,
                DrugID = req.DrugID,
                Quantity = req.Quantity,
                Status = "Pending"
            };

            db.Orders.Add(order);
            db.SaveChanges();

            return Ok(new { message = "Order created successfully.", order.OrderID });
        }

        [HttpPut]
        [Route("api/orders/update-status")]
        public IHttpActionResult UpdateOrderStatus(OrderStatusRequest req)
        {
            var order = db.Orders.Find(req.OrderID);
            if (order == null) return NotFound();

            order.Status = req.Status;
            db.SaveChanges();

            return Ok(new { message = "Order status updated." });
        }
    }

  
    public class OrderRequest
    {
        public int PharmacyID { get; set; }
        public int DrugID { get; set; }
        public int Quantity { get; set; }
    }

  
    public class OrderStatusRequest
    {
        public int OrderID { get; set; }
        public string Status { get; set; } 
    }
}
