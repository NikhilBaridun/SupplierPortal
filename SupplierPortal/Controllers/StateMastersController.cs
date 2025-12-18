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
    public class StateMastersController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<StateMaster> _genericStateRepository;
        private DropDownCollection _dropDownCollection;

        public StateMastersController(ILogger logger, DropDownCollection dropDownCollection ,IGenericRepository<StateMaster> genericStateRepository)
        {
            _logger = logger;
            _genericStateRepository = genericStateRepository;
            _dropDownCollection = dropDownCollection;
        }
        [NoDirectAccess]
        // GET: StateMasters
        public ActionResult Index()
        {
            var ert = _genericStateRepository.GetAllQueryable(e => e.IsDelete == false).ToList();
            return View(_genericStateRepository.GetAll(e => e.IsDelete == false).ToList());
        }

   
        [NoDirectAccess]
        // GET: StateMasters/Create
        public ActionResult Create()
        {
            ViewBag.CountryMaster_Id = _dropDownCollection.CountryList();
            return View();
        }

        // POST: StateMasters/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        [NoDirectAccess]
        public ActionResult Create(StateMaster stateMaster)
        {
            ViewBag.CountryMaster_Id = _dropDownCollection.CountryList();
            if (ModelState.IsValid)
            {
                bool? Exist = _dropDownCollection.CheckState(stateMaster.StateName);
                if (Exist == false)
                {
                    stateMaster.CreatedBy = User.Identity.Name;
                    _genericStateRepository.Insert(stateMaster);
                    _genericStateRepository.Save();
                    this.AddNotification("State inserted Successfully !", "Success");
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
            return View(stateMaster);
        }

        // GET: StateMasters/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StateMaster stateMaster = _genericStateRepository.GetById(id);
            if (stateMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.CountryId = _dropDownCollection.CountryList();
            return View(stateMaster);
        }

        // POST: StateMasters/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(StateMaster stateMaster, int id)
        {
            ViewBag.CountryId = _dropDownCollection.CountryList();
            if (ModelState.IsValid)
            {
                var statedata = _genericStateRepository.Find(s => s.Id == id).FirstOrDefault();
                statedata.CountryMaster_Id = stateMaster.CountryMaster_Id;
                statedata.StateName = stateMaster.StateName;
                statedata.ModifiedBy = User.Identity.Name;
                statedata.ModifiedDate = DateTime.Now;
                _genericStateRepository.Update(statedata);
                _genericStateRepository.Save();
                this.AddNotification("State updated Successfully !", "Info");
                return RedirectToAction("Index");
            }
            else
            {
                this.AddNotification("Something is wrong", "Error");
            }
            return View(stateMaster);
        }

        // GET: StateMasters/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StateMaster stateMaster = _genericStateRepository.GetById(id);
            if (stateMaster == null)
            {
                return HttpNotFound();
            }
            return View(stateMaster);
        }

        // POST: StateMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            StateMaster stateMaster = _genericStateRepository.GetById(id);
            stateMaster.IsDelete = true;
            stateMaster.ModifiedBy = User.Identity.Name;
            stateMaster.ModifiedDate = DateTime.Now;
            _genericStateRepository.Update(stateMaster);
            _genericStateRepository.Save();
            this.AddNotification("State deleted Successfully !", "Warning");
            return RedirectToAction("Index");
        }
    }
}