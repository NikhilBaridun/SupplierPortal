using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using SupplierPortal.CustomeAttribute;
using SUP_BAL.IRepository;
using Castle.Core.Logging;
using SUP_CORE.EFModel;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class RoleMasterController : Controller
    {
        private readonly ILogger _logger;
        private readonly IGenericRepository<RoleMasters> _genericRTRepository;
        private DropDownCollection _dropDownCollection;

        public RoleMasterController(ILogger logger, IGenericRepository<RoleMasters> genericRTRepository, DropDownCollection dropDownCollection)
        {
            _logger = logger;
            _genericRTRepository = genericRTRepository;
            _dropDownCollection = dropDownCollection;
        }
        // GET: RoleMasters
        [HttpGet]
        public ActionResult Index()
        {
            var result = _genericRTRepository.GetAll(s => s.IsDelete == false && s.Id != 1);
            return View(result);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(RoleMasters RTMaster)
        {
            if (ModelState.IsValid)
            {
                bool? dbdata = _dropDownCollection.CheckRole(RTMaster.Role);
                if (dbdata == false)
                {
                    RTMaster.IsDelete = false;
                     RTMaster.CreatedBy = Session["UserID"].ToString();
                    _genericRTRepository.Insert(RTMaster);
                    _genericRTRepository.Save();
                    this.AddNotification("Role Created Successfully!!", "Success");
                    return RedirectToAction("Index");
                }
                else
                {
                    this.AddNotification("This Role Already Exists!", "Error");
                    return View(RTMaster);
                }
            }
            else
            {
                return View(RTMaster);
            }
        }
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var RTMaster = _genericRTRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (RTMaster == null)
            {
                return HttpNotFound();
            }
            return View(RTMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RoleMasters RTMaster, int id)
        {
            if (ModelState.IsValid)
            {
                var data = _genericRTRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                data.Role = RTMaster.Role;
                data.ModifiedDate = DateTime.Now;
                data.ModifiedBy = Session["UserID"].ToString();
                _genericRTRepository.Update(data);
                _genericRTRepository.Save();
                this.AddNotification("Record Updated Successfully!!", "Info");
                return RedirectToAction("Index");
            }
            else
            {
                return View(RTMaster);
            }
        }
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var RTMaster = _genericRTRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (RTMaster == null)
            {
                return HttpNotFound();
            }
            return View(RTMaster);
        }

        // GET: /Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var data = _genericRTRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            data.IsDelete = true;
            data.ModifiedBy = Session["UserName"].ToString();
            data.ModifiedDate = DateTime.Now;
            _genericRTRepository.Update(data);
            _genericRTRepository.Save();
            this.AddNotification("Record Deleted Successfully!!", "Warning");
            return RedirectToAction("Index");
        }
    }
}
