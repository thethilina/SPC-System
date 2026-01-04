using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Pharmacy_API_t.Models;
using System.Data.Entity;
namespace Pharmacy_API_t.Controllers
{
    public class OrderController : ApiController
    {
        SPCContext db = new SPCContext();

   
        [HttpPost]
        [Route("api/orders/place")]
        public IHttpActionResult PlaceOrder(Order order)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            order.OrderDate = DateTime.Now;
            order.Status = "Pending";

            db.Orders.Add(order);
            db.SaveChanges();

            return Ok(new
            {
                Message = "Order placed successfully!",
                OrderID = order.OrderID
            });
        }

        [HttpGet]
        [Route("api/orders/all")]
        public IHttpActionResult GetAllOrders()
        {
            var orders = (from o in db.Orders
                          join d in db.Drugs on o.DrugID equals d.DrugID
                          select new
                          {
                              o.OrderID,
                              o.PharmacyID,
                              o.DrugID,
                              DrugName = d.DrugName,
                              o.Quantity,
                              o.OrderDate,
                              o.Status
                          }).ToList();

            return Ok(orders);
        }

    }
}
