using Castle.Core.Logging;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SupplierPortal.CustomeAttribute;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class DrawingMasterController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<POUpload> _genericPORepository;
        private IGenericRepository<PODetailsTr> _genericPOTRRepository;
        private IGenericRepository<PMSC> _genericPMSCTrRepository;
        public DrawingMasterController(ILogger logger, IGenericRepository<PMSC> genericPMSCTrRepository, IGenericRepository<PODetailsTr> genericPOTRRepository, IGenericRepository<POUpload> genericPORepository)
        {
            _logger = logger;
            _genericPORepository = genericPORepository;
            _genericPOTRRepository = genericPOTRRepository;
            _genericPMSCTrRepository = genericPMSCTrRepository;
        }
       
        // GET: DrawingMaster
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult UploadPO()
        {
            return View();
        }
        [HttpPost]
        public ActionResult UploadPO(POUpload poMaster, HttpPostedFileBase FileUpload)
        {
            if (ModelState.IsValid)
            {
                if (FileUpload != null)
                {
                    if (FileUpload.ContentType == "application/pdf")
                    {
                        string filename = FileUpload.FileName;
                        string targetpath = Server.MapPath(@"~/DocOfPO/");
                        string pathToPDFFile = targetpath + poMaster.ItemCode + ".pdf";
                        FileUpload.SaveAs(pathToPDFFile);

                        var podata = new POUpload();
                        podata.ItemCode = poMaster.ItemCode;
                        podata.DrwNo = pathToPDFFile;
                        podata.CreatedBy = Session["UserId"].ToString();
                        podata.UserName = Session["UserName"].ToString();
                        podata.CreatedDate = DateTime.Now;
                        _genericPORepository.Insert(podata);
                        _genericPORepository.Save();
                        this.AddNotification("File Imported!!", "Success");

                        var GetPOList = _genericPOTRRepository.Find(s => s.Item == poMaster.ItemCode).ToList();
                        foreach (var item in GetPOList)
                        {
                            var UpdatePath = _genericPOTRRepository.Find(s => s.Id == item.Id).FirstOrDefault();
                            UpdatePath.GMM_Drw_Numbr = pathToPDFFile;
                            _genericPOTRRepository.Update(UpdatePath);
                            _genericPOTRRepository.Save();
                        }
                        var GetMatSubList = _genericPMSCTrRepository.Find(s => s.Parent_Item_Code == poMaster.ItemCode).ToList();
                        foreach (var item in GetMatSubList)
                        {
                            var UpdatePath = _genericPMSCTrRepository.Find(s => s.Id == item.Id).FirstOrDefault();
                            UpdatePath.GMM_Drw_Numbr = pathToPDFFile;
                            _genericPMSCTrRepository.Update(UpdatePath);
                            _genericPMSCTrRepository.Save();
                        }
                    }
                    else
                    {
                        this.AddNotification("Sorry!!Only PDF File Uploaded!", "Error");
                    }
                }
                else
                {
                    this.AddNotification("Sorry!!You do not selected any PDF File!", "Error");
                }
                return View("UploadPO");
            }
            else
            {
                this.AddNotification("Please Fill Required Details!!", "Error");
                return View(poMaster);
            }
        }

        [HttpPost]
        public ActionResult GetPOTableData()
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
                List<POUpload> data = _genericPORepository.GetAll().ToList();
                int totalRecords = data.Count;
                if (!string.IsNullOrEmpty(search) && !string.IsNullOrWhiteSpace(search))
                {
                    data = data.Where(p => p.ItemCode.Contains(search)).ToList();
                }
                data = SortPOTableData(order, orderDir, data);
                int recFilter = data.Count;
                data = data.Skip(startRec).Take(pageSize).ToList();
                var modifiedData = data.Select(d => new
                {
                    d.Id,
                    d.ItemCode, 
                    d.CreatedBy,
                    d.UserName,
                    d.CreatedDate,
                    d.DrwNo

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
        private List<POUpload> SortPOTableData(string order, string orderDir, List<POUpload> data)
        {
            List<POUpload> lst = new List<POUpload>();
            try
            {
                switch (order)
                {
                    case "0":
                        lst = orderDir.Equals("ASC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.CreatedDate).ToList()
                                                                                                 : data.OrderBy(p => p.CreatedDate).ToList();
                        break;
                    default:
                        lst = orderDir.Equals("ASC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.DrwNo).ToList()
                                                                                                 : data.OrderBy(p => p.DrwNo).ToList();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            return lst;
        }
        public FileResult DownLoadPOPDF(int? DrawingNo)
        {
            if (DrawingNo != null)
            {
                var GetPOPath = _genericPORepository.Find(s => s.Id == DrawingNo).FirstOrDefault();
                string path = GetPOPath.DrwNo;
                return File(path, "application/force-download", Path.GetFileName(path));
            }
            else
            {
                return null;
            }
        }
    }
}