
using HospitalDesk.API.DTOs;
using HospitalDesk.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalDesk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsurancePoliciesController : ControllerBase
    {
        private readonly IInsurancePolicyService _policyService;

        public InsurancePoliciesController(
            IInsurancePolicyService policyService)
        {
            _policyService = policyService;
        }

        // GET: api/InsurancePolicies
        [HttpGet]
        public async Task<IActionResult> GetPolicies()
        {
            var policies = await _policyService.GetPoliciesAsync();

            return Ok(policies);
        }

        // GET: api/InsurancePolicies/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPolicyById(int id)
        {
            var policy = await _policyService.GetPolicyByIdAsync(id);

            if (policy == null)
            {
                return NotFound("Insurance policy not found");
            }

            return Ok(policy);
        }

        // POST: api/InsurancePolicies
        [HttpPost]
        public async Task<IActionResult> AddPolicy(
            InsurancePolicyCreateDto dto)
        {
            var policy = await _policyService.AddPolicyAsync(dto);

            if (policy == null)
            {
                return NotFound("Patient not found");
            }

            return CreatedAtAction(
                nameof(GetPolicyById),
                new { id = policy.InsurancePolicyId },
                policy);
        }
    }
}

