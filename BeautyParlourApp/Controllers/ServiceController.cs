using BeautyParlourApp.DAL;
using BeautyParlourApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BeautyParlourApp.Controllers
{
    public class ServiceController : Controller
    {
        enum ServicesOP
        {
            GetAllServices = 1,
            GetSeviceById=2,
            AddService=1,
            UpdateService=2,
            DeleteService=3
            
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult GetAllServicesList()
        {
            var services = ServiceDAL.GetServices((int)ServicesOP.GetAllServices,null);
            return PartialView("_ServiceListPartial", services);
        }


        // GET: Show the Add Service form (as partial)
        [HttpGet]
        public IActionResult AddService()
        {
            return PartialView("_AddServicePartial", new Service());
        }

        // POST: Handle form submission and insert into DB
        [HttpPost]
        public IActionResult AddService(Service model)
        {
            if (!ModelState.IsValid)
                return PartialView("_AddServicePartial", model);

            int result = ServiceDAL.InsertOrUpdateService((int)ServicesOP.AddService, model); // flag 1 = insert
            if (result > 0)
            {
                // After successful insert, return updated service list partial
                var services = ServiceDAL.GetServices((int)ServicesOP.GetAllServices,null);
                return PartialView("_ServiceListPartial", services);
            }
            else
            {
                ModelState.AddModelError("", "Something went wrong.");
                return PartialView("_AddServicePartial", model);
            }
        }


        // GET: Service/Edit/5
        public IActionResult Edit(int id)
        {
            var services =  ServiceDAL.GetServices((int)ServicesOP.GetSeviceById,id.ToString()); // Fetch from DB
            var service = services.FirstOrDefault(); // Get the first (and only) service
            return PartialView("_EditServicePartial", service);
        }

        // POST: Service/Edit
        [HttpPost]
        public IActionResult Edit(Service model)
        {
            if (!ModelState.IsValid)
                return PartialView("_EditServicePartial", model);

            int result = ServiceDAL.InsertOrUpdateService((int)ServicesOP.UpdateService, model); // 2 = flag for update

            if (result > 0)
                return Content("success");

            return PartialView("_EditServicePartial", model);

            //if (result > 0)
            //{
            //    ViewBag.SuccessMessage = "Service updated successfully!";
            //    return PartialView("_EditServicePartial", model); // return updated form with message
            //}
            //else
            //{
            //    ModelState.AddModelError("", "Failed to update service.");
            //    return PartialView("_EditServicePartial", model);
            //}
        }

        // GET: Service/Delete/5
        public IActionResult DeleteService(int id)
        {
            var services = ServiceDAL.GetServices((int)ServicesOP.GetSeviceById,id.ToString());
            var service = services.FirstOrDefault(); // Get the first (and only) service
            return PartialView("_DeleteServicePartial", service);
        }

        // POST: Delete Confirm
        [HttpPost]
        public IActionResult ConfirmDelete(int ServiceId)
        {
            int result =  ServiceDAL.DeleteService(ServiceId);
            return Content(result > 0 ? "success" : "fail");

        }

        //[HttpPost]
        //public IActionResult Create(Service model)
        //{
        //    if (!ModelState.IsValid) return View(model);
        //    ServiceDAL.AddService(model);
        //    return RedirectToAction("Manage");
        //}

        //public IActionResult Edit(int id)
        //{
        //    var service = ServiceDAL.GetServiceById(id);
        //    return View("Edit", service);
        //}

        //[HttpPost]
        //public IActionResult Edit(Service model)
        //{
        //    if (!ModelState.IsValid) return View(model);
        //    ServiceDAL.UpdateService(model);
        //    return RedirectToAction("Manage");
        //}

        //public IActionResult Delete(int id)
        //{
        //    var service = ServiceDAL.GetServiceById(id);
        //    return View("Delete", service);
        //}

        //[HttpPost, ActionName("Delete")]
        //public IActionResult DeleteConfirmed(int id)
        //{
        //    ServiceDAL.DeleteService(id);
        //    return RedirectToAction("Manage");
        //}
    }
}
