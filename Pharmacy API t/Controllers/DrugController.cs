using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Pharmacy_API_t.Models;

namespace Pharmacy_API_t.Controllers
{
    public class DrugController : ApiController
    {
        SPCContext db = new SPCContext();

        [HttpGet]
        [Route("api/drugs/search")]
        public IHttpActionResult Search(string name)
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