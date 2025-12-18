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
    public class SupAuditClauseMasterController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<SupAuditClauseMaster> _genericAuditClauseRepository;
        private DropDownCollection _dropDownCollection;
        public SupAuditClauseMasterController(ILogger logger, DropDownCollection dropDownCollection, IGenericRepository<SupAuditClauseMaster> genericAuditClauseRepository)
        {
            _logger = logger;
            _genericAuditClauseRepository = genericAuditClauseRepository;
            _dropDownCollection = dropDownCollection;
        }
        [NoDirectAccess]
        public ActionResult Index()
        {
            var result = _genericAuditClauseRepository.Find(e => e.IsDelete == false).OrderBy(e => e.Id);
            return View(result);
        }

      
        [NoDirectAccess]
        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [NoDirectAccess]
        public ActionResult Create(SupAuditClauseMaster mm)
        {
            if (ModelState.IsValid)
            {
                int Exist = _dropDownCollection.CheckClause(mm.ClauseName,0);
                if (Exist == 0)
                {
                    mm.IsDelete = false;
                    mm.CreatedBy = Session["UserID"].ToString();
                    mm.CreatedDate = DateTime.Now;
                    mm.ClauseName.Trim();
                    _genericAuditClauseRepository.Insert(mm);
                    _genericAuditClauseRepository.Save();
                    this.AddNotification("Clause Save Successfully !", "Success");
                    //return View(countryMaster);
                    return RedirectToAction("Index");
                }
                else
                {
                    this.AddNotification("Clause Already Exist", "Warning");
                }

            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
            }

            return View(mm);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SupAuditClauseMaster mm = _genericAuditClauseRepository.GetById(id);
            if (mm == null)
            {
                return HttpNotFound();
            }
            return View(mm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [NoDirectAccess]
        public ActionResult Edit(SupAuditClauseMaster mm, int id)
        {
            if (ModelState.IsValid)
            {
                int Exist = _dropDownCollection.CheckClause(mm.ClauseName,id);
                if (Exist == 0)
                {
                    var clausedata = _genericAuditClauseRepository.Find(s => s.Id == id).FirstOrDefault();
                    clausedata.ClauseName = mm.ClauseName.Trim();
                    clausedata.IsDelete = mm.IsDelete;
                    clausedata.ModifiedBy = Session["UserID"].ToString();
                    clausedata.ModifiedDate = DateTime.Now;
                    _genericAuditClauseRepository.Update(clausedata);
                    _genericAuditClauseRepository.Save();
                    this.AddNotification("Clause updated Successfully !", "Info");
                    return RedirectToAction("Index");
                }
                else
                {
                    this.AddNotification("Clause Already Exist", "Warning");
                }

               
            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
            }
            return View(mm);
        }
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var mm = _genericAuditClauseRepository.GetById(id);
            if (mm == null)
            {
                return HttpNotFound();
            }
            return View(mm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var mm = _genericAuditClauseRepository.GetById(id);
            mm.IsDelete = true;
            mm.ModifiedBy = Session["UserID"].ToString();
            mm.ModifiedDate = DateTime.Now;
            _genericAuditClauseRepository.Update(mm);
            _genericAuditClauseRepository.Save();
            this.AddNotification("Clause deleted Successfully !", "Info");
            return RedirectToAction("Index");
        }
    }
}