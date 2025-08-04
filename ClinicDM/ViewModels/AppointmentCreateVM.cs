using ClinicDM.Helpers;
using System.ComponentModel.DataAnnotations;

namespace ClinicDM.ViewModels
{
    public class AppointmentCreateVM
    {

        public int patientName { get; set; }

        public string DoctorName { get; set; } = null!;

        public DateTime appointmentDate { get; set; }

        

        



    }
}
