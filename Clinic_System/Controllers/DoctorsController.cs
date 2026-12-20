
//using Clinic_System.DTOs;
//using Clinic_System.Services.Interfaces;
//using Microsoft.AspNetCore.Mvc;

//namespace Clinic_System.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class DoctorsController : ControllerBase
//    {
//        private readonly IDoctorService _doctorService;

//        public DoctorsController(IDoctorService doctorService)
//        {
//            _doctorService = doctorService;
//        }

//        // GET: api/doctors
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(
//            CancellationToken ct)
//        {
//            var doctors = await _doctorService.GetAllAsync(ct);

//            return Ok(doctors);
//        }

//        // GET: api/doctors/5
//        [HttpGet("{id:int}")]
//        public async Task<ActionResult<DoctorDto>> GetById(
//            int id, CancellationToken ct)
//        {
//            var doctor = await _doctorService.GetByIdAsync(id, ct);

//            if (doctor == null)
//                return NotFound();

//            return Ok(doctor);
//        }

//        // POST: api/doctors
//        [HttpPost]
//        public async Task<ActionResult<DoctorDto>> Create(
//            CreateDoctorDto dto, CancellationToken ct)
//        {
//            var doctor = await _doctorService.CreateAsync(dto, ct);

//            if (doctor == null)
//                return NotFound("Clinic not found.");

//            return CreatedAtAction(
//                nameof(GetById),
//                new { id = doctor.Id },
//                doctor);
//        }

//        // PUT: api/doctors/5
//        [HttpPut("{id:int}")]
//        public async Task<IActionResult> Update(
//            int id, UpdateDoctorDto dto, CancellationToken ct)
//        {
//            var result = await _doctorService.UpdateAsync(id, dto, ct);

//            if (!result)
//                return NotFound();

//            return NoContent();
//        }

//        // DELETE: api/doctors/5
//        [HttpDelete("{id:int}")]
//        public async Task<IActionResult> Delete(
//            int id, CancellationToken ct)
//        {
//            var result = await _doctorService.DeleteAsync(id, ct);

//            if (!result)
//                return NotFound();

//            return NoContent();
//        }
//    }
//}
