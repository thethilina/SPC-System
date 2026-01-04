using SupplierTender_API.Models;
using System;
using System.Linq;
using System.Web.Http;

namespace SupplierTender_API.Controllers
{
    public class TenderProposalController : ApiController
    {
        SPCContext db = new SPCContext();

        [HttpPost]
        [Route("api/tender-proposals")]
        public IHttpActionResult SubmitProposal(TenderProposal proposal)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            proposal.ProposalDate = DateTime.Now;
            proposal.Status = "Submitted";

            db.TenderProposals.Add(proposal);
            db.SaveChanges();

            return Ok(new { Message = "Proposal submitted!", ProposalID = proposal.ProposalID });
        }

        [HttpGet]
        [Route("api/tender-proposals/by-tender/{tenderId}")]
        public IHttpActionResult GetTenderProposals(int tenderId)
        {
            var proposals = db.TenderProposals
                .Where(p => p.TenderID == tenderId)
                .Select(p => new
                {
                    p.ProposalID,
                    p.SupplierID,
                    p.OfferedPrice,
                    p.Quantity,
                    p.Status
                })
                .ToList();

            return Ok(proposals);
        }

        [HttpGet]
        [Route("api/tender-proposals/by-supplier/{supplierId}")]
        public IHttpActionResult GetProposalsBySupplier(int supplierId)
        {
            var proposals = db.TenderProposals
                .Where(p => p.SupplierID == supplierId)
                .Select(p => new
                {
                    p.ProposalID,
                    p.TenderID,
                    p.OfferedPrice,
                    p.Quantity,
                    p.Status,
                    p.ProposalDate
                })
                .ToList();

            return Ok(proposals);
        }

        [HttpPut]
        [Route("api/tender-proposals/{proposalId}")]
        public IHttpActionResult UpdateProposalStatus(int proposalId, TenderProposal updatedProposal)
        {
            var proposal = db.TenderProposals.Find(proposalId);
            if (proposal == null) return NotFound();

            proposal.Status = updatedProposal.Status;
            db.SaveChanges();

            return Ok(new { Message = "Proposal status updated!" });
        }

    }
}
