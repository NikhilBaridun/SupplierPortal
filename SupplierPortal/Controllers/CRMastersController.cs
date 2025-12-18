using Castle.Core.Logging;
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
    public class CRMastersController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<CurrencyMaster> _genericCRRepository;
        private DropDownCollection _dropDownCollection;

        public CRMastersController(ILogger logger, DropDownCollection dropDownCollection, IGenericRepository<CurrencyMaster> genericCRRepository)
        {
            _logger = logger;
            _genericCRRepository = genericCRRepository;
            _dropDownCollection = dropDownCollection;
        }
        [NoDirectAccess]
        public ActionResult Index()
        {
            var data = _genericCRRepository.GetAllQueryable(e => e.IsDelete == false).ToList();
            return View(data);
        }

        [NoDirectAccess]
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [NoDirectAccess]
        public ActionResult Create(CurrencyMaster crMaster)
        {
            if (ModelState.IsValid)
            {
                bool? Exist = _dropDownCollection.CheckCurrency(crMaster.CurrencyName);
                if (Exist == false)
                {
                    crMaster.CreatedBy = User.Identity.Name;
                    _genericCRRepository.Insert(crMaster);
                    _genericCRRepository.Save();
                    this.AddNotification("Inserted Successfully !", "Success");
                    return RedirectToAction("Index");
                }
                else
                {
                    this.AddNotification("Already Exist", "Warning");
                }
            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
            }
            return View(crMaster);
        }

        // GET: StateMasters/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var crMaster = _genericCRRepository.GetById(id);
            if (crMaster == null)
            {
                return HttpNotFound();
            }
            return View(crMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CurrencyMaster crMaster, int id)
        {
            if (ModelState.IsValid)
            {
                var statedata = _genericCRRepository.Find(s => s.Id == id).FirstOrDefault();
                statedata.CurrencyName = crMaster.CurrencyName;
                statedata.ModifiedBy = User.Identity.Name;
                statedata.ModifiedDate = DateTime.Now;
                _genericCRRepository.Update(statedata);
                _genericCRRepository.Save();
                this.AddNotification("Currency updated Successfully !", "Info");
                return RedirectToAction("Index");
            }
            else
            {
                this.AddNotification("Something is wrong", "Error");
            }
            return View(crMaster);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var crMaster = _genericCRRepository.GetById(id);
            if (crMaster == null)
            {
                return HttpNotFound();
            }
            return View(crMaster);
        }

        // POST: StateMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var crMaster = _genericCRRepository.GetById(id);
            crMaster.IsDelete = true;
            crMaster.ModifiedBy = User.Identity.Name;
            crMaster.ModifiedDate = DateTime.Now;
            _genericCRRepository.Update(crMaster);
            _genericCRRepository.Save();
            this.AddNotification("Currency deleted Successfully !", "Warning");
            return RedirectToAction("Index");
        }
    }
}