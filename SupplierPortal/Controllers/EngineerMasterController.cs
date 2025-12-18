using Castle.Core.Logging;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SupplierPortal.CustomeAttribute;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class EngineerMasterController : Controller
    {
        private readonly ILogger _logger;
        private readonly IGenericRepository<EngineerMaster> _genericEMRepository;
        private DropDownCollection _dropDownCollection;
        public EngineerMasterController(ILogger logger, IGenericRepository<EngineerMaster> genericEMRepository, DropDownCollection dropDownCollection)
        {
            _logger = logger;
            _genericEMRepository = genericEMRepository;
            _dropDownCollection = dropDownCollection;
        }
        // GET: EngineerMaster
        [HttpGet]
        public ActionResult Index()
        {
            var result = _genericEMRepository.GetAll(s => s.Status == true && s.IsDelete == false);
            return View(result);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(EngineerMaster EMMaster)
        {
            if (ModelState.IsValid)
            {
                bool? dbdata = _dropDownCollection.CheckEngineer(EMMaster.Name,EMMaster.EmailId);
                if (dbdata == false)
                {
                     EMMaster.CreatedBy = Session["UserID"].ToString();
                    _genericEMRepository.Insert(EMMaster);
                    _genericEMRepository.Save();
                    this.AddNotification("Engineer Created Successfully!!", "Success");
                    return RedirectToAction("Index");
                }
                else
                {
                    this.AddNotification("Engineer Already Exists!", "Error");
                    return View(EMMaster);
                }
            }
            else
            {
                return View(EMMaster);
            }
        }
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var EMMaster = _genericEMRepository.Find(s => s.Id == id).FirstOrDefault();
            if (EMMaster == null)
            {
                return HttpNotFound();
            }
            return View(EMMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EngineerMaster EMMaster, int id)
        {
            if (ModelState.IsValid)
            {
                var data = _genericEMRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                data.Name = EMMaster.Name;
                data.EmailId = EMMaster.EmailId;
                data.Status = EMMaster.Status;
                data.ModifiedDate = DateTime.Now;
                data.ModifiedBy = Session["UserID"].ToString();
                _genericEMRepository.Update(data);
                _genericEMRepository.Save();
                this.AddNotification("Record Updated Successfully!!", "Info");
                return RedirectToAction("Index");
            }
            else
            {
                return View(EMMaster);
            }
        }
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var EMMaster = _genericEMRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (EMMaster == null)
            {
                return HttpNotFound();
            }
            return View(EMMaster);
        }

        // GET: /Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var data = _genericEMRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            data.IsDelete = true;
            data.ModifiedBy = Session["UserName"].ToString();
            data.ModifiedDate = DateTime.Now;
            _genericEMRepository.Update(data);
            _genericEMRepository.Save();
            this.AddNotification("Record Deleted Successfully!!", "Warning");
            return RedirectToAction("Index");
        }
    }
}