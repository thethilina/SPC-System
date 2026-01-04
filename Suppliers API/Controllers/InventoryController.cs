using Suppliers_API.Models;
using System;
using System.Linq;
using System.Web.Http;

namespace Suppliers_API.Controllers
{
    public class InventoryController : ApiController
    {
        private readonly SPCDbContext db = new SPCDbContext();

   
        [HttpPut]
        [Route("api/inventory/add-stock")]
        public IHttpActionResult AddStockByPlant(StockUpdateRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

           
            var drug = db.Drugs.Find(req.DrugID);
            if (drug == null) return BadRequest("Drug not found. Plants can only select existing drugs.");

           
            var stock = db.WarehouseStock.FirstOrDefault(x => x.DrugID == req.DrugID);
            if (stock == null)
            {
                stock = new WarehouseStock
                {
                    DrugID = req.DrugID,
                    Quantity = req.Quantity,
                    LastUpdated = DateTime.Now
                };
                db.WarehouseStock.Add(stock);
            }
            else
            {
                stock.Quantity += req.Quantity; 
                stock.LastUpdated = DateTime.Now;
            }

            db.SaveChanges();
            return Ok(new { message = "Stock updated by plant successfully." });
        }

        
        [HttpPut]
        [Route("api/inventory/spc-update")]
        public IHttpActionResult SPCUpdateStock(StockUpdateRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var stock = db.WarehouseStock.FirstOrDefault(x => x.DrugID == req.DrugID);
            if (stock == null)
            {
                stock = new WarehouseStock
                {
                    DrugID = req.DrugID,
                    Quantity = req.Quantity,
                    LastUpdated = DateTime.Now
                };
                db.WarehouseStock.Add(stock);
            }
            else
            {
                stock.Quantity = req.Quantity;
                stock.LastUpdated = DateTime.Now;
            }

            db.SaveChanges();
            return Ok(new { message = "Stock updated by SPC successfully." });
        }

        
        [HttpGet]
        [Route("api/inventory/all")]
        public IHttpActionResult GetAllStock()
        {
            var stockList = (from w in db.WarehouseStock
                             join d in db.Drugs on w.DrugID equals d.DrugID
                             select new
                             {
                                 d.DrugID,
                                 d.DrugName,
                                 d.DrugType,
                                 w.Quantity,
                                 w.LastUpdated
                             }).ToList();

            return Ok(stockList);
        }

        [HttpGet]
        [Route("api/inventory/check-stock")]
        public IHttpActionResult CheckStock(string drugName)
        {
            var stock = (from w in db.WarehouseStock
                         join d in db.Drugs on w.DrugID equals d.DrugID
                         where d.DrugName.Contains(drugName)
                         select new
                         {
                             d.DrugID,
                             d.DrugName,
                             d.DrugType,
                             w.Quantity,
                             w.LastUpdated
                         }).ToList();

            if (!stock.Any()) return NotFound();
            return Ok(stock);
        }
    }

    public class StockUpdateRequest
    {
        public int DrugID { get; set; }   
        public int Quantity { get; set; } 
    }
}
