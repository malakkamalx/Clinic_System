
using Clinic_System.DTOs;
using Clinic_System.DTOs.ClinicDTOs;
using Clinic_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController(IClinicService clinicService) : ControllerBase
    {


        // GET: api/clinics
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct=default)
        {
            var clinics = await clinicService.GetAllAsync(ct);
            return Ok(clinics);
        }

        // GET: api/clinics/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
        {
            var clinic = await clinicService.GetByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }

        // POST: api/clinics
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct)
        {
            var clinic = await clinicService.CreateAsync(dto, ct);

            if (clinic == null)
                return BadRequest();

            return CreatedAtAction(nameof(GetById),new { id = clinic.Id },clinic);
        }

        // PUT: api/clinics/5
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct)
        {
            var result = await clinicService.UpdateAsync(id, dto, ct);

            return result == false?NotFound() : NoContent();
        }

        // PATCH: api/clinics/5/status
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeStatus( int id, ChangeClinicStatusDto dto, CancellationToken ct)
        {
            var result = await clinicService.ChangeStatusAsync(id, dto, ct);
            return result == false ? NotFound() : NoContent();
        }

        // DELETE: api/clinics/5
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await clinicService.DeleteAsync(id, ct);
            return result == false ? NotFound() : NoContent();

        }
    }
}
