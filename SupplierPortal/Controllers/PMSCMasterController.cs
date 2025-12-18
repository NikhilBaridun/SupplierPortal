using Castle.Core.Logging;
using SUP_BAL.BAL;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SupplierPortal.CustomeAttribute;
using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class PMSCMasterController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<PMSC> _genericPMSCTrRepository;
        private PMSCBAL _PMSCTrBAL;
        public PMSCMasterController(ILogger logger, PMSCBAL PMSCTrBAL, IGenericRepository<PMSC> genericPMSCTrRepository)
        {
            _logger = logger;
            _PMSCTrBAL = PMSCTrBAL;
            _genericPMSCTrRepository = genericPMSCTrRepository;
        }
        // GET: PMSCMaster
        [HttpGet]
        public ActionResult Index()
        {
            //var getdata = _PMSCTrBAL.ListPMSCTrDTO();
            return View();
        }
        //public PartialViewResult FiltrDateWise(DateTime? min, DateTime? max)
        //{
        //    if (min != null && max != null)
        //    {
        //        var getdata = _PMSCTrBAL.FilterPMSCTrList(min, max);
        //        return PartialView("_PMSCTrIndex", getdata);
        //    }
        //    return null;
        //}

        [HttpPost]
        public ActionResult GetPMSCTableData(int draw, int start, int length)
        {
            string SUserId = Session["UserID"].ToString();
            int SRoleId = Convert.ToInt32(Session["RoleID"].ToString());
            try
            {
                //var sortColumn = Request.Params.Get("columns[" + Request.Params.Get("order[0][column]") + "][name]");
                var sortColumn = HttpContext.Request.Params["order[0][column]"];
                var sortColumnAscDesc = HttpContext.Request.Params["order[0][dir]"];
                var search_warehouse = Request.Params.Get("search_wh");
                var search_po = Request.Params.Get("search_PO");
                var search_poline = Request.Params.Get("search_POLN");
                var search_podate = Request.Params.Get("search_podate");
                var search_dlvrydate = Request.Params.Get("search_dlvrydate");
                var search_pitmcode = Request.Params.Get("search_pitemcode");
                var search_pitmtxt = Request.Params.Get("search_pitemtext");
                var search_citmcode = Request.Params.Get("search_citemcode");
                var search_citmtxt = Request.Params.Get("search_citemtext");
                var search_trfnotxt = Request.Params.Get("search_trfnotext");
                var search_dcnotxt = Request.Params.Get("search_dcnotext");
                var search_shipnotxt = Request.Params.Get("search_shipnotext");
                var search_bpcode = Request.Params.Get("search_bpcode");
                var search_bpname = Request.Params.Get("search_bpname");
                var search_buyer = Request.Params.Get("search_buyer");
                var search_drawing = Request.Params.Get("search_drawing");
                var search_office = Request.Params.Get("search_office");

                int pageSize = length > 0 ? length : 0;
                int skip = start == 10 ? 2 : start > 0 ? (start / length) + 1 : 1;
                int resultTotal = 0; 
                var PMSCdata = _PMSCTrBAL.FilterBALApplyPMSC(search_podate, search_dlvrydate, search_warehouse, search_po, search_poline, search_pitmcode, search_pitmtxt, search_citmcode, search_citmtxt, skip, pageSize, sortColumn, sortColumnAscDesc, SUserId, SRoleId.ToString(), search_trfnotxt, search_dcnotxt, search_shipnotxt,search_bpcode, search_bpname, search_buyer, search_drawing, search_office).ToList();

                if (!string.IsNullOrEmpty(search_podate))
                {
                    PMSCdata.Where(s => s.PO_Date == Convert.ToDateTime(search_podate)).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_dlvrydate))
                {
                    PMSCdata.Where(s => s.Planned_receipt_date == Convert.ToDateTime(search_dlvrydate)).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_warehouse))
                {
                    PMSCdata.Where(s => s.Ship_From_warehouse_description == search_warehouse).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_po))
                {
                    PMSCdata.Where(s => s.Purchase_Order == search_po).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_poline))
                {
                    PMSCdata.Where(s => s.PO_line == search_poline).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_pitmcode))
                {
                    PMSCdata.Where(s => s.Parent_Item_Code == search_pitmcode).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_pitmtxt))
                {
                    PMSCdata.Where(s => s.Parent_Item_Description == search_pitmtxt).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_citmcode))
                {
                    PMSCdata.Where(s => s.Child_Item_Code == search_citmcode).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_citmtxt))
                {
                    PMSCdata.Where(s => s.Child_Item_Description == search_citmtxt).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_trfnotxt))
                {
                    PMSCdata.Where(s => s.Supply_Order_No == search_trfnotxt).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_dcnotxt))
                {
                    PMSCdata.Where(s => s.DC_Number == search_dcnotxt).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else if (!string.IsNullOrEmpty(search_shipnotxt))
                {
                    PMSCdata.Where(s => s.Shipment == search_shipnotxt).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                }
                else
                {
                    PMSCdata.ToList();
                }
                resultTotal = PMSCdata.Count > 0 ? PMSCdata.FirstOrDefault().TotalRows : 0;
                var result = Json(new
                {
                    draw = draw,
                    recordsFiltered = resultTotal,
                    recordsTotal = resultTotal,
                    data = PMSCdata,
                    MaxJsonLength = int.MaxValue
                }, JsonRequestBehavior.AllowGet);
                result.MaxJsonLength = Int32.MaxValue;
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public FileResult DownLoadPMSCPDF(int? DrawingPOPath)
        {
            if (DrawingPOPath != null)
            {
                var GetPOPath = _genericPMSCTrRepository.Find(s => s.Id == DrawingPOPath).FirstOrDefault();
                string path = GetPOPath.GMM_Drw_Numbr;
                return File(path, "application/force-download", Path.GetFileName(path));

                //string filepath = AppDomain.CurrentDomain.BaseDirectory + DrawingPOPath;

                //string filepath = DrawingPOPath;
                //return File(filepath, "application/force-download", Path.GetFileName(filepath));
            }
            else
            {
                return null;
            }
        }
    }
}