using SupplierTender_API.Models;
using System;
using System.Linq;
using System.Web.Http;

namespace SupplierTender_API.Controllers
{
    public class SupplierController : ApiController
    {


        SPCContext db = new SPCContext();

        [HttpPost]
        [Route("api/suppliers/login")]
        public IHttpActionResult Login([FromBody] Supplier login)
        {
            if (string.IsNullOrEmpty(login.LicenseNumber) || string.IsNullOrEmpty(login.Password))
                return BadRequest("License number and password are required.");

            var supplier = db.Suppliers
                .FirstOrDefault(s => s.LicenseNumber == login.LicenseNumber && s.Password == login.Password);

            if (supplier == null)
                return Unauthorized(); 

            return Ok(new
            {
                Message = "Login successful!",
                SupplierID = supplier.SupplierID,
                SupplierName = supplier.SupplierName
            });
        }


        [HttpGet]
        [Route("api/suppliers/get/{id}")]
        public IHttpActionResult GetSupplierById(int id)
        {
            var supplier = db.Suppliers.Find(id);

            if (supplier == null)
                return NotFound();

            return Ok(new
            {
                supplier.SupplierID,
                supplier.SupplierName,
                supplier.LicenseNumber,
                supplier.ContactInfo,
                supplier.RegisteredAt
            });
        }







        [HttpPost]
        [Route("api/suppliers/register")]
        public IHttpActionResult Register(Supplier supplier)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            supplier.RegisteredAt = DateTime.Now;
            db.Suppliers.Add(supplier);
            db.SaveChanges();

            return Ok(new { Message = "Supplier registered!", SupplierID = supplier.SupplierID });
        }

        [HttpGet]
        [Route("api/suppliers/{id}/proposals")]
        public IHttpActionResult GetProposals(int id)
        {
            var proposals = db.TenderProposals
                .Where(p => p.SupplierID == id)
                .Select(p => new { p.ProposalID, p.TenderID, p.OfferedPrice, p.Quantity, p.Status })
                .ToList();

            return Ok(proposals);
        }
    }
}
