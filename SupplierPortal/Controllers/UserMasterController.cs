using Castle.Core.Logging;
using SUP_BAL.BAL;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SUP_CORE.EFModelViews;
using SupplierPortal.CustomeAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class UserMasterController : Controller
    {     
        private readonly ILogger _logger;
        private readonly IGenericRepository<UserMasters> _genericUserMasterRepository;
        private readonly IGenericRepository<LoginUserMasters> _genericLgMasterRepository;
        private readonly IGenericRepository<LoginHistory> _genericLHistoryRepository;
        private readonly IGenericRepository<UserAccessMaster> _userAccessMasterRepository;
        private DropDownCollection _dropDownCollection;
        private SuppBAL _SupTrBAL;
        private VRFBAL _VRFTRBAL;
        public UserMasterController(ILogger logger, IGenericRepository<UserAccessMaster> userAccessMasterRepository, SuppBAL SupTrBAL, IGenericRepository<LoginHistory> genericLHistoryRepository, IGenericRepository<UserMasters> genericUserMasterRepository, IGenericRepository<LoginUserMasters> genericLgMasterRepository, DropDownCollection dropDownCollection,VRFBAL VRFTRBAL)
        {
            _logger = logger;
            _genericUserMasterRepository = genericUserMasterRepository;
            _genericLgMasterRepository = genericLgMasterRepository;
            _dropDownCollection = dropDownCollection;
            _genericLHistoryRepository = genericLHistoryRepository;
            _userAccessMasterRepository = userAccessMasterRepository;
            _SupTrBAL = SupTrBAL;
            _VRFTRBAL = VRFTRBAL;
        }
        // GET: UserMasters
        [HttpGet]
        public ActionResult Index()
        {
            var result = _genericLgMasterRepository.GetAll(s => s.RoleId == 4 || s.RoleId == 2 || s.RoleId == 6 || s.RoleId == 7);
            return View(result);
        }
        [HttpGet]
        public ActionResult HTIndex()
        {
            var getdata = _VRFTRBAL.ListLGHDTO(); 
            return View(getdata);
        }
        [HttpGet]
        public ActionResult SPIndex()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.RoleType = _dropDownCollection.RoleTypeList(); 
            return View();
        }
        [HttpPost]
        public ActionResult Create(UserMasters UMaster)
        {
            ViewBag.RoleType = _dropDownCollection.RoleTypeList(); 
            if (ModelState.IsValid)
            {
                bool? dbdata = _dropDownCollection.CheckUserName(UMaster.UserID);
                if (dbdata == false)
                {

                    UMaster.State = "Active";
                    UMaster.CreatedBy = Session["UserID"].ToString();
                    _genericUserMasterRepository.Insert(UMaster);
                    _genericUserMasterRepository.Save();
                    this.AddNotification("User Created Successfully!!", "Success");
                    return RedirectToAction("Index");
                }
                else
                {
                    this.AddNotification("This Buyer Already Exists!", "Error");
                    return View(UMaster);
                }
            }
            else
            {
                this.AddNotification("Please Fill Required Details!!", "Error");
                return View(UMaster);
            }

        }
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var UMaster = _genericUserMasterRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (UMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.RoleType = _dropDownCollection.RoleTypeList(); 
            return View(UMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UserMasters UMaster, int id)
        {
            if (ModelState.IsValid)
            {
                var data = _genericUserMasterRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                data.RoleId = UMaster.RoleId;
                data.UserID = UMaster.UserID;
                data.UserName = UMaster.UserName;
                //data.Password = UMaster.Password;
                data.EmailID = UMaster.EmailID;
                data.Active = UMaster.Active;
                data.PO = UMaster.PO;
                data.ModifiedDate = DateTime.Now;
                data.ModifiedBy = Session["UserID"].ToString();
                _genericUserMasterRepository.Update(data);
                _genericUserMasterRepository.Save(); 
                this.AddNotification("Record Updated Successfully!!", "Info");
            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var UMaster = _genericUserMasterRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (UMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.RoleType = _dropDownCollection.RoleTypeList();
            return View(UMaster);
        }

        // GET: /Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var objtodel = _genericUserMasterRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            objtodel.Active = false;
            objtodel.IsDelete = true;
            objtodel.ModifiedBy = Session["UserID"].ToString();
            objtodel.ModifiedDate = DateTime.Now;
            _genericUserMasterRepository.Update(objtodel);
            _genericUserMasterRepository.Save();
            this.AddNotification("Record Deleted Successfully!!", "Info");
            return RedirectToAction("Index");

        }

        [HttpPost]
        public ActionResult GetSupplierTableData()
        {
            string SUserId = Session["UserID"].ToString();
            int? SRoleId = Convert.ToInt32(Session["RoleID"].ToString());
            JsonResult result = new JsonResult();
            try
            {
                var search_UID = Request.Params.Get("search_UID");
                var search_UName = Request.Params.Get("search_UName");
                string search = Request.Form.GetValues("search[value]")[0];
                string draw = Request.Form.GetValues("draw")[0];
                string order = Request.Form.GetValues("order[0][column]")[0];
                string orderDir = Request.Form.GetValues("order[0][dir]")[0];
                int startRec = Convert.ToInt32(Request.Form.GetValues("start")[0]);
                int pageSize = Convert.ToInt32(Request.Form.GetValues("length")[0]);
                List<UserMasters> data = _genericUserMasterRepository.GetAll(s => s.RoleId == 3 && s.IsDelete == false).ToList();
                if (SRoleId == 1 || SRoleId == 2 || SRoleId == 4)
                {
                    data = _SupTrBAL.ListSuppTrDTO().ToList();
                    if (!string.IsNullOrEmpty(search_UID) || !string.IsNullOrEmpty(search_UName) &&
                           !string.IsNullOrWhiteSpace(search_UID) || !string.IsNullOrWhiteSpace(search_UName))
                    {
                        // data = _SupTrBAL.FilterLikeSuppTrDTO(search).ToList();
                        data = _SupTrBAL.FilterLikeSuppTrDTO(search_UID, search_UName).ToList();
                    }
                }
                else
                {
                    data = _SupTrBAL.ListSuppTrDTO().Where(s => s.UserID == SUserId).ToList();
                    if (!string.IsNullOrEmpty(search_UID) || !string.IsNullOrEmpty(search_UName) &&
                          !string.IsNullOrWhiteSpace(search_UID) || !string.IsNullOrWhiteSpace(search_UName))
                    {
                        //data = _SupTrBAL.FilterLikeSuppTrDTO(search).ToList();
                        data = _SupTrBAL.FilterLikeSuppTrDTO(search_UID, search_UName).ToList();
                    }
                }
                int totalRecords = data.Count;
                data = SortTableData(order, orderDir, data);
                int recFilter = data.Count;
                data = data.Skip(startRec).Take(pageSize).ToList();
                var modifiedData = data.Select(d => new
                {
                    d.UserID,
                    d.UserName,
                    d.PAN,
                    d.Address1,
                    d.Address2,
                    d.Address3,
                    d.Address4,
                    d.ZipCode,
                    d.Country,
                    d.City,
                    d.State,
                    d.EmailID
                });
                var result1 = Json(new
                {
                    draw = Convert.ToInt32(draw),
                    recordsTotal = totalRecords,
                    recordsFiltered = recFilter,
                    data = modifiedData,
                    MaxJsonLength = int.MaxValue
                }, JsonRequestBehavior.AllowGet);
                result1.MaxJsonLength = Int32.MaxValue;
                return result1;
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            return result;

        }
        private List<UserMasters> SortTableData(string order, string orderDir, List<UserMasters> data)
        {
            List<UserMasters> lst = new List<UserMasters>();
            try
            {
                switch (order)
                {
                    case "0":
                        lst = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.UserID).ToList()
                                                                                                 : data.OrderBy(p => p.UserID).ToList();
                        break;
                    case "1":
                        lst = orderDir.Equals("ASC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Country).ToList()
                                                                                                 : data.OrderBy(p => p.Country).ToList();
                        break;
                    default:
                        lst = orderDir.Equals("ASC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.UserName).ToList()
                                                                                                 : data.OrderBy(p => p.UserName).ToList();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            return lst;
        }

        [HttpPost]
        public ActionResult GetLoginHistoryTableData()
        {
            JsonResult result = new JsonResult();
            try
            {
                string search = Request.Form.GetValues("search[value]")[0];
                string draw = Request.Form.GetValues("draw")[0];
                string order = Request.Form.GetValues("order[0][column]")[0];
                string orderDir = Request.Form.GetValues("order[0][dir]")[0];
                int startRec = Convert.ToInt32(Request.Form.GetValues("start")[0]);
                int pageSize = Convert.ToInt32(Request.Form.GetValues("length")[0]);
                List<LoginHistory> data = _genericLHistoryRepository.GetAll().OrderByDescending(s => s.Id).ToList();
                int totalRecords = data.Count;
                if (!string.IsNullOrEmpty(search) && !string.IsNullOrWhiteSpace(search))
                {
                    data = data.Where(p => p.UserId.ToString().ToLower().Contains(search.ToLower()) || Convert.ToDateTime(p.LoginStartTime).ToString("yyyy-MM-dd").Contains(search)).ToList();
                }
                data = SortLHTableData(order, orderDir, data);
                int recFilter = data.Count;
                data = data.Skip(startRec).Take(pageSize).ToList();
                var modifiedData = data.Select(d => new
                {
                    d.Id, 
                    d.UserId,
                    d.UserName,
                    d.LoginStartTime,
                    d.UserIP
                });
                var result1 = Json(new
                {
                    draw = Convert.ToInt32(draw),
                    recordsTotal = totalRecords,
                    recordsFiltered = recFilter,
                    data = modifiedData,
                    MaxJsonLength = int.MaxValue
                }, JsonRequestBehavior.AllowGet);
                result1.MaxJsonLength = Int32.MaxValue;
                return result1;
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            return result;
        }
        private List<LoginHistory> SortLHTableData(string order, string orderDir, List<LoginHistory> data)
        {
            List<LoginHistory> lst = new List<LoginHistory>();
            try
            {
                switch (order)
                {
                    case "0":
                        lst = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Id).ToList()
                                                                                                 : data.OrderBy(p => p.Id).ToList();
                        break;
                    default:
                        lst = orderDir.Equals("ASC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.UserId).ToList()
                                                                                                 : data.OrderBy(p => p.UserId).ToList();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            return lst;
        }
    }
}