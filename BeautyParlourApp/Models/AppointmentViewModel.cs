namespace BeautyParlourApp.Models
{
    public class AppointmentViewModel
    {
        public int AppointmentId { get; set; }
        public string CustomerName { get; set; }
        public string ServiceName { get; set; }
        public string? StaffName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string StatusName { get; set; }
    }

}
