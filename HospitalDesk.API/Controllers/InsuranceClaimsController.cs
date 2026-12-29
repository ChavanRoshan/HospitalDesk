
using HospitalDesk.API.DTOs;
using HospitalDesk.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalDesk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsuranceClaimsController : ControllerBase
    {
        private readonly IInsuranceClaimService _claimService;

        public InsuranceClaimsController(
            IInsuranceClaimService claimService)
        {
            _claimService = claimService;
        }

         [HttpGet]
        public async Task<IActionResult> GetAllClaims(
            int pageIndex = 1,
            int pageLength = 10)
        {
            if (pageIndex < 1 || pageLength < 1)
                return BadRequest("Invalid pagination parameters.");

            if (pageLength > 100)
                return BadRequest("Page size cannot exceed 100.");

            var claims = await _claimService.GetClaimsAsync(
                pageIndex, pageLength);

            return Ok(claims);
        }


        // GET: api/InsuranceClaims/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClaimById(int id)
        {
            var claim = await _claimService.GetClaimByIdAsync(id);

            if (claim == null)
                return NotFound("Claim not found.");

            return Ok(claim);
        }

        // POST: api/InsuranceClaims
        [HttpPost]
        public async Task<IActionResult> AddClaim(
            InsuranceClaimCreateDto dto)
        {
            var claim = await _claimService.AddClaimAsync(dto);

            if (claim == null)
                return NotFound(
                    "Admission or Insurance Policy not found.");

            return CreatedAtAction(
                nameof(GetClaimById),
                new { id = claim.ClaimId },
                claim);
        }
    }
}

