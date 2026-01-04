using SupplierTender_API.Models;
using System;
using System.Linq;
using System.Web.Http;

namespace SupplierTender_API.Controllers
{
    public class TenderController : ApiController
    {
        SPCContext db = new SPCContext();

        [HttpPost]
        [Route("api/tenders")]
        public IHttpActionResult CreateTender(Tender tender)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            tender.CreatedAt = DateTime.Now;
            tender.Status = "Open";
            db.Tenders.Add(tender);
            db.SaveChanges();

            return Ok(new { Message = "Tender created!", TenderID = tender.TenderID });
        }

        [HttpGet]
        [Route("api/tenders/open")]
        public IHttpActionResult GetOpenTenders()
        {
            var tenders = db.Tenders
                .Where(t => t.Status == "Open")
                .Select(t => new { t.TenderID, t.DrugID, t.RequestedQuantity, t.Status })
                .ToList();

            return Ok(tenders);
        }

        [HttpPut]
        [Route("api/tenders/{id}")]
        public IHttpActionResult UpdateTender(int id, Tender updatedTender)
        {
            var tender = db.Tenders.Find(id);
            if (tender == null) return NotFound();

            tender.RequestedQuantity = updatedTender.RequestedQuantity;
            tender.Status = updatedTender.Status;
            db.SaveChanges();

            return Ok(new { Message = "Tender updated!" });
        }
    }
}
