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
    public class SupAuditClauseDetailsController : Controller
    {
        private readonly ILogger _logger;
        private readonly IGenericRepository<SupAuditClauseDetail> _genericAuditClauseepository;
        private readonly IGenericRepository<SupAuditClauseMaster> _genericAuditMasterrepository;
        private DropDownCollection _dropDownCollection;
        public SupAuditClauseDetailsController(ILogger logger, IGenericRepository<SupAuditClauseMaster> genericAuditMasterrepository, IGenericRepository<SupAuditClauseDetail> genericAuditClauseepository, DropDownCollection dropDownCollection)
        {
            _logger = logger;
            _genericAuditClauseepository = genericAuditClauseepository;
            _genericAuditMasterrepository = genericAuditMasterrepository;
            _dropDownCollection = dropDownCollection;
        }
        // GET: EngineerMaster
        [HttpGet]
        public ActionResult Index()
        {
            var result = _genericAuditClauseepository.GetAll(s => s.Status == true).OrderBy(s => s.ClauseName);
            return View(result);
        }
        [HttpGet]
        public ActionResult Create()
        {
            //var list = _dropDownCollection.MainClauseList();
            ViewBag.MainClauseList = _dropDownCollection.MainClauseList();
            return View();
        }
        [HttpPost]
        public ActionResult Create(SupAuditClauseDetail mm)
        {
            ViewBag.MainClauseList = _dropDownCollection.MainClauseList();
            if (ModelState.IsValid)
            {
                mm.AchievedScore = 0;
                mm.Applicbility = 1;
                mm.Remark = "";
                mm.Description = mm.Description.Replace("<br />", "\r\n");
                mm.EvaluationCritera = mm.EvaluationCritera.Replace("<br />", "\r\n");

               int dbdata = _dropDownCollection.CheckClauseDetails(mm.ClauseName.ToString(),mm.ClauseTag,mm.Description,mm.EvaluationCritera, 0);
                if (dbdata == 0)
                {
                    mm.CreatedBy = Session["UserID"].ToString();
                    mm.CreatedDate = DateTime.Now;
                    mm.Status = true;
                    _genericAuditClauseepository.Insert(mm);
                    _genericAuditClauseepository.Save();
                    this.AddNotification("Clause Details Created Successfully!!", "Success");
                    return RedirectToAction("Index");
                }
                else
                {
                    this.AddNotification("Clause Details Already Exists!", "Error");
                }
            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
            }

            return View(mm);
        }
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var EMMaster = _genericAuditClauseepository.Find(s => s.Id == id).FirstOrDefault();
            if (EMMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.MainClauseList = _dropDownCollection.MainClauseList();
            return View(EMMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SupAuditClauseDetail mm, int id)
        {
            ViewBag.MainClauseList = _dropDownCollection.MainClauseList();
            if (ModelState.IsValid)
            {
                mm.AchievedScore = 0;
                mm.Applicbility = 1;
                mm.Remark = "";
                mm.Description = mm.Description.Replace("<br />", "\r\n");
                mm.EvaluationCritera = mm.EvaluationCritera.Replace("<br />", "\r\n");
                int dbdata = _dropDownCollection.CheckClauseDetails(mm.ClauseName.ToString(),mm.ClauseTag, mm.Description, mm.EvaluationCritera, id);
                if (dbdata == 0) 
                {
                    var data = _genericAuditClauseepository.Find(s => s.Id == id && s.Status == true).FirstOrDefault();
                    data.ClauseName = mm.ClauseName;
                    data.ClauseTag = mm.ClauseTag.Trim();
                    data.Description = mm.Description;
                    data.EvaluationCritera = mm.EvaluationCritera;
                    data.Status = mm.Status;
                    data.MaxScore = mm.MaxScore;
                    data.ModifiedBy = Session["UserID"].ToString();
                    data.ModifiedDate = DateTime.Now;
                    _genericAuditClauseepository.Update(data);
                    _genericAuditClauseepository.Save();
                    this.AddNotification("Record Updated Successfully!!", "Info");
                    return RedirectToAction("Index");
                }
                else
                {
                    this.AddNotification("Clause Already Exist", "Warning");
                }
              
            }
            else
            {
                this.AddNotification("Something is wrong", "Error");
             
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
            var mm = _genericAuditClauseepository.Find(s => s.Id == id && s.Status == true).FirstOrDefault();
               //var clauseName = _genericAuditMasterrepository.Find(s => s.Id == mm.ClauseName).FirstOrDefault().ClauseName;
               //ViewBag.clauseName = clauseName;
            if (mm == null)
            {
                return HttpNotFound();
            }
            return View(mm);
        }

        // GET: /Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var data = _genericAuditClauseepository.Find(s => s.Id == id && s.Status == true).FirstOrDefault();
            data.Status = false;
            data.ModifiedBy = Session["UserID"].ToString();
            data.ModifiedDate = DateTime.Now;
            _genericAuditClauseepository.Update(data);
            _genericAuditClauseepository.Save();
            this.AddNotification("Record Deleted Successfully!!", "Warning");
            return RedirectToAction("Index");
        }
    }
}