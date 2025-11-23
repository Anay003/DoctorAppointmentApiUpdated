using Doctor_Appointment.Context;
using Doctor_Appointment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Appointment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : Controller
    {
        private readonly AppDbContext _db;
        public AppointmentsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("book")]
        [Authorize(Roles ="Admin, Patient")]
        public async Task<IActionResult> Book(Appointment appointment)
        {
            var slot = await _db.Slots.FindAsync(appointment.SlotId);
            if (slot == null || slot.IsBooked)
            { 
                return BadRequest("Slot unavailable"); 
            }
            try
            {
                slot.IsBooked = true;
                _db.Appointments.Add(appointment);
                await _db.SaveChangesAsync();
                return Ok(appointment);
            }
            catch (Exception ex) { 
                return BadRequest(new { Message = "Error in making appointment", details = ex.Message });
            }
        }

        [HttpGet("doctor/{doctorId}")]
        [Authorize(Roles = "Doctor, Admin")]
        public async Task<IActionResult> GetByDoctor(int doctorId)
        {
            var data = await (from a in _db.Appointments
                              join s in _db.Slots on a.SlotId equals s.Id
                              join d in _db.Doctors on s.DoctorId equals d.Id
                              join p in _db.Patients on a.PatientId equals p.Id
                              where d.Id == doctorId
                              select new
                              {
                                  AppointmentId = a.Id,
                                  PatientName = p.Name,
                                  DoctorName = d.Name,
                                  Specialization = d.Specialization,
                                  Date = s.Date,
                                  s.StartTime,
                                  s.EndTime,
                                  a.Status
                              }).ToListAsync();

            return Ok(data);
        }

        [HttpGet("all-appointments")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllAppointments()
        {
            var data = await (from a in _db.Appointments
                              join s in _db.Slots on a.SlotId equals s.Id
                              join d in _db.Doctors on s.DoctorId equals d.Id
                              join p in _db.Patients on a.PatientId equals p.Id
                              select new
                              {
                                  AppointmentId = a.Id,
                                  PatientName = p.Name,
                                  DoctorName = d.Name,
                                  Specialization = d.Specialization,
                                  Date = s.Date,
                                  s.StartTime,
                                  s.EndTime,
                                  a.Status
                              }).ToListAsync();

            return Ok(data);
        }

        [HttpPut("update-status/{id}")]
        [Authorize(Roles = "Doctor, Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var appointment = await _db.Appointments.FindAsync(id);
            if (appointment == null)
            { 
                return NotFound("Appointment not found"); 
            }

            appointment.Status = status;
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Status updated", appointment });
        }

    }
}
