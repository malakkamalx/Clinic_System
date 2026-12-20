
using Clinic_System.DTOs;
using Clinic_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController(IDoctorService doctorService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAllAsync(
            CancellationToken ct = default)
        {
            var result = await doctorService.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetByIdAsync(
            int id, CancellationToken ct = default)
        {
            var result = await doctorService.GetByIdAsync(id, ct);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<DoctorDto>> CreateAsync(
            CreateDoctorDto dto, CancellationToken ct = default)
        {
            var result = await doctorService.CreateAsync(dto, ct);

            if (result is null)
                return BadRequest();

            return CreatedAtAction(
                nameof(GetByIdAsync),
                new { id = result.Id },
                result
            );
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAsync(
            int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var result = await doctorService.UpdateAsync(id, dto, ct);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync(
            int id, CancellationToken ct = default)
        {
            var result = await doctorService.DeleteAsync(id, ct);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
