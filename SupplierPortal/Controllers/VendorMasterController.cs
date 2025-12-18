using Castle.Core.Logging;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SupplierPortal.CustomeAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text.RegularExpressions;
using SUP_BAL.BAL;
using System.Net;
using System.IO;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using SupplierPortal.Utility;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class VendorMasterController : Controller
    {
        private readonly ILogger _logger;
        private readonly IGenericRepository<VendorMaster> _genericVMRepository;
        private readonly IGenericRepository<SuppDocRel> _genericSDRepository;
        private DropDownCollection _dropDownCollection;
        private VRFBAL _VRFTrBAL;

        public VendorMasterController(ILogger logger, VRFBAL VRFTrBAL, IGenericRepository<SuppDocRel> genericSDRepository, IGenericRepository<VendorMaster> genericVMRepository, DropDownCollection dropDownCollection)
        {
            _logger = logger;
            _genericVMRepository = genericVMRepository;
            _dropDownCollection = dropDownCollection;
            _genericSDRepository = genericSDRepository;
            _VRFTrBAL = VRFTrBAL;
        }
        public ActionResult Index()
        {
            var getdata = _VRFTrBAL.ListVendorDTO();
            return View(getdata);
        }
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.CodeType = _dropDownCollection.CodeTypeList();
            ViewBag.CountryMaster_Id = _dropDownCollection.CountryList();
            ViewBag.StateMaster_Id = _dropDownCollection.StateList();
            ViewBag.CRMaster_Id = _dropDownCollection.CurrencyList();
            return View();
        }
        [HttpPost]
        public ActionResult Create(VendorMaster vmMaster)
        { //get session role
            int RoleID = (int)System.Web.HttpContext.Current.Session["RoleID"];
            ViewBag.CodeType = _dropDownCollection.CodeTypeList();
            ViewBag.CountryMaster_Id = _dropDownCollection.CountryList();
            ViewBag.StateMaster_Id = _dropDownCollection.StateList();
            ViewBag.CRMaster_Id = _dropDownCollection.CurrencyList();
            var email=vmMaster.BEmail;
            if (ModelState.IsValid)
            {
                try
                {
                    var t = _VRFTrBAL.SaveData(vmMaster, Session["UserName"].ToString());
                    if (t == null)
                    {
                        this.AddNotification("Something went wrong", NotificationType.ERROR);
                        return RedirectToAction("Index");
                    }
                    if (RoleID == 9)
                    {
                        EmailService.EmailWithVCreate(vmMaster.BEmail, vmMaster.Name);
                    }
                    this.AddNotification("Save Data Successfully", "Success");
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    _logger.Error(ex.Message);
                    this.AddNotification("Something went wrong", NotificationType.ERROR);
                    return RedirectToAction("Index");
                }
            }
            else
            {
                return View(vmMaster);
            }
        }
        [HttpGet]
        public ActionResult View(int? id)
        { 
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var VMMaster = _genericVMRepository.GetAllQueryableInclude(s => s.Id == id && s.IsDelete == false, "SuppDocRel").FirstOrDefault();
            if (VMMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.CodeType = _dropDownCollection.CodeTypeList();
            ViewBag.CountryMasterId = _dropDownCollection.CountryList();
            ViewBag.StateMasterId = _dropDownCollection.StateList();
            ViewBag.CRMasterId = _dropDownCollection.CurrencyList();
            ViewBag.SID = _dropDownCollection.StatusList();
            return View(VMMaster);

        }
        [HttpPost]
        public ActionResult View(VendorMaster vmMaster, int id)
        {
            ViewBag.CodeType = _dropDownCollection.CodeTypeList();
            ViewBag.CountryMasterId = _dropDownCollection.CountryList();
            ViewBag.StateMasterId = _dropDownCollection.StateList();
            ViewBag.CRMasterId = _dropDownCollection.CurrencyList();
            ViewBag.SID = _dropDownCollection.StatusList();
           
                try
                {
                    var VMMaster = _genericVMRepository.GetAllQueryableInclude(s => s.Id == id && s.IsDelete == false, "SuppDocRel").FirstOrDefault();
                    VMMaster.SID = vmMaster.SID;  
                    VMMaster.Status = vmMaster.Status;
                    VMMaster.BRemarks = vmMaster.BRemarks;
                    EmailService.EmailNotify(vmMaster.EmailId1, vmMaster.Status);
                    _genericVMRepository.Update(VMMaster);
                    _genericVMRepository.Save();
                    this.AddNotification("Record Updated Successfully!!", "Info");
                }
                catch (Exception ex)
                {
                    _logger.Error(ex.Message);
                    this.AddNotification("Something went wrong", NotificationType.ERROR);
                    return RedirectToAction("Index");
                }
            
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            //  string BMaiRolel =  System.Web.HttpContext.Current.Session["EmailID"].ToString();
            //get session role
            int RoleID = (int)System.Web.HttpContext.Current.Session["RoleID"];
            ViewData["disablecontrols"] = false;
           
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var VMMaster = _genericVMRepository.GetAllQueryableInclude(s => s.Id == id && s.IsDelete == false, "SuppDocRel").FirstOrDefault();
            if (VMMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.CodeType = _dropDownCollection.CodeTypeList();
            ViewBag.CountryMasterId = _dropDownCollection.CountryList();
            ViewBag.StateMasterId = _dropDownCollection.StateList();
            ViewBag.CRMasterId = _dropDownCollection.CurrencyList();
            ViewBag.SID = _dropDownCollection.StatusList();

            return View(VMMaster);

        }
        [HttpPost]
        public ActionResult Edit(VendorMaster vmMaster, int id)
        {
            ViewBag.CodeType = _dropDownCollection.CodeTypeList();
            ViewBag.CountryMasterId = _dropDownCollection.CountryList();
            ViewBag.StateMasterId = _dropDownCollection.StateList();
            ViewBag.CRMasterId = _dropDownCollection.CurrencyList();
            if (ModelState.IsValid)
            {
                try
                {
                    var t = _VRFTrBAL.EditData(vmMaster, id, Session["UserName"].ToString());
                    if (t == null)
                    {
                        this.AddNotification("Something went wrong", NotificationType.ERROR);
                        return RedirectToAction("Index");
                    }
                    this.AddNotification("Data Updated Successfully", "Success");
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    _logger.Error(ex.Message);
                    this.AddNotification("Something went wrong", NotificationType.ERROR);
                    return RedirectToAction("Index");
                }
            }
            else
            {
                return View(vmMaster);
            }
        }
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var VMaster = _genericVMRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (VMaster == null)
            {
                return HttpNotFound();
            }
            return View(VMaster);
        }

        // GET: /Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var objtodel = _genericVMRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            objtodel.IsDelete = true;
            objtodel.ModifiedBy = Session["UserID"].ToString();
            objtodel.ModifiedDate = DateTime.Now;
            _genericVMRepository.Update(objtodel);
            _genericVMRepository.Save();
            this.AddNotification("Record Deleted Successfully!!", "Info");
            return RedirectToAction("Index");
        }
        public FileResult DownLoadDoc(int? id)
        {
            if (id != null)
            {
                var GetPath = _genericSDRepository.Find(s => s.Id == id).FirstOrDefault();
                string path = GetPath.DocPath;
                return File(path, "application/force-download", Path.GetFileName(path));
            }
            else
            {
                return null;
            }
        }
        public JsonResult GetStateListData(int? CounTID)
        {
            var getData = _dropDownCollection.BaseONCountryStateList(CounTID);
            return Json(getData, JsonRequestBehavior.AllowGet);
        } 

    }
}