using Suppliers_API.Models;
using System.Linq;
using System.Web.Http;

namespace Suppliers_API.Controllers
{
    public class DrugController : ApiController
    {
        private readonly SPCDbContext db = new SPCDbContext();


        [HttpPost]
        [Route("api/drugs/add")]
        public IHttpActionResult AddDrug(Drug drug)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            db.Drugs.Add(drug);
            db.SaveChanges();
            return Ok(new { message = "Drug added successfully.", drug.DrugID });
        }

     
        [HttpPut]
        [Route("api/drugs/update/{id}")]
        public IHttpActionResult UpdateDrug(int id, Drug updatedDrug)
        {
            var drug = db.Drugs.Find(id);
            if (drug == null)
                return NotFound();

            drug.DrugName = updatedDrug.DrugName;
            drug.DrugType = updatedDrug.DrugType;
         

            db.SaveChanges();
            return Ok(new { message = "Drug updated successfully." });
        }


        [HttpGet]
        [Route("api/drugs/all")]
        public IHttpActionResult GetAllDrugs()
        {
            var drugs = db.Drugs.ToList();
            return Ok(drugs);
        }


        [HttpGet]
        [Route("api/drugs/get/{id}")]
        public IHttpActionResult GetDrugById(int id)
        {
            var drug = db.Drugs.Find(id);
            if (drug == null)
                return NotFound();

            return Ok(drug);
        }





        [HttpGet]
        [Route("api/drugs/search")]
        public IHttpActionResult SearchDrug(string name)
        {
            var drugs = db.Drugs
                .Where(d => d.DrugName.Contains(name))
                .ToList();

            if (!drugs.Any())
                return NotFound();

            return Ok(drugs);
        }
    }
}
