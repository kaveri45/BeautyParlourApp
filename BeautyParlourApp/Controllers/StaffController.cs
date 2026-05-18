using BeautyParlourApp.DAL;
using BeautyParlourApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BeautyParlourApp.Controllers
{
    public class StaffController : Controller
    {
        //show logged in user appointments sorted by booked,cancelled completed
        //give update option to update the status (pending,completed,cancelled)

        enum StaffOp
        {
            GetAllServices = 1,
            updateAppointment=2,
            GetAppointmentsByStaffId = 3,
            GteAppointmentByAppointmentID=4

        }
        public IActionResult StaffDashboard()
        {
            //if (HttpContext.Session.GetString("Role") != "Staff" || HttpContext.Session.GetString("IsApproved") != "true")
            //{
            //    return RedirectToAction("Index", "Home");
            //}
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var appointments = AppointmentDAL.GetAppointmentsByCustomerId((int)StaffOp.GetAppointmentsByStaffId, userId.Value);

            return View(appointments);

        }


        public IActionResult EditAppointment(int id)
        {
            
            var appointment = AppointmentDAL.GetAppointmentByAppointmentId((int)StaffOp.GteAppointmentByAppointmentID, id);
            ViewBag.Services = ServiceDAL.GetServices((int)StaffOp.GetAllServices, "");
            ViewBag.StatusList = AppointmentDAL.GetAppointmentStatusList();
            return PartialView("_EditAppointmentPartial", appointment);
        }

        [HttpPost]
        public IActionResult EditAppointment(int flag,Appointment model)
        {
            int result = AppointmentDAL.BookOrUpdateAppointment((int)StaffOp.updateAppointment, model);
            if (result>0)
                return Content("success");
            else
                return Content("error");
        }


    }
}
