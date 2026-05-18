using BeautyParlourApp.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeautyParlourApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AppointmentController : Controller
    {
      enum  AppointmentOP
        {
            GetAllAppointments=1
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetAllAppointmentsList()
        {
            var appointments = AppointmentDAL.GetAllAppointments((int)AppointmentOP.GetAllAppointments);
            return PartialView("_AppointmentListPartial", appointments);
        }
    }
}
