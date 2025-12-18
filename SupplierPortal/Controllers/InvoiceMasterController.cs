using Castle.Core.Logging;
using SUP_BAL.BAL;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SupplierPortal.CustomeAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class InvoiceMasterController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<InvoiceDetails> _genericINVTrRepository;
        private InvoiceBAL _INVDTrBAL;
        public InvoiceMasterController(ILogger logger, InvoiceBAL INVDTrBAL, IGenericRepository<InvoiceDetails> genericINVTrRepository)
        {
            _logger = logger;
            _INVDTrBAL = INVDTrBAL;
            _genericINVTrRepository = genericINVTrRepository;
        }

        // GET: InvoiceMaster
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult GetINVTableData()
        {
            string SUserId = Session["UserID"].ToString();
            int? SRoleId = Convert.ToInt32(Session["RoleID"].ToString());
            JsonResult result = new JsonResult();
            try
            {
                var search_BPCode = Request.Params.Get("search_BPCode");
                var search_BPName = Request.Params.Get("search_BPName");
                var search_OrderNo = Request.Params.Get("search_OrderNo");
                var search_InvoiceNo = Request.Params.Get("search_InvoiceNo");
                var search_Invoicedate = Request.Params.Get("search_Invoicedate");
                var search_TransactionType = Request.Params.Get("search_TransactionType");
                var search_GMMRef = Request.Params.Get("search_GMMRef");


                //var searchdata = _INVDTrBAL.FilterListGroup(search_Invoicedate, search_BPCode, search_BPName, search_OrderNo, search_InvoiceNo,
                //    search_TransactionType, search_GMMRef).ToList();
                // _INVDTrBAL.FilterLikeListINVTrDTO(searchdata).ToList();

                string search = Request.Form.GetValues("search[value]")[0];
                string draw = Request.Form.GetValues("draw")[0];
                string order = Request.Form.GetValues("order[0][column]")[0];
                string orderDir = Request.Form.GetValues("order[0][dir]")[0];
                int startRec = Convert.ToInt32(Request.Form.GetValues("start")[0]);
                int pageSize = Convert.ToInt32(Request.Form.GetValues("length")[0]);
                List<InvoiceDetails> data = new List<InvoiceDetails>();
                if (SRoleId == 1 || SRoleId == 2 || SRoleId == 4)
                {

                    data = _INVDTrBAL.ListINVTrDTO().ToList();
                    if (!string.IsNullOrEmpty(search_BPCode) || !string.IsNullOrEmpty(search_BPName) || !string.IsNullOrEmpty(search_OrderNo) ||
                           !string.IsNullOrEmpty(search_InvoiceNo) || !string.IsNullOrEmpty(search_TransactionType) || !string.IsNullOrEmpty(search_GMMRef)
                           || !string.IsNullOrEmpty(search_Invoicedate)
                           &&
                           !string.IsNullOrWhiteSpace(search_BPCode) || !string.IsNullOrWhiteSpace(search_BPName) || !string.IsNullOrWhiteSpace(search_OrderNo) ||
                           !string.IsNullOrWhiteSpace(search_InvoiceNo) || !string.IsNullOrWhiteSpace(search_TransactionType) || !string.IsNullOrWhiteSpace(search_GMMRef)
                           || !string.IsNullOrWhiteSpace(search_Invoicedate))
                    {
                        //data = _INVDTrBAL.FilterLikeListINVTrDTO(search).ToList();
                        data = _INVDTrBAL.FilterLikeListINVTrDTO(search_Invoicedate, search_BPCode, search_BPName, search_OrderNo, search_InvoiceNo, search_TransactionType, search_GMMRef).ToList();
                    }
                }
                else
                {
                    data = _INVDTrBAL.ListINVTrDTO().Where(s => s.BPCode == SUserId).ToList();
                    if (!string.IsNullOrEmpty(search_BPCode) || !string.IsNullOrEmpty(search_BPName) || !string.IsNullOrEmpty(search_OrderNo) ||
                        !string.IsNullOrEmpty(search_InvoiceNo) || !string.IsNullOrEmpty(search_TransactionType) || !string.IsNullOrEmpty(search_GMMRef)
                        || !string.IsNullOrEmpty(search_Invoicedate)
                        &&
                        !string.IsNullOrWhiteSpace(search_BPCode) || !string.IsNullOrWhiteSpace(search_BPName) || !string.IsNullOrWhiteSpace(search_OrderNo) ||
                        !string.IsNullOrWhiteSpace(search_InvoiceNo) || !string.IsNullOrWhiteSpace(search_TransactionType) || !string.IsNullOrWhiteSpace(search_GMMRef)
                        || !string.IsNullOrWhiteSpace(search_Invoicedate))
                    {
                        //data = _INVDTrBAL.FilterLikeListINVTrDTO(search).ToList();
                        data = _INVDTrBAL.FilterLikeListINVTrDTO(search_Invoicedate, search_BPCode, search_BPName, search_OrderNo, search_InvoiceNo, search_TransactionType, search_GMMRef).Where(s => s.BPCode == SUserId).ToList();
                    }
                }
                int totalRecords = data.Count;
                data = SortTableData(order, orderDir, data);
                int recFilter = data.Count;
                data = data.Skip(startRec).Take(pageSize).ToList();
                var modifiedData = data.Select(d => new
                {
                    d.BPCode,
                    d.BPName,
                    d.OrderNo,
                    d.Line,
                    d.InvoiceNo,
                    d.InvoiceDate,
                    d.AmtInvoiceCurrency,
                    d.AmtHomeCurrency,
                    d.TrType,
                    d.GMMDocRefNo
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
        private List<InvoiceDetails> SortTableData(string order, string orderDir, List<InvoiceDetails> data)
        {
            List<InvoiceDetails> lst = new List<InvoiceDetails>();
            try
            {
                switch (order)
                {
                    case "0":
                        lst = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.OrderNo).ToList()
                                                                                                 : data.OrderBy(p => p.OrderNo).ToList();
                        break;
                    case "1":
                        lst = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.InvoiceNo).ToList()
                                                                                                 : data.OrderBy(p => p.InvoiceNo).ToList();
                        break;
                    case "2":
                        lst = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.InvoiceDate).ToList()
                                                                                                 : data.OrderBy(p => p.InvoiceDate).ToList();
                        break;
                    case "3":
                        lst = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.TrType).ToList()
                                                                                                 : data.OrderBy(p => p.TrType).ToList();
                        break;
                    case "4":
                        lst = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.GMMDocRefNo).ToList()
                                                                                                 : data.OrderBy(p => p.GMMDocRefNo).ToList();
                        break;
                    case "5":
                        lst = orderDir.Equals("DESC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.InvoiceDate).ToList()
                                                                                                 : data.OrderBy(p => p.InvoiceDate).ToList();
                        break;
                    default:
                        lst = orderDir.Equals("ASC", StringComparison.CurrentCultureIgnoreCase) ? data.OrderByDescending(p => p.Id).ToList()
                                                                                                 : data.OrderBy(p => p.Id).ToList();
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