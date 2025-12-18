using Castle.Core.Logging;
using SUP_BAL.BAL;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SupplierPortal.CustomeAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class BPTMasterController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<BPTMaster> _genericBPTRepository;
        public BPTMasterController(ILogger logger, IGenericRepository<BPTMaster> genericBPTRepository)
        {
            _logger = logger;
            _genericBPTRepository = genericBPTRepository;
        }
        // GET: BPTMaster
        [HttpGet]
        public ActionResult Index()
        {
            var result = _genericBPTRepository.GetAll(s => s.IsDelete == false);
            return View(result);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(BPTMaster BTMaster)
        {
            if (ModelState.IsValid)
            {
                BTMaster.CreatedBy = Session["UserID"].ToString();
                _genericBPTRepository.Insert(BTMaster);
                _genericBPTRepository.Save();
                this.AddNotification("Created Successfully!!", "Success");
                return RedirectToAction("Index");
            }
            else
            {
                return View(BTMaster);
            }
        }
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var BTMaster = _genericBPTRepository.Find(s => s.Id == id).FirstOrDefault();
            if (BTMaster == null)
            {
                return HttpNotFound();
            }
            return View(BTMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BPTMaster BTMaster, int id)
        {
            if (ModelState.IsValid)
            {
                var data = _genericBPTRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                data.Code = BTMaster.Code;
                data.Type = BTMaster.Type;
                data.ModifiedDate = DateTime.Now;
                data.ModifiedBy = Session["UserID"].ToString();
                _genericBPTRepository.Update(data);
                _genericBPTRepository.Save();
                this.AddNotification("Record Updated Successfully!!", "Info");
                return RedirectToAction("Index");
            }
            else
            {
                return View(BTMaster);
            }
        }
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var BTMaster = _genericBPTRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (BTMaster == null)
            {
                return HttpNotFound();
            }
            return View(BTMaster);
        }

        // GET: /Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var data = _genericBPTRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            data.IsDelete = true;
            data.ModifiedBy = Session["UserName"].ToString();
            data.ModifiedDate = DateTime.Now;
            _genericBPTRepository.Update(data);
            _genericBPTRepository.Save();
            this.AddNotification("Record Deleted Successfully!!", "Warning");
            return RedirectToAction("Index");
        }
    }
}