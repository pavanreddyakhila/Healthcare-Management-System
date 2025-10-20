using Healthcare.API.Models;
using Healthcare.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Healthcare.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _service;
        public AppointmentController(IAppointmentService service) => _service = service;

        [HttpGet]
        public IActionResult GetAppointments() => Ok(_service.GetAppointments());

        [HttpPost]
        public IActionResult BookAppointment([FromBody] Appointment appointment)
        {
            var booked = _service.BookAppointment(appointment);
            return Ok(booked);
        }
    }
}
