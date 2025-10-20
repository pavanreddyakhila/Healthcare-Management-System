using Healthcare.API.Data;
using Healthcare.API.Models;

namespace Healthcare.API.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly AppDbContext _context;
        public AppointmentService(AppDbContext context) => _context = context;

        public List<Appointment> GetAppointments() => _context.Appointments.ToList();

        public Appointment BookAppointment(Appointment appointment)
        {
            _context.Appointments.Add(appointment);
            _context.SaveChanges();
            return appointment;
        }
    }
}
