using Microsoft.AspNetCore.Mvc;

using HospitalDesk.API.DTOs;
using HospitalDesk.API.Services;


namespace HospitalDesk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdmissionsController : Controller
    {
        private readonly IAdmissionService _admissionService;

        public AdmissionsController(IAdmissionService admissionService)
        {
            _admissionService = admissionService;
        }

        // GET: api/Admissions
        [HttpGet]
        public async Task<IActionResult> GetAdmissions(int pageIndex,int pageLegth)
        {
            if (pageIndex <= 0)
            {
                return BadRequest($"{pageIndex} should be 1 or more.");
            }

            if (pageLegth <= 0)
            {
                return BadRequest($"{pageLegth} should be 1 or more.");
            }

            var admissions = await _admissionService.GetAdmissionsAsync(pageIndex, pageLegth);

            return Ok(admissions);
        }

        // GET: api/Admissions/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdmissionById(int id)
        {
            var admission = await _admissionService.GetAdmissionByIdAsync(id);

            if (admission == null)
            {
                return NotFound("Admission not found");
            }

            return Ok(admission);
        }

        // POST: api/Admissions
        [HttpPost]
        public async Task<IActionResult> AddAdmission(AdmissionCreateDto dto)
        {
            var admission = await _admissionService.AddAdmissionAsync(dto);

            if (admission == null)
            {
                return NotFound("Patient not found");
            }

            return CreatedAtAction(
                nameof(GetAdmissionById),
                new { id = admission.AdmissionId },
                admission);
        }
    }
}
