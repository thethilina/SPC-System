using Pharmacy_API.Models;
using System.Linq;
using System.Web.Http;

namespace Pharmacy_API.Controllers
{
    public class DrugsController : ApiController
    {
        private readonly PharmacyDbContext db = new PharmacyDbContext();

      
        [HttpGet]
        [Route("api/drugs/search")]
        public IHttpActionResult SearchDrugs(string name)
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
