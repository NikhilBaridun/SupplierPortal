using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    public class TestController : Controller
    {
        // GET: Test
        [HttpGet]
        public ActionResult Insert()
        {
            List<SUP_CORE.EFModel.Customer> customers = new List<SUP_CORE.EFModel.Customer>();
            SUP_CORE.EFModel.Customer customer = new SUP_CORE.EFModel.Customer();
            return View(customers);
        }

         
        public JsonResult Insert(List<SUP_CORE.EFModel.Customer> customers)
        {
            foreach (SUP_CORE.EFModel.Customer customer in customers)
            {
                string name = customer.Name;
                // Insert in Customer table and return inserted customerid.

                int orderId = customer.OrderId;
                decimal price = customer.Price;
                // Insert in Order table with returned customerid.
            }
            return Json(customers.Count);
        }
    }
}