using BeautyParlourApp.DAL;
using BeautyParlourApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BeautyParlourApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        enum AdminOp
        {
            GetApprovalPendingStaff=5,
            GetUserByID=2,
            UpdateUserApproval=2
        }
        public IActionResult AdminPanel()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Login", "Account");

            return View();
        }

        

        public IActionResult GetPendingStaff()
        {
            var pendingStaff =  UserDAL.GetStaffList((int)AdminOp.GetApprovalPendingStaff,"false");
            return PartialView("_ApproveStaffPartial", pendingStaff);
        }

        // GET: Load ApproveStaff partial view
        public IActionResult ApproveStaffForm(int userId)
        {
            var user = UserDAL.GetUserbyID((int)AdminOp.GetUserByID,userId); // Your DAL method
           
            return PartialView("~/Views/Staff/_ApproveStaffForm.cshtml", user);

        }

        // POST: Approve Staff
        [HttpPost]
        public IActionResult ApproveStaff(Users user)
        {
            user.IsApproved= true;
            int result = UserDAL.UpdateUser(user,(int)AdminOp.UpdateUserApproval); 
            if (result > 0)
            {
                return Content("success");
            }

            return PartialView("~/Views/Staff/_ApproveStaffForm.cshtml", user); // validation or retry
        }

    }
}
