using BeautyParlourApp.DAL;
using BeautyParlourApp.Enums;
using BeautyParlourApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BeautyParlourApp.Controllers
{
    public class CustomerController : Controller
    {
        enum CustomerOp
        {
            GetAllServices=1,
            SaveAppointment=1,
            UpdateAppointment=2,
            GetAppointmentsByCustomerId = 3,
            GetApprovedStaffLst =5
        }
        public IActionResult Dashboard()
        {
            var services = ServiceDAL.GetServices((int)CustomerOp.GetAllServices, "");
            return View(services);
        }

        [HttpGet]
        public IActionResult BookAppointment(int serviceId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new Appointment
            {
                ServiceId = serviceId,
                CustomerId = userId.Value,
                AppointmentDate = DateTime.Now,
                StatusId=(int)AppointmentStatus.Booked// Default time (or leave blank)
                
            };

            ViewBag.StaffList = UserDAL.GetStaffList((int)CustomerOp.GetApprovedStaffLst, "True")
        .Select(x => new SelectListItem
        {
            Text = x.Username,
            Value = x.UserId.ToString()
        }).ToList();

            return PartialView("_BookAppointmentPartial", model);
        }

        [HttpPost]
        public IActionResult BookAppointment(Appointment appointment)
        {
            if (!ModelState.IsValid)
                return PartialView("_BookAppointmentPartial", appointment);

            int saved = AppointmentDAL.BookOrUpdateAppointment((int)CustomerOp.SaveAppointment, appointment);
            return Content(saved >0 ?"success" : "fail");
        }

        public IActionResult MyAppointmentsPartial()
        {
            int? customerId = HttpContext.Session.GetInt32("UserId");
            if (customerId == null)
                return Unauthorized();

            var appointments = AppointmentDAL.GetAppointmentsByCustomerId((int)CustomerOp.GetAppointmentsByCustomerId,customerId.Value);
            return PartialView("_MyAppointmentsPartial", appointments);
        }


    }
}
