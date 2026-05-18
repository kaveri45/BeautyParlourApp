using BeautyParlourApp.Enums;
using System.ComponentModel.DataAnnotations;

namespace BeautyParlourApp.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Please select staff")]
        public int StaffId { get; set; }

        [Required]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "Please select date and time")]
        [DataType(DataType.DateTime)]
        public DateTime AppointmentDate { get; set; }


        public int StatusId { get; set; } = 1;// AppointmentStatus.Booked;


        // Add these display properties:
        //public string ServiceName { get; set; }
        //public string StaffName { get; set; }
        //public string StatusName { get; set; }
    }
}
