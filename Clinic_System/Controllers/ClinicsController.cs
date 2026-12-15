
using Clinic_System.DTOs;
using Clinic_System.DTOs.ClinicDTOs;
using Clinic_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        // GET: api/clinics
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(
            CancellationToken ct)
        {
            var clinics = await _clinicService.GetAllAsync(ct);
            return Ok(clinics);
        }

        // GET: api/clinics/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClinicDto>> GetById(
            int id, CancellationToken ct)
        {
            var clinic = await _clinicService.GetByIdAsync(id, ct);

            if (clinic == null)
                return NotFound();

            return Ok(clinic);
        }

        // POST: api/clinics
        [HttpPost]
        public async Task<ActionResult<ClinicDto>> Create(
            CreateClinicDto dto, CancellationToken ct)
        {
            var clinic = await _clinicService.CreateAsync(dto, ct);

            if (clinic == null)
                return BadRequest();

            return CreatedAtAction(
                nameof(GetById),
                new { id = clinic.Id },
                clinic);
        }

        // PUT: api/clinics/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, UpdateClinicDto dto, CancellationToken ct)
        {
            var result = await _clinicService.UpdateAsync(id, dto, ct);

            if (!result)
                return NotFound();

            return NoContent();
        }

        // PATCH: api/clinics/5/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(
            int id, ChangeClinicStatusDto dto, CancellationToken ct)
        {
            var result = await _clinicService.ChangeStatusAsync(id, dto, ct);

            if (!result)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/clinics/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id, CancellationToken ct)
        {
            var result = await _clinicService.DeleteAsync(id, ct);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
