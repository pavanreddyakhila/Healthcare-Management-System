using Healthcare.API.Models;
using System.Collections.Generic;

namespace Healthcare.API.Services
{
    public interface IAppointmentService
    {
        List<Appointment> GetAppointments();
        Appointment BookAppointment(Appointment appointment);
    }
}
