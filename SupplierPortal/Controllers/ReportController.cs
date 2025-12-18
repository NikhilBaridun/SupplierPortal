using Castle.Core.Logging;
using SUP_BAL.BAL;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SUP_CORE.DTO;

namespace SupplierPortal.Controllers
{
    public class ReportController : Controller
    {
        private readonly ILogger _logger;
        private PODetailsBAL _PODTrBAL;
        private IGenericRepository<QLT_PODetailsTrs> _genericQLTPOTrRepository;
        public ReportController(ILogger logger, PODetailsBAL PODTrBAL, IGenericRepository<QLT_PODetailsTrs> genericQLTPOTrRepository)
        {
            _logger = logger;
            _PODTrBAL = PODTrBAL;
            _genericQLTPOTrRepository = genericQLTPOTrRepository;
        }
        // GET: Report
        public ActionResult InspIndex()
        {
            IEnumerable<QLT_PODTO> GetData;
            int? pId = Convert.ToInt32(Session["RoleID"].ToString());
            if (pId == 10)
            {//Planning
                string Office = "";
                if (Session["PO"].ToString() != null)
                {
                    Office = Session["PO"].ToString();
                }
                GetData = _PODTrBAL.FilterPOTrListPlanning(Office);
            }
            else
            {
                GetData = _PODTrBAL.FilterPOTrList1();
            }
            return View(GetData);
        }

        [HttpGet]
        public ActionResult QLTInspTrxn(int? id1)
        {
            var id = id1;
            var GetData = _PODTrBAL.TransactionList(id);
            return View(GetData);
        }

        public PartialViewResult InspFiltrDateWise(DateTime? min, DateTime? max)
        {
            IEnumerable<QLT_PODTO> GetData;
            int? RoleId = Convert.ToInt32(Session["RoleID"].ToString());
            if (min != null && max != null)
            {
                if (RoleId == 10)
                {
                    string Office = "";
                    if (Session["PO"].ToString() != null)
                    {
                        Office = Session["PO"].ToString();
                    }
                    GetData = _PODTrBAL.FilterPOTrListByMonYear(min, max, Office);
                }
                else
                {
                    GetData = _PODTrBAL.FilterPOTrList(min, max);
                }

                return PartialView("_InspSummry", GetData);
            }
            return null;
        }
        public PartialViewResult InspFiltr()
        {
            IEnumerable<QLT_PODTO> GetData;
            int? pId = Convert.ToInt32(Session["RoleID"].ToString());
            if (pId == 34 || pId == 4)
            {//Planning
                string Office = "";
                if (Session["PO"].ToString() != null)
                {
                    Office = Session["PO"].ToString();
                }
                GetData = _PODTrBAL.FilterPOTrListPlanning(Office);
            }
            else
            {
                GetData = _PODTrBAL.FilterPOTrList1();
            }

            return PartialView("_InspSummry", GetData);

        }
        public PartialViewResult InspTrxnData(int? id)
        {
            var GetData = _PODTrBAL.TransactionList(id);
            return PartialView("_InspTrxnSummry", GetData);
        }

        public FileResult DownLoadFile(string Doc)
        {
            if (!String.IsNullOrWhiteSpace(Doc))
            {
                string path = Doc;
                return File(path, "application/force-download", Path.GetFileName(path));
            }
            else
            {
                return null;
            }
        }
        public FileResult DownLoadFileInsp(string Doc2)
        {
            if (!String.IsNullOrWhiteSpace(Doc2))
            {
                string path = Doc2;
                return File(path, "application/force-download", Path.GetFileName(path));
            }
            else
            {
                return null;
            }
        }


    }
}