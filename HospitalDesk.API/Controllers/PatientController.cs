using HospitalDesk.API.Data;
using HospitalDesk.API.Models;
using Microsoft.AspNetCore.Mvc;
using HospitalDesk.API.DTOs;
using Microsoft.EntityFrameworkCore;
using HospitalDesk.API.Services;

namespace HospitalDesk.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;
        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public  async Task<IActionResult> GetPatients()
        {
            //var patient = new Patient
            //{
            //    PatientId = 1,
            //    PatientName = "Roshan",
            //    Age = 26,
            //    Gender = "Male",
            //    MobileNumber = "7517655298"
            //};
            //return Ok(patient);

            var patients = await _patientService.GetPatientsAsync();
            // return Ok(patients);

            var response = patients.Select(p => new PatientResponseDto
            {
                PatientId = p.PatientId,
                PatientName = p.PatientName,
                Age = p.Age,
                Gender = p.Gender
            }).ToList();

            return Ok(response);
        }

        ////[HttpPost]
        ////public async Task<IActionResult> AddPatient(PatientCreateDto dto)


        ////{
        ////    var patient = new Patient
        ////    {
        ////        PatientName = dto.PatientName,
        ////        Age = dto.Age,
        ////        Gender = dto.Gender,
        ////        MobileNumber = dto.MobileNumber
        ////    };

        ////   await _context.Patients.AddAsync(patient);
        ////   await _context.SaveChangesAsync();
        ////    return Ok(patient);
        ////}


        [HttpPost]
        public async Task<IActionResult> AddPatient(PatientCreateDto dto)
        {
            var patient = await _patientService.AddPatientAsync(dto);

            return Ok(patient);
        }

        ////[HttpPut("{id}")]
        ////public async Task<IActionResult> UpdatePatient(int id, PatientCreateDto dto)
        ////{
        ////    var patient = await _context.Patients.FindAsync(id);

        ////    if (patient == null)
        ////    {
        ////        return NotFound("Patient not found");
        ////    }

        ////    patient.PatientName = dto.PatientName;
        ////    patient.Age = dto.Age;
        ////    patient.Gender = dto.Gender;
        ////    patient.MobileNumber = dto.MobileNumber;

        ////    await _context.SaveChangesAsync();

        ////    return Ok(patient);
        ////}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatient(int id, PatientCreateDto dto)
        {
            var patient = await _patientService.UpdatePatientAsync(id, dto);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            return Ok(patient);
        }

        ////[HttpPatch("{id}")]
        ////public async Task<IActionResult> UpdatePatientMobile(int id, [FromBody] string mobileNumber)
        ////{
        ////    var patient = await _context.Patients.FindAsync(id);

        ////    if (patient == null)
        ////    {
        ////        return NotFound("Patient not found");
        ////    }

        ////    patient.MobileNumber = mobileNumber;

        ////    await _context.SaveChangesAsync();

        ////    return Ok(patient);
        ////}

        ////[HttpDelete("{id}")]
        ////public async Task<IActionResult> DeletePatient(int id)
        ////{
        ////    var patient = await _context.Patients.FindAsync(id);

        ////    if (patient == null)
        ////    {
        ////        return NotFound("Patient not found");
        ////    }

        ////    _context.Patients.Remove(patient);

        ////    await _context.SaveChangesAsync();

        ////    return Ok("Patient deleted successfully");
        ////}



    }
}
