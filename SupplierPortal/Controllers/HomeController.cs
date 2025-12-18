using Castle.Core.Logging;
using SUP_BAL.BAL;
using SUP_CORE.EFModelViews;
using SUP_DAL.EFContextProvider;
using SupplierPortal.CustomeAttribute;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class HomeController : Controller
    {
        private SupplierDbContext _db;
        private readonly ILogger _logger;
        private DropDownCollection _dropDownCollection;
        private InvoiceBAL _INVDTrBAL;
        private PMSCBAL _PMSCTrBAL;
        private SuppBAL _SupTrBAL;

        public HomeController(ILogger logger, SuppBAL SupTrBAL, InvoiceBAL INVDTrBAL, PMSCBAL PMSCTrBAL, SupplierDbContext db, DropDownCollection dropDownCollection)
        {
            _logger = logger;
            _dropDownCollection = dropDownCollection;
            _db = db;
            _INVDTrBAL = INVDTrBAL;
            _PMSCTrBAL = PMSCTrBAL;
            _SupTrBAL = SupTrBAL;
        }
        [HttpGet]
        public ActionResult Index()
        {

            int? SId = Convert.ToInt32(Session["ID"].ToString());

            string SUserId = Session["UserID"].ToString();

            int? pId = Convert.ToInt32(Session["RoleID"].ToString());
            if (pId == 1 || pId == 2)
            {//SuperAdmin, Admin
                ViewBag.Supplier = _SupTrBAL.SuppSumTrDTO().FirstOrDefault().TotalSum;
                ViewBag.PendingPO = _dropDownCollection.GetPODetaills();
                ViewBag.Invoice = _INVDTrBAL.DashSumINVTrDTO().FirstOrDefault().TotalSum;
                ViewBag.PMSC = _PMSCTrBAL.DashSumDTO().FirstOrDefault().Total;
                ViewBag.DuePO = _dropDownCollection.GetDuePODetaills();
                ViewBag.UnduePO = _dropDownCollection.GetUnduePODetaills();

                ViewBag.Allocated = _dropDownCollection.GetAllocatedDetails();
                ViewBag.Reworked = _dropDownCollection.GetReworkedDetails();
                ViewBag.Approved = _dropDownCollection.GetApprovedDetails();
                ViewBag.TotalList = _dropDownCollection.GetTotalList();
                ViewBag.PendingList = _dropDownCollection.GetPendingList();
                ViewBag.RejectedList = _dropDownCollection.GetRejectedList();
            }
            else if (pId == 3)
            {//Supplier

                ViewBag.Supplier = _dropDownCollection.GetSupplier(SId);
                ViewBag.PendingPO = _dropDownCollection.GetPODetaills(SUserId);
                ViewBag.Invoice = _dropDownCollection.GetINVDetaills(SUserId);
                ViewBag.PMSC = _dropDownCollection.GetPMSC(SUserId);
                ViewBag.SDuePO = _dropDownCollection.GetSDuePODetaills(SUserId);
                ViewBag.SUnduePO = _dropDownCollection.GetSUnduePODetaills(SUserId);

                ViewBag.Allocated = _dropDownCollection.GetAllocatedDetails(SUserId);
                ViewBag.Reworked = _dropDownCollection.GetReworkedDetails(SUserId);
                ViewBag.Approved = _dropDownCollection.GetApprovedDetails(SUserId);
                ViewBag.TotalList = _dropDownCollection.GetTotalList(SUserId);
                ViewBag.PendingList = _dropDownCollection.GetPendingList(SUserId);
                ViewBag.RejectedList = _dropDownCollection.GetRejectedList(SUserId);

                // Inspection Summry for Supplier
                if (!string.IsNullOrEmpty(SUserId))
                {
                    string SupplierId = SUserId.Trim();
                    int? pendingCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Pending", SupplierId);
                    int? WaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Waiver", SupplierId);
                    int? AcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Accepted", SupplierId);
                    int? RejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rejected", SupplierId);
                    int? ReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rework", SupplierId);
                    int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                    int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                    decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                    decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                    var TotalInspectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("InspQty", SupplierId);
                    var TotalRejectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("RejectQty", SupplierId);
                    var TotalReworkQty = _dropDownCollection.GetMonthlyQtyBySupplier("ReworkQty", SupplierId);
                    decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                    decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                    var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                    List<RejectList> rrList = new List<RejectList>();

                    rrList = _dropDownCollection.GetRejectSummaryCurrentMonthBySupplier(SupplierId);

                    var AvgAgingDays = _dropDownCollection.GetAvgAgingDaysCurrentMonthBySupplier(SupplierId);
                    var AverageAgingDays = Math.Round(AvgAgingDays, 2);

                    ViewBag.CurrentMonthRaisedCalls = RaisedCalls;
                    ViewBag.CurrentMonthWaiverCalls = WaiverCalls;
                    ViewBag.CurrentMonthAttendedCalls = AttendedCalls;
                    ViewBag.CurrentMonthAcceptedCalls = AcceptedCalls;
                    ViewBag.CurrentMonthRejectedCalls = RejectedCalls;
                    ViewBag.CurrentMonthReworkCalls = ReworkCalls;
                    ViewBag.RejectPercent = RejectPercent;
                    ViewBag.ReworkPercent = ReworkPercent;
                    ViewBag.avgAgingDays = AverageAgingDays;
                    ViewBag.TotalInspectedQty = TotalInspectedQty;
                    ViewBag.TotalRejectedQty = TotalRejectedQty;
                    ViewBag.TotalReworkQty = TotalReworkQty;
                    ViewBag.RejectedQtyPercent = RejectedQtyPercent;
                    ViewBag.ReworkQtyPercent = ReworkQtyPercent;
                    ViewBag.RejectList = rrList;

                }
            }
            else if (pId == 4 || pId == 6 || pId == 34)
            {//Buyer & QLTMgr & Planning
                string Office = Session["PO"].ToString();

                ViewBag.Supplier = _SupTrBAL.SuppSumTrDTO().FirstOrDefault().TotalSum;
                ViewBag.PendingPO = _dropDownCollection.GetPODetaills();
                ViewBag.Invoice = _INVDTrBAL.DashSumINVTrDTO().FirstOrDefault().TotalSum;
                ViewBag.PMSC = _PMSCTrBAL.DashSumDTO().FirstOrDefault().Total;
                ViewBag.DuePO = _dropDownCollection.GetDuePODetaills();
                ViewBag.UnduePO = _dropDownCollection.GetUnduePODetaills();

                ViewBag.Allocated = _dropDownCollection.GetPOAllocatedDetails(Office);
                ViewBag.Reworked = _dropDownCollection.GetPOReworkedDetails(Office);
                ViewBag.Approved = _dropDownCollection.GetPOApprovedDetails(Office);
                ViewBag.TotalList = _dropDownCollection.GetPOTotalList(Office);
                ViewBag.PendingList = _dropDownCollection.GetPOPendingList(Office);
                ViewBag.RejectedList = _dropDownCollection.GetPORejectedList(Office);

                //Previous Day Data Count
                ViewBag.PrevDayRaised = _dropDownCollection.GetPrevPORaisedCallDetails(Office);
                ViewBag.PrevDayAttended = _dropDownCollection.GetPrevPOAttendedCallDetails(Office);
                ViewBag.PrevDayAccepted = _dropDownCollection.GetPrevPOAcceptedCallDetails(Office);
                ViewBag.PrevDayRework = _dropDownCollection.GetPrevPOReworkCallDetails(Office);
                ViewBag.PrevDayRejected = _dropDownCollection.GetPrevPORejectedCallDetails(Office);

                // start Current Month-Year Call Details
                if (pId == 6)
                {
                    ViewBag.SupplierList = _dropDownCollection.GetSupplierList();
                    var currentMonth = DateTime.Now.Month;
                    var currentYear = DateTime.Now.Year;


                    // Start Engg Inspection Call
                    ViewBag.EngineerList = _dropDownCollection.GetEngineerList();
                    int? EnggAcceptedCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Accepted");
                    int? EnggRejectedCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Rejected");
                    int? EnggReworkCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Rework");
                    int? EnggWaiverCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Waiver");
                    int? EnggAttendedCalls = EnggAcceptedCalls + EnggRejectedCalls + EnggReworkCalls + EnggWaiverCalls;

                    ViewBag.EnggAcceptedCalls = EnggAcceptedCalls;
                    ViewBag.EnggRejectedCalls = EnggRejectedCalls;
                    ViewBag.EnggReworkCalls = EnggReworkCalls;
                    ViewBag.EnggWaiverCalls = EnggWaiverCalls;
                    ViewBag.EnggAttendedCalls = EnggAttendedCalls;
                    // End Engg Inspection Call

                    //int? pendingCalls = _db.QLT_PODetailsTrs
                    //    .Where(s => s.Status != "Accepted" && s.Status != "Rejected" && s.Status != "Rework" && s.Status != "Waiver"
                    //                && s.TrType == 2 && s.IsDelete == false
                    //                && s.SuppOfferDate.HasValue
                    //                && s.SuppOfferDate.Value.Month == currentMonth
                    //                && s.SuppOfferDate.Value.Year == currentYear)
                    //    .Count();
                    //int? WaiverCalls = _db.QLT_PODetailsTrs.Where(s => s.Status == "Waiver" && s.TrType == 2 && s.IsDelete == false
                    //                                     && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                    //                                     && s.EngAttendedDate.Value.Year == currentYear).Count();


                    //int? AcceptedCalls = _db.QLT_PODetailsTrs.Where(s => s.Status == "Accepted" && s.TrType == 2 && s.IsDelete == false
                    //                                     && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                    //                                     && s.EngAttendedDate.Value.Year == currentYear).Count();

                    //int? RejectedCalls = _db.QLT_PODetailsTrs.Where(s => s.Status == "Rejected" && s.TrType == 2 && s.IsDelete == false
                    //                                     && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                    //                                     && s.EngAttendedDate.Value.Year == currentYear).Count();


                    //int? ReworkCalls = _db.QLT_PODetailsTrs.Where(s => s.Status == "Rework" && s.TrType == 2 && s.IsDelete == false
                    //                                     && s.ReworkDate.HasValue && s.ReworkDate.Value.Month == currentMonth
                    //                                     && s.ReworkDate.Value.Year == currentYear).Count();
                    int? pendingCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Pending");
                    int? WaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Waiver");
                    int? AcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Accepted");
                    int? RejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Rejected");
                    int? ReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Rework");
                    int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                    int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                    decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                    decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;

                    //var Avgrecords = _db.QLT_PODetailsTrs
                    //    .Where(x => x.TrType == 2 && x.IsDelete == false)
                    //    .Where(x => x.SuppOfferDate.HasValue && x.EngAttendedDate.HasValue)
                    //    .Where(x => x.SuppOfferDate.Value.Month == currentMonth && x.SuppOfferDate.Value.Year == currentYear)
                    //    .ToList();
                    //var AvgAgingDays = Avgrecords
                    //.Select(x => (x.EngAttendedDate.Value - x.SuppOfferDate.Value).TotalDays)
                    //.DefaultIfEmpty(0)
                    //.Average();
                    var AvgAgingDays = _dropDownCollection.GetAvgAgingDaysCurrentMonth();
                    var AverageAgingDays = Math.Round(AvgAgingDays, 2);

                    ViewBag.CurrentMonthRaisedCalls = RaisedCalls;
                    ViewBag.CurrentMonthWaiverCalls = WaiverCalls;
                    ViewBag.CurrentMonthAttendedCalls = AttendedCalls;
                    ViewBag.CurrentMonthAcceptedCalls = AcceptedCalls;
                    ViewBag.CurrentMonthRejectedCalls = RejectedCalls;
                    ViewBag.CurrentMonthReworkCalls = ReworkCalls;
                    ViewBag.RejectPercent = RejectPercent;
                    ViewBag.ReworkPercent = ReworkPercent;
                    ViewBag.avgAgingDays = AverageAgingDays;

                    //var TotalInspectedQty = _db.QLT_PODetailsTrs
                    //    .Where(s => s.TrType == 2 && s.IsDelete == false
                    //                && s.EngAttendedDate.HasValue
                    //                && s.EngAttendedDate.Value.Month == currentMonth
                    //                && s.EngAttendedDate.Value.Year == currentYear)
                    //    .Sum(s => s.Unit == "KG" ? 1m : (decimal?)s.QtyUse) ?? 0;
                    //var TotalRejectedQty = _db.QLT_PODetailsTrs
                    //                    .Where(s => s.Status == "Rejected" && s.TrType == 2 && s.IsDelete == false
                    //                    && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                    //                    && s.EngAttendedDate.Value.Year == currentYear)
                    //                    .Sum(s => (decimal?)s.QtyReject) ?? 0;
                    //var TotalReworkQty = _db.QLT_PODetailsTrs
                    //                   .Where(s => s.Status == "Rework" && s.TrType == 2 && s.IsDelete == false
                    //                   && s.ReworkDate.HasValue && s.ReworkDate.Value.Month == currentMonth
                    //                   && s.ReworkDate.Value.Year == currentYear)
                    //                   .Sum(s => (decimal?)s.QtyRework) ?? 0;

                    var TotalInspectedQty = _dropDownCollection.GetMonthlyQtyByAction("InspQty");
                    var TotalRejectedQty = _dropDownCollection.GetMonthlyQtyByAction("RejectQty");
                    var TotalReworkQty = _dropDownCollection.GetMonthlyQtyByAction("ReworkQty");

                    decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                    decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                    var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                    List<RejectList> rrList = new List<RejectList>();
                    //if (RejectMasterData.Count > 0)
                    //{
                    //    foreach (var item in RejectMasterData)
                    //    {
                    //        var SumOfRejInspCall = _db.QLT_PODetailsTrs.Where(s => s.RejID == item.Id.ToString() && s.TrType == 2 && s.IsDelete == false
                    //                                && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                    //                                && s.EngAttendedDate.Value.Year == currentYear).Count();
                    //        var SumOfRejQty = _db.QLT_PODetailsTrs.Where(s => s.RejID == item.Id.ToString() && s.TrType == 2 && s.IsDelete == false
                    //                                && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                    //                                && s.EngAttendedDate.Value.Year == currentYear).Sum(s => (decimal?)s.QtyReject) ?? 0;

                    //        var RejReason = item.RReason?.Trim();
                    //        rrList.Add(new RejectList
                    //        {
                    //            RejReason = RejReason,
                    //            SumOfRejQty = SumOfRejQty,
                    //            SumOfRejInspCall = SumOfRejInspCall
                    //        });
                    //    }
                    //}
                    rrList = _dropDownCollection.GetRejectSummaryCurrentMonth();
                    ViewBag.TotalInspectedQty = TotalInspectedQty;
                    ViewBag.TotalRejectedQty = TotalRejectedQty;
                    ViewBag.TotalReworkQty = TotalReworkQty;
                    ViewBag.RejectedQtyPercent = RejectedQtyPercent;
                    ViewBag.ReworkQtyPercent = ReworkQtyPercent;
                    ViewBag.RejectList = rrList;
                }

                // end Current Month-Year Call Details
            }
            else if (pId == 7)
            {//QLT Eng.   
                int? ENGId = Convert.ToInt32(Session["ENGId"].ToString());
                ViewBag.TotalList = _dropDownCollection.GetIETotalList(ENGId);
                ViewBag.Allocated = _dropDownCollection.GetIEAllocatedDetails(ENGId);
                ViewBag.Reworked = _dropDownCollection.GetIEReworkedDetails(ENGId);
                ViewBag.Approved = _dropDownCollection.GetIEApprovedDetails(ENGId);
                ViewBag.PendingList = _dropDownCollection.GetEPendingList(ENGId);
                ViewBag.RejectedList = _dropDownCollection.GetIERejectedDetails(ENGId);
            }


            //for piechart
            //int? pId = Convert.ToInt32(Session["RoleID"].ToString());
            List<object> data = new List<object>();
            if (pId == 1 || pId == 2 || pId == 4)
            {
                List<string> labels = _db.V_POMonthYearWiseOrder.Select(s => s.WareHouse).ToList();
                data.Add(labels);
                List<int> TotalOrder1 = _db.V_POMonthYearWiseOrder.Select(s => s.TotalCount).ToList();
                data.Add(TotalOrder1);
                ViewBag.labeldata = labels;
                ViewBag.totalorder = TotalOrder1;
            }
            else if (pId == 3)
            {
                string BPCode = Session["UserID"].ToString();
                SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
                connection.Open();
                SqlCommand command = new SqlCommand($"SELECT Warehouse FROM(SELECT DISTINCT Warehouse, Order_Number FROM  dbo.PODetailsTrs where BP_Code = '{BPCode}') AS dt GROUP BY Warehouse", connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                ArrayList labels_1 = new ArrayList();

                adapter.Fill(dataTable);
                foreach (DataRow row in dataTable.Rows)
                {
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        labels_1.Add(row[column.ColumnName].ToString());
                    }
                }
                connection.Close();
                ArrayList TotalOrder_1 = new ArrayList();
                connection.Open();
                SqlCommand command1 = new SqlCommand($"SELECT COUNT(*) AS TotalCount FROM(SELECT DISTINCT Warehouse, Order_Number FROM  dbo.PODetailsTrs where BP_Code = '{BPCode}') AS dt GROUP BY Warehouse", connection);
                SqlDataAdapter adapter1 = new SqlDataAdapter(command1);
                DataTable dataTable1 = new DataTable();

                adapter1.Fill(dataTable1);
                foreach (DataRow row in dataTable1.Rows)
                {
                    foreach (DataColumn column in dataTable1.Columns)
                    {
                        string temp = row[column.ColumnName].ToString();
                        TotalOrder_1.Add(int.Parse(temp));
                    }
                }
                connection.Close();
                ViewBag.labeldata = labels_1;
                ViewBag.totalorder = TotalOrder_1;


            }
            secondchart();



            return View();
        }

        public void secondchart()
        {
            int? pId = Convert.ToInt32(Session["RoleID"].ToString());
            List<object> data = new List<object>();
            if (pId == 1 || pId == 2 || pId == 4)
            {
                List<string> labels = _db.V_PMSCChart.Select(s => s.WareHouse).ToList();
                data.Add(labels);
                List<int> TotalOrder1 = _db.V_PMSCChart.Select(s => s.TotalCount).ToList();
                data.Add(TotalOrder1);
                ViewBag.labeldata1 = labels;
                ViewBag.totalorder1 = TotalOrder1;
            }
            else if (pId == 3)
            {
                string BPCode = Session["UserID"].ToString();
                SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
                connection.Open();
                SqlCommand command = new SqlCommand($"SELECT Ship_From_Warehouse AS WareHouse FROM (SELECT DISTINCT Ship_From_Warehouse, Purchase_Order, PO_line FROM dbo.PMSCs  where BP_Code = '{BPCode}') AS dt GROUP BY Ship_From_Warehouse", connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                List<string> labels = new List<string>();
                ArrayList labels_1 = new ArrayList();
                adapter.Fill(dataTable);
                foreach (DataRow row in dataTable.Rows)
                {
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        labels_1.Add(row[column.ColumnName].ToString());
                    }
                }
                connection.Close();

                List<int> TotalOrder1 = new List<int>();
                ArrayList TotalOrder_1 = new ArrayList();
                connection.Open();
                SqlCommand command1 = new SqlCommand($"SELECT  COUNT(*) AS TotalCount FROM (SELECT DISTINCT Ship_From_Warehouse, Purchase_Order, PO_line FROM dbo.PMSCs  where BP_Code = '{BPCode}') AS dt GROUP BY Ship_From_Warehouse", connection);
                SqlDataAdapter adapter1 = new SqlDataAdapter(command1);
                DataTable dataTable1 = new DataTable();

                adapter1.Fill(dataTable1);
                foreach (DataRow row in dataTable1.Rows)
                {
                    foreach (DataColumn column in dataTable1.Columns)
                    {
                        string temp = row[column.ColumnName].ToString();
                        TotalOrder_1.Add(int.Parse(temp));
                    }
                }
                connection.Close();
                ViewBag.labeldata1 = labels_1;
                ViewBag.totalorder1 = TotalOrder_1;
            }


        }



        #region Engg Call Details
        [HttpGet]
        public JsonResult GetEnggCallDetailsByDate(string EngineerId, DateTime? FromDate, DateTime? ToDate)
        {
            if (EngineerId != "" && FromDate != null && ToDate != null)
            {
                int? EnggWaiverCalls = _dropDownCollection.GetCallsByEngineer(FromDate, ToDate, "Waiver", EngineerId);
                int? EnggAcceptedCalls = _dropDownCollection.GetCallsByEngineer(FromDate, ToDate, "Accepted", EngineerId);
                int? EnggRejectedCalls = _dropDownCollection.GetCallsByEngineer(FromDate, ToDate, "Rejected", EngineerId);
                int? EnggReworkCalls = _dropDownCollection.GetCallsByEngineer(FromDate, ToDate, "Rework", EngineerId);

                int? EnggAttendedCalls = EnggAcceptedCalls + EnggRejectedCalls + EnggReworkCalls + EnggWaiverCalls;

                return Json(new
                {
                    enggAcceptedCalls = EnggAcceptedCalls,
                    enggRejectedCalls = EnggRejectedCalls,
                    enggReworkCalls = EnggReworkCalls,
                    enggWaiverCalls = EnggWaiverCalls,
                    enggAttendedCalls = EnggAttendedCalls,


                }, JsonRequestBehavior.AllowGet);
            }
            else if (FromDate != null && ToDate != null)
            {
                int? EnggWaiverCalls = _dropDownCollection.GetEnggCallsByStatus(FromDate, ToDate, "Waiver");
                int? EnggAcceptedCalls = _dropDownCollection.GetEnggCallsByStatus(FromDate, ToDate, "Accepted");
                int? EnggRejectedCalls = _dropDownCollection.GetEnggCallsByStatus(FromDate, ToDate, "Rejected");
                int? EnggReworkCalls = _dropDownCollection.GetEnggCallsByStatus(FromDate, ToDate, "Rework");


                int? EnggAttendedCalls = EnggAcceptedCalls + EnggRejectedCalls + EnggReworkCalls + EnggWaiverCalls;

                return Json(new
                {
                    enggAcceptedCalls = EnggAcceptedCalls,
                    enggRejectedCalls = EnggRejectedCalls,
                    enggReworkCalls = EnggReworkCalls,
                    enggWaiverCalls = EnggWaiverCalls,
                    enggAttendedCalls = EnggAttendedCalls,


                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new
                {
                    status = false
                }, JsonRequestBehavior.AllowGet);
            }


        }
        [HttpGet]
        public JsonResult GetDefaultEnggCallDetails(string EngineerId)
        {
            if (EngineerId != "")
            {
                // Engg Current Month Data

                int? EnggWaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCountByEngg("Waiver", EngineerId);
                int? EnggAcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCountByEngg("Accepted", EngineerId);
                int? EnggRejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCountByEngg("Rejected", EngineerId);
                int? EnggReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCountByEngg("Rework", EngineerId);

                int? EnggAttendedCalls = EnggAcceptedCalls + EnggRejectedCalls + EnggReworkCalls + EnggWaiverCalls;

                return Json(new
                {
                    enggAcceptedCalls = EnggAcceptedCalls,
                    enggRejectedCalls = EnggRejectedCalls,
                    enggReworkCalls = EnggReworkCalls,
                    enggWaiverCalls = EnggWaiverCalls,
                    enggAttendedCalls = EnggAttendedCalls,
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                int? EnggWaiverCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Waiver");
                int? EnggAcceptedCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Accepted");
                int? EnggRejectedCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Rejected");
                int? EnggReworkCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Rework");
                int? EnggAttendedCalls = EnggAcceptedCalls + EnggRejectedCalls + EnggReworkCalls + EnggWaiverCalls;

                return Json(new
                {
                    enggAcceptedCalls = EnggAcceptedCalls,
                    enggRejectedCalls = EnggRejectedCalls,
                    enggReworkCalls = EnggReworkCalls,
                    enggWaiverCalls = EnggWaiverCalls,
                    enggAttendedCalls = EnggAttendedCalls,
                }, JsonRequestBehavior.AllowGet);
            }




        }
        [HttpGet]
        public JsonResult GetInspAnalysisByEngineer(string EngineerID, DateTime? FromDate, DateTime? ToDate)
        {
            if (EngineerID != "" && FromDate != null && ToDate != null)
            {
                int? EnggWaiverCalls = _dropDownCollection.GetCallsByEngineer(FromDate, ToDate, "Waiver", EngineerID);
                int? EnggAcceptedCalls = _dropDownCollection.GetCallsByEngineer(FromDate, ToDate, "Accepted", EngineerID);
                int? EnggRejectedCalls = _dropDownCollection.GetCallsByEngineer(FromDate, ToDate, "Rejected", EngineerID);
                int? EnggReworkCalls = _dropDownCollection.GetCallsByEngineer(FromDate, ToDate, "Rework", EngineerID);

                int? EnggAttendedCalls = EnggAcceptedCalls + EnggRejectedCalls + EnggReworkCalls + EnggWaiverCalls;


                return Json(new
                {
                    enggAcceptedCalls = EnggAcceptedCalls,
                    enggRejectedCalls = EnggRejectedCalls,
                    enggReworkCalls = EnggReworkCalls,
                    enggWaiverCalls = EnggWaiverCalls,
                    enggAttendedCalls = EnggAttendedCalls
                }, JsonRequestBehavior.AllowGet);
            }
            else if (EngineerID != "" && (FromDate == null || ToDate == null))
            {
                int? EnggWaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCountByEngg("Waiver", EngineerID);
                int? EnggAcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCountByEngg("Accepted", EngineerID);
                int? EnggRejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCountByEngg("Rejected", EngineerID);
                int? EnggReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCountByEngg("Rework", EngineerID);
                int? EnggAttendedCalls = EnggAcceptedCalls + EnggRejectedCalls + EnggReworkCalls + EnggWaiverCalls;

                return Json(new
                {
                    enggAcceptedCalls = EnggAcceptedCalls,
                    enggRejectedCalls = EnggRejectedCalls,
                    enggReworkCalls = EnggReworkCalls,
                    enggWaiverCalls = EnggWaiverCalls,
                    enggAttendedCalls = EnggAttendedCalls
                }, JsonRequestBehavior.AllowGet);
            }
            else if (EngineerID == "" && (FromDate == null || ToDate == null))
            {
                int? EnggWaiverCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Waiver");
                int? EnggAcceptedCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Accepted");
                int? EnggRejectedCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Rejected");
                int? EnggReworkCalls = _dropDownCollection.GetEnggCurrentMonthlCallsCount("Rework");
                int? EnggAttendedCalls = EnggAcceptedCalls + EnggRejectedCalls + EnggReworkCalls + EnggWaiverCalls;


                return Json(new
                {
                    enggAcceptedCalls = EnggAcceptedCalls,
                    enggRejectedCalls = EnggRejectedCalls,
                    enggReworkCalls = EnggReworkCalls,
                    enggWaiverCalls = EnggWaiverCalls,
                    enggAttendedCalls = EnggAttendedCalls
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                int? EnggWaiverCalls = _dropDownCollection.GetEnggCallsByStatus(FromDate, ToDate, "Waiver");
                int? EnggAcceptedCalls = _dropDownCollection.GetEnggCallsByStatus(FromDate, ToDate, "Accepted");
                int? EnggRejectedCalls = _dropDownCollection.GetEnggCallsByStatus(FromDate, ToDate, "Rejected");
                int? EnggReworkCalls = _dropDownCollection.GetEnggCallsByStatus(FromDate, ToDate, "Rework");

                int? EnggAttendedCalls = EnggAcceptedCalls + EnggRejectedCalls + EnggReworkCalls + EnggWaiverCalls;
                return Json(new
                {
                    enggAcceptedCalls = EnggAcceptedCalls,
                    enggRejectedCalls = EnggRejectedCalls,
                    enggReworkCalls = EnggReworkCalls,
                    enggWaiverCalls = EnggWaiverCalls,
                    enggAttendedCalls = EnggAttendedCalls
                }, JsonRequestBehavior.AllowGet);
            }


        }
        #endregion

        #region insp summary
        [HttpGet]
        public JsonResult GetCallsChartData(DateTime? fromDate, DateTime? toDate)
        {
            int? pending_Calls = 0;
            int? waiver_Calls = 0;
            int? accepted_Calls = 0;
            int? rejected_Calls = 0;
            int? rework_Calls = 0;
            // Default to current month if no filter is provided
            if (!fromDate.HasValue && !toDate.HasValue)
            {
                //int currentMonth = DateTime.Now.Month;
                //int currentYear = DateTime.Now.Year;

                //pending_Calls = _db.QLT_PODetailsTrs
                //    .Where(s => s.Status != "Accepted" && s.Status != "Rejected" && s.Status != "Rework" && s.Status != "Waiver"
                //                && s.TrType == 2 && s.IsDelete == false
                //                && s.SuppOfferDate.HasValue
                //                && s.SuppOfferDate.Value.Month == currentMonth
                //                && s.SuppOfferDate.Value.Year == currentYear)
                //    .Count();

                //waiver_Calls = _db.QLT_PODetailsTrs
                //    .Where(s => s.Status == "Waiver" && s.TrType == 2 && s.IsDelete == false
                //                && s.EngAttendedDate.HasValue
                //                && s.EngAttendedDate.Value.Month == currentMonth
                //                && s.EngAttendedDate.Value.Year == currentYear)
                //    .Count();

                //accepted_Calls = _db.QLT_PODetailsTrs
                //    .Where(s => s.Status == "Accepted" && s.TrType == 2 && s.IsDelete == false
                //                && s.EngAttendedDate.HasValue
                //                && s.EngAttendedDate.Value.Month == currentMonth
                //                && s.EngAttendedDate.Value.Year == currentYear)
                //    .Count();

                //rejected_Calls = _db.QLT_PODetailsTrs
                //    .Where(s => s.Status == "Rejected" && s.TrType == 2 && s.IsDelete == false
                //                && s.EngAttendedDate.HasValue
                //                && s.EngAttendedDate.Value.Month == currentMonth
                //                && s.EngAttendedDate.Value.Year == currentYear)
                //    .Count();

                //rework_Calls = _db.QLT_PODetailsTrs
                //    .Where(s => s.Status == "Rework" && s.TrType == 2 && s.IsDelete == false
                //                && s.ReworkDate.HasValue
                //                && s.ReworkDate.Value.Month == currentMonth
                //                && s.ReworkDate.Value.Year == currentYear)
                //    .Count();
                pending_Calls = _dropDownCollection.GetCurrentMonthlCallsCount("Pending");
                waiver_Calls = _dropDownCollection.GetCurrentMonthlCallsCount("Waiver");
                accepted_Calls = _dropDownCollection.GetCurrentMonthlCallsCount("Accepted");
                rejected_Calls = _dropDownCollection.GetCurrentMonthlCallsCount("Rejected");
                rework_Calls = _dropDownCollection.GetCurrentMonthlCallsCount("Rework");
            }
            else
            {
                // ✅ Case 2: Date range provided → filter by fromDate/toDate

                //pending_Calls = _db.QLT_PODetailsTrs
                //        .Where(s => s.Status != "Accepted" && s.Status != "Rejected" &&
                //                    s.Status != "Rework" && s.Status != "Waiver" &&
                //                    s.TrType == 2 && s.IsDelete == false &&
                //                    s.SuppOfferDate >= fromDate &&
                //                    s.SuppOfferDate < toDate)
                //        .Count();
                //waiver_Calls = _db.QLT_PODetailsTrs
                //    .Where(s => s.Status == "Waiver" && s.TrType == 2 && s.IsDelete == false
                //                && s.EngAttendedDate >= fromDate && s.EngAttendedDate <= toDate)
                //    .Count();

                //accepted_Calls = _db.QLT_PODetailsTrs
                //    .Where(s => s.Status == "Accepted" && s.TrType == 2 && s.IsDelete == false
                //                && s.EngAttendedDate >= fromDate && s.EngAttendedDate <= toDate)
                //    .Count();

                //rejected_Calls = _db.QLT_PODetailsTrs
                //    .Where(s => s.Status == "Rejected" && s.TrType == 2 && s.IsDelete == false
                //                && s.EngAttendedDate >= fromDate && s.EngAttendedDate <= toDate)
                //    .Count();

                //rework_Calls = _db.QLT_PODetailsTrs
                //    .Where(s => s.Status == "Rework" && s.TrType == 2 && s.IsDelete == false
                //                && s.ReworkDate >= fromDate && s.ReworkDate <= toDate)
                //    .Count();
                pending_Calls = _dropDownCollection.GetCallsByStatus(fromDate, toDate, "Pending");
                waiver_Calls = _dropDownCollection.GetCallsByStatus(fromDate, toDate, "Waiver");
                accepted_Calls = _dropDownCollection.GetCallsByStatus(fromDate, toDate, "Accepted");
                rejected_Calls = _dropDownCollection.GetCallsByStatus(fromDate, toDate, "Rejected");
                rework_Calls = _dropDownCollection.GetCallsByStatus(fromDate, toDate, "Rework");

            }

            return Json(new
            {
                pendingCalls = pending_Calls,
                waiverCalls = waiver_Calls,
                acceptedCalls = accepted_Calls,
                rejectedCalls = rejected_Calls,
                reworkCalls = rework_Calls
            }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult GenerateInspAnalysisReport(string SupplierId, DateTime? FromDate, DateTime? ToDate)
        {
            if (SupplierId == "" && (FromDate == null || ToDate == null))
            {
                // defualt current month year data 
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                int? pendingCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Pending");
                int? WaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Waiver");
                int? AcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Accepted");
                int? RejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Rejected");
                int? ReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Rework");
                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetMonthlyQtyByAction("InspQty");
                var TotalRejectedQty = _dropDownCollection.GetMonthlyQtyByAction("RejectQty");
                var TotalReworkQty = _dropDownCollection.GetMonthlyQtyByAction("ReworkQty");
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryCurrentMonth();

                var AvgAgingDays = _dropDownCollection.GetAvgAgingDaysCurrentMonth();
                var AverageAgingDays = Math.Round(AvgAgingDays, 2);
                using (var package = new OfficeOpenXml.ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Inspection Summary");

                    int row = 1;

                    // ------------------------------
                    //  SECTION 1: Header Single Values
                    // ------------------------------

                    worksheet.Cells[row, 1].Value = "Raised Calls";
                    worksheet.Cells[row++, 2].Value = RaisedCalls;

                    worksheet.Cells[row, 1].Value = "Waiver Calls";
                    worksheet.Cells[row++, 2].Value = WaiverCalls;

                    worksheet.Cells[row, 1].Value = "Attended Calls";
                    worksheet.Cells[row++, 2].Value = AttendedCalls;

                    worksheet.Cells[row, 1].Value = "Accepted Calls";
                    worksheet.Cells[row++, 2].Value = AcceptedCalls;

                    worksheet.Cells[row, 1].Value = "Rejected Calls";
                    worksheet.Cells[row++, 2].Value = RejectedCalls;

                    worksheet.Cells[row, 1].Value = "Rework Calls";
                    worksheet.Cells[row++, 2].Value = ReworkCalls;

                    worksheet.Cells[row, 1].Value = "Reject Percent";
                    worksheet.Cells[row++, 2].Value = RejectPercent;

                    worksheet.Cells[row, 1].Value = "Rework Percent";
                    worksheet.Cells[row++, 2].Value = ReworkPercent;

                    worksheet.Cells[row, 1].Value = "Total Inspected Qty";
                    worksheet.Cells[row++, 2].Value = TotalInspectedQty;

                    worksheet.Cells[row, 1].Value = "Total Rejected Qty";
                    worksheet.Cells[row++, 2].Value = TotalRejectedQty;

                    worksheet.Cells[row, 1].Value = "Total Rework Qty";
                    worksheet.Cells[row++, 2].Value = TotalReworkQty;

                    worksheet.Cells[row, 1].Value = "Rejected Qty Percent";
                    worksheet.Cells[row++, 2].Value = RejectedQtyPercent;

                    worksheet.Cells[row, 1].Value = "Rework Qty Percent";
                    worksheet.Cells[row++, 2].Value = ReworkQtyPercent;

                    worksheet.Cells[row, 1].Value = "Avg Aging Days";
                    worksheet.Cells[row++, 2].Value = AverageAgingDays;

                    // Add space before table
                    row += 2;

                    // ------------------------------
                    //  SECTION 2: RejectionList Table
                    // ------------------------------

                    // Table Header
                    worksheet.Cells[row, 1].Value = "Rejection Reason";
                    worksheet.Cells[row, 2].Value = "Sum of Rejected Inspection calls";
                    worksheet.Cells[row, 3].Value = "Sum of Rejected Qty";
                    worksheet.Row(row).Style.Font.Bold = true;

                    row++;

                    // Table Data
                    foreach (var item in rrList)
                    {
                        worksheet.Cells[row, 1].Value = item.RejReason;
                        worksheet.Cells[row, 2].Value = item.SumOfRejInspCall;
                        worksheet.Cells[row, 3].Value = item.SumOfRejQty;
                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();


                    var file = package.GetAsByteArray();
                    string fileName = $"InspectionSummaryReport_{DateTime.Now:dd-MM-yyyy HH-mm-ss}.xlsx";

                    return File(file,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);


                }

            }
            else if (SupplierId != "" && FromDate != null && ToDate != null)
            {
                int? pendingCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Pending", SupplierId);
                int? WaiverCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Waiver", SupplierId);
                int? AcceptedCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Accepted", SupplierId);
                int? RejectedCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Rejected", SupplierId);
                int? ReworkCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Rework", SupplierId);

                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "InspQty", SupplierId);
                var TotalRejectedQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "RejectQty", SupplierId);
                var TotalReworkQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "ReworkQty", SupplierId);
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryBySupplier(FromDate, ToDate, SupplierId);



                var avgAgingDays = _dropDownCollection.GetAvgAgingDaysBySupplier(FromDate, ToDate, SupplierId);
                var AverageAgingDays = Math.Round(avgAgingDays ?? 0, 2);
                using (var package = new OfficeOpenXml.ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Inspection Summary");

                    int row = 1;

                    // ------------------------------
                    //  SECTION 1: Header Single Values
                    // ------------------------------

                    worksheet.Cells[row, 1].Value = "Raised Calls";
                    worksheet.Cells[row++, 2].Value = RaisedCalls;

                    worksheet.Cells[row, 1].Value = "Waiver Calls";
                    worksheet.Cells[row++, 2].Value = WaiverCalls;

                    worksheet.Cells[row, 1].Value = "Attended Calls";
                    worksheet.Cells[row++, 2].Value = AttendedCalls;

                    worksheet.Cells[row, 1].Value = "Accepted Calls";
                    worksheet.Cells[row++, 2].Value = AcceptedCalls;

                    worksheet.Cells[row, 1].Value = "Rejected Calls";
                    worksheet.Cells[row++, 2].Value = RejectedCalls;

                    worksheet.Cells[row, 1].Value = "Rework Calls";
                    worksheet.Cells[row++, 2].Value = ReworkCalls;

                    worksheet.Cells[row, 1].Value = "Reject Percent";
                    worksheet.Cells[row++, 2].Value = RejectPercent;

                    worksheet.Cells[row, 1].Value = "Rework Percent";
                    worksheet.Cells[row++, 2].Value = ReworkPercent;

                    worksheet.Cells[row, 1].Value = "Total Inspected Qty";
                    worksheet.Cells[row++, 2].Value = TotalInspectedQty;

                    worksheet.Cells[row, 1].Value = "Total Rejected Qty";
                    worksheet.Cells[row++, 2].Value = TotalRejectedQty;

                    worksheet.Cells[row, 1].Value = "Total Rework Qty";
                    worksheet.Cells[row++, 2].Value = TotalReworkQty;

                    worksheet.Cells[row, 1].Value = "Rejected Qty Percent";
                    worksheet.Cells[row++, 2].Value = RejectedQtyPercent;

                    worksheet.Cells[row, 1].Value = "Rework Qty Percent";
                    worksheet.Cells[row++, 2].Value = ReworkQtyPercent;

                    worksheet.Cells[row, 1].Value = "Avg Aging Days";
                    worksheet.Cells[row++, 2].Value = AverageAgingDays;

                    // Add space before table
                    row += 2;

                    // ------------------------------
                    //  SECTION 2: RejectionList Table
                    // ------------------------------

                    // Table Header
                    worksheet.Cells[row, 1].Value = "Rejection Reason";
                    worksheet.Cells[row, 2].Value = "Sum of Rejected Inspection calls";
                    worksheet.Cells[row, 3].Value = "Sum of Rejected Qty";
                    worksheet.Row(row).Style.Font.Bold = true;

                    row++;

                    // Table Data
                    foreach (var item in rrList)
                    {
                        worksheet.Cells[row, 1].Value = item.RejReason;
                        worksheet.Cells[row, 2].Value = item.SumOfRejInspCall;
                        worksheet.Cells[row, 3].Value = item.SumOfRejQty;
                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();


                    var file = package.GetAsByteArray();
                    string fileName = $"InspectionSummaryReport_{DateTime.Now:dd-MM-yyyy HH-mm-ss}.xlsx";

                    return File(file,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);


                }


            }
            else if (SupplierId != "" && (FromDate == null || ToDate == null))
            {
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                int? pendingCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Pending", SupplierId);
                int? WaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Waiver", SupplierId);
                int? AcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Accepted", SupplierId);
                int? RejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rejected", SupplierId);
                int? ReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rework", SupplierId);
                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("InspQty", SupplierId);
                var TotalRejectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("RejectQty", SupplierId);
                var TotalReworkQty = _dropDownCollection.GetMonthlyQtyBySupplier("ReworkQty", SupplierId);
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryCurrentMonthBySupplier(SupplierId);

                var AvgAgingDays = _dropDownCollection.GetAvgAgingDaysCurrentMonthBySupplier(SupplierId);
                var AverageAgingDays = Math.Round(AvgAgingDays, 2);

                using (var package = new OfficeOpenXml.ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Inspection Summary");

                    int row = 1;

                    // ------------------------------
                    //  SECTION 1: Header Single Values
                    // ------------------------------

                    worksheet.Cells[row, 1].Value = "Raised Calls";
                    worksheet.Cells[row++, 2].Value = RaisedCalls;

                    worksheet.Cells[row, 1].Value = "Waiver Calls";
                    worksheet.Cells[row++, 2].Value = WaiverCalls;

                    worksheet.Cells[row, 1].Value = "Attended Calls";
                    worksheet.Cells[row++, 2].Value = AttendedCalls;

                    worksheet.Cells[row, 1].Value = "Accepted Calls";
                    worksheet.Cells[row++, 2].Value = AcceptedCalls;

                    worksheet.Cells[row, 1].Value = "Rejected Calls";
                    worksheet.Cells[row++, 2].Value = RejectedCalls;

                    worksheet.Cells[row, 1].Value = "Rework Calls";
                    worksheet.Cells[row++, 2].Value = ReworkCalls;

                    worksheet.Cells[row, 1].Value = "Reject Percent";
                    worksheet.Cells[row++, 2].Value = RejectPercent;

                    worksheet.Cells[row, 1].Value = "Rework Percent";
                    worksheet.Cells[row++, 2].Value = ReworkPercent;

                    worksheet.Cells[row, 1].Value = "Total Inspected Qty";
                    worksheet.Cells[row++, 2].Value = TotalInspectedQty;

                    worksheet.Cells[row, 1].Value = "Total Rejected Qty";
                    worksheet.Cells[row++, 2].Value = TotalRejectedQty;

                    worksheet.Cells[row, 1].Value = "Total Rework Qty";
                    worksheet.Cells[row++, 2].Value = TotalReworkQty;

                    worksheet.Cells[row, 1].Value = "Rejected Qty Percent";
                    worksheet.Cells[row++, 2].Value = RejectedQtyPercent;

                    worksheet.Cells[row, 1].Value = "Rework Qty Percent";
                    worksheet.Cells[row++, 2].Value = ReworkQtyPercent;

                    worksheet.Cells[row, 1].Value = "Avg Aging Days";
                    worksheet.Cells[row++, 2].Value = AverageAgingDays;

                    // Add space before table
                    row += 2;

                    // ------------------------------
                    //  SECTION 2: RejectionList Table
                    // ------------------------------

                    // Table Header
                    worksheet.Cells[row, 1].Value = "Rejection Reason";
                    worksheet.Cells[row, 2].Value = "Sum of Rejected Inspection calls";
                    worksheet.Cells[row, 3].Value = "Sum of Rejected Qty";
                    worksheet.Row(row).Style.Font.Bold = true;

                    row++;

                    // Table Data
                    foreach (var item in rrList)
                    {
                        worksheet.Cells[row, 1].Value = item.RejReason;
                        worksheet.Cells[row, 2].Value = item.SumOfRejInspCall;
                        worksheet.Cells[row, 3].Value = item.SumOfRejQty;
                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();


                    var file = package.GetAsByteArray();
                    string fileName = $"InspectionSummaryReport_{DateTime.Now:dd-MM-yyyy HH-mm-ss}.xlsx";

                    return File(file,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);


                }
            }
            else if (SupplierId == "" && FromDate != null && ToDate != null)
            {
                int? pendingCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Pending");
                int? WaiverCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Waiver");
                int? AcceptedCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Accepted");
                int? RejectedCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Rejected");
                int? ReworkCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Rework");

                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetCallsQtyByDate(FromDate, ToDate, "InspQty");
                var TotalRejectedQty = _dropDownCollection.GetCallsQtyByDate(FromDate, ToDate, "RejectQty");
                var TotalReworkQty = _dropDownCollection.GetCallsQtyByDate(FromDate, ToDate, "ReworkQty");
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryByDate(FromDate, ToDate);



                var avgAgingDays = _dropDownCollection.GetAvgAgingDaysByDate(FromDate, ToDate);
                var AverageAgingDays = Math.Round(avgAgingDays ?? 0, 2);


                using (var package = new OfficeOpenXml.ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Inspection Summary");

                    int row = 1;

                    // ------------------------------
                    //  SECTION 1: Header Single Values
                    // ------------------------------

                    worksheet.Cells[row, 1].Value = "Raised Calls";
                    worksheet.Cells[row++, 2].Value = RaisedCalls;

                    worksheet.Cells[row, 1].Value = "Waiver Calls";
                    worksheet.Cells[row++, 2].Value = WaiverCalls;

                    worksheet.Cells[row, 1].Value = "Attended Calls";
                    worksheet.Cells[row++, 2].Value = AttendedCalls;

                    worksheet.Cells[row, 1].Value = "Accepted Calls";
                    worksheet.Cells[row++, 2].Value = AcceptedCalls;

                    worksheet.Cells[row, 1].Value = "Rejected Calls";
                    worksheet.Cells[row++, 2].Value = RejectedCalls;

                    worksheet.Cells[row, 1].Value = "Rework Calls";
                    worksheet.Cells[row++, 2].Value = ReworkCalls;

                    worksheet.Cells[row, 1].Value = "Reject Percent";
                    worksheet.Cells[row++, 2].Value = RejectPercent;

                    worksheet.Cells[row, 1].Value = "Rework Percent";
                    worksheet.Cells[row++, 2].Value = ReworkPercent;

                    worksheet.Cells[row, 1].Value = "Total Inspected Qty";
                    worksheet.Cells[row++, 2].Value = TotalInspectedQty;

                    worksheet.Cells[row, 1].Value = "Total Rejected Qty";
                    worksheet.Cells[row++, 2].Value = TotalRejectedQty;

                    worksheet.Cells[row, 1].Value = "Total Rework Qty";
                    worksheet.Cells[row++, 2].Value = TotalReworkQty;

                    worksheet.Cells[row, 1].Value = "Rejected Qty Percent";
                    worksheet.Cells[row++, 2].Value = RejectedQtyPercent;

                    worksheet.Cells[row, 1].Value = "Rework Qty Percent";
                    worksheet.Cells[row++, 2].Value = ReworkQtyPercent;

                    worksheet.Cells[row, 1].Value = "Avg Aging Days";
                    worksheet.Cells[row++, 2].Value = AverageAgingDays;

                    // Add space before table
                    row += 2;

                    // ------------------------------
                    //  SECTION 2: RejectionList Table
                    // ------------------------------

                    // Table Header
                    worksheet.Cells[row, 1].Value = "Rejection Reason";
                    worksheet.Cells[row, 2].Value = "Sum of Rejected Inspection calls";
                    worksheet.Cells[row, 3].Value = "Sum of Rejected Qty";
                    worksheet.Row(row).Style.Font.Bold = true;

                    row++;

                    // Table Data
                    foreach (var item in rrList)
                    {
                        worksheet.Cells[row, 1].Value = item.RejReason;
                        worksheet.Cells[row, 2].Value = item.SumOfRejInspCall;
                        worksheet.Cells[row, 3].Value = item.SumOfRejQty;
                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();


                    var file = package.GetAsByteArray();
                    string fileName = $"InspectionSummaryReport_{DateTime.Now:dd-MM-yyyy HH-mm-ss}.xlsx";

                    return File(file,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);


                }
            }
            else
            {
                return Content("Something went wrong...!");
            }
        }
        [HttpGet]
        public JsonResult GetInspAnalysisByDate(string SupplierId, DateTime? FromDate, DateTime? ToDate)
        {
            if (SupplierId != "" && FromDate != null && ToDate != null)
            {
                int? pendingCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Pending", SupplierId);
                int? WaiverCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Waiver", SupplierId);
                int? AcceptedCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Accepted", SupplierId);
                int? RejectedCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Rejected", SupplierId);
                int? ReworkCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Rework", SupplierId);

                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "InspQty", SupplierId);
                var TotalRejectedQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "RejectQty", SupplierId);
                var TotalReworkQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "ReworkQty", SupplierId);
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryBySupplier(FromDate, ToDate, SupplierId);



                var avgAgingDays = _dropDownCollection.GetAvgAgingDaysBySupplier(FromDate, ToDate, SupplierId);
                var AverageAgingDays = Math.Round(avgAgingDays ?? 0, 2);


                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }
            else if (FromDate != null && ToDate != null)
            {
                int? pendingCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Pending");
                int? WaiverCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Waiver");
                int? AcceptedCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Accepted");
                int? RejectedCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Rejected");
                int? ReworkCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Rework");

                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;

                //var TotalInspectedQty = _db.QLT_PODetailsTrs
                //                       .Where(s => s.TrType == 2 && s.IsDelete == false
                //                       && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value >= FromDate
                //                       && s.EngAttendedDate.Value <= ToDate)
                //                       .Sum(s => s.Unit == "KG" ? 1m : (decimal?)s.QtyUse) ?? 0;

                //var TotalRejectedQty = _db.QLT_PODetailsTrs
                //                    .Where(s => s.Status == "Rejected" && s.TrType == 2 && s.IsDelete == false
                //                    && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value >= FromDate
                //                    && s.EngAttendedDate.Value <= ToDate)
                //                    .Sum(s => (decimal?)s.QtyReject) ?? 0;
                //var TotalReworkQty = _db.QLT_PODetailsTrs
                //                   .Where(s => s.Status == "Rework" && s.TrType == 2 && s.IsDelete == false
                //                   && s.ReworkDate.HasValue && s.ReworkDate.Value >= FromDate
                //                   && s.ReworkDate.Value <= ToDate)
                //                   .Sum(s => (decimal?)s.QtyRework) ?? 0;
                var TotalInspectedQty = _dropDownCollection.GetCallsQtyByDate(FromDate, ToDate, "InspQty");
                var TotalRejectedQty = _dropDownCollection.GetCallsQtyByDate(FromDate, ToDate, "RejectQty");
                var TotalReworkQty = _dropDownCollection.GetCallsQtyByDate(FromDate, ToDate, "ReworkQty");
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();
                //if (RejectMasterData.Count > 0)
                //{
                //    foreach (var item in RejectMasterData)
                //    {
                //        //var SumOfRejInspCall = _db.QLT_PODetailsTrs.Where(s => s.RejID == item.Id.ToString() && s.TrType == 2 && s.IsDelete == false
                //        //                        && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value >= FromDate.Value
                //        //                        && s.EngAttendedDate.Value <= ToDate.Value).Count();
                //        //var SumOfRejQty = _db.QLT_PODetailsTrs
                //        //    .Where(s => s.RejID == item.Id.ToString() && s.TrType == 2 && s.IsDelete == false
                //        //        && s.EngAttendedDate.HasValue
                //        //        && s.EngAttendedDate.Value >= FromDate.Value
                //        //        && s.EngAttendedDate.Value <= ToDate.Value)
                //        //    .Sum(s => (decimal?)s.QtyReject) ?? 0;
                //        var fromParam = new SqlParameter("@FromDate", FromDate.Value);
                //        var toParam = new SqlParameter("@ToDate", ToDate.Value);
                //        var rejIdParam = new SqlParameter("@RejID", item.Id.ToString());

                //        var result = _db.Database
                //            .SqlQuery<RejectSummary>(
                //                "EXEC sp_GetRejectSummary @FromDate, @ToDate, @RejID",
                //                fromParam, toParam, rejIdParam)
                //            .FirstOrDefault();

                //        var SumOfRejInspCall = result?.TotalRecords ?? 0;
                //        var SumOfRejQty = result?.TotalRejectQty ?? 0;
                //        var RejReason = item.RReason?.Trim();
                //        rrList.Add(new RejectList
                //        {
                //            RejReason = RejReason,
                //            SumOfRejQty = SumOfRejQty,
                //            SumOfRejInspCall = SumOfRejInspCall
                //        });
                //    }
                //}
                rrList = _dropDownCollection.GetRejectSummaryByDate(FromDate, ToDate);

                //var avgAgingDays = _db.QLT_PODetailsTrs
                //    .Where(x => x.TrType == 2 && x.IsDelete == false)
                //    .Where(x => x.SuppOfferDate.HasValue && x.EngAttendedDate.HasValue)
                //    .Where(x => x.SuppOfferDate.Value >= FromDate.Value && x.SuppOfferDate.Value <= ToDate.Value)
                //    .Select(x => DbFunctions.DiffDays(
                //        DbFunctions.TruncateTime(x.SuppOfferDate.Value),
                //        DbFunctions.TruncateTime(x.EngAttendedDate.Value)
                //    ))
                //    .DefaultIfEmpty(0)
                //    .Average();

                var avgAgingDays = _dropDownCollection.GetAvgAgingDaysByDate(FromDate, ToDate);
                var AverageAgingDays = Math.Round(avgAgingDays ?? 0, 2);


                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new
                {
                    status = false
                }, JsonRequestBehavior.AllowGet);
            }


        }
        [HttpGet]
        public JsonResult GetInspAnalysisBySupplier(string SupplierId, DateTime? FromDate, DateTime? ToDate)
        {
            if (SupplierId != "" && FromDate != null && ToDate != null)
            {
                int? pendingCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Pending", SupplierId);
                int? WaiverCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Waiver", SupplierId);
                int? AcceptedCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Accepted", SupplierId);
                int? RejectedCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Rejected", SupplierId);
                int? ReworkCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Rework", SupplierId);

                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "InspQty", SupplierId);
                var TotalRejectedQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "RejectQty", SupplierId);
                var TotalReworkQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "ReworkQty", SupplierId);
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryBySupplier(FromDate, ToDate, SupplierId);



                var avgAgingDays = _dropDownCollection.GetAvgAgingDaysBySupplier(FromDate, ToDate, SupplierId);
                var AverageAgingDays = Math.Round(avgAgingDays ?? 0, 2);


                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }
            else if (SupplierId != "" && (FromDate == null || ToDate == null))
            {
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                int? pendingCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Pending", SupplierId);
                int? WaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Waiver", SupplierId);
                int? AcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Accepted", SupplierId);
                int? RejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rejected", SupplierId);
                int? ReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rework", SupplierId);
                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("InspQty", SupplierId);
                var TotalRejectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("RejectQty", SupplierId);
                var TotalReworkQty = _dropDownCollection.GetMonthlyQtyBySupplier("ReworkQty", SupplierId);
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryCurrentMonthBySupplier(SupplierId);

                var AvgAgingDays = _dropDownCollection.GetAvgAgingDaysCurrentMonthBySupplier(SupplierId);
                var AverageAgingDays = Math.Round(AvgAgingDays, 2);

                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }
            else if (SupplierId == "" && (FromDate == null || ToDate == null))
            {
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                int? pendingCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Pending");
                int? WaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Waiver");
                int? AcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Accepted");
                int? RejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Rejected");
                int? ReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Rework");
                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;

                var TotalInspectedQty = _dropDownCollection.GetMonthlyQtyByAction("InspQty");
                var TotalRejectedQty = _dropDownCollection.GetMonthlyQtyByAction("RejectQty");
                var TotalReworkQty = _dropDownCollection.GetMonthlyQtyByAction("ReworkQty");
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryCurrentMonth();

                var AvgAgingDays = _dropDownCollection.GetAvgAgingDaysCurrentMonth();
                var AverageAgingDays = Math.Round(AvgAgingDays, 2);

                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                int? pendingCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Pending");
                int? WaiverCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Waiver");
                int? AcceptedCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Accepted");
                int? RejectedCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Rejected");
                int? ReworkCalls = _dropDownCollection.GetCallsByStatus(FromDate, ToDate, "Rework");
                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;
                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                var TotalInspectedQty = _dropDownCollection.GetCallsQtyByDate(FromDate, ToDate, "InspQty");
                var TotalRejectedQty = _dropDownCollection.GetCallsQtyByDate(FromDate, ToDate, "RejectQty");
                var TotalReworkQty = _dropDownCollection.GetCallsQtyByDate(FromDate, ToDate, "ReworkQty");
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();
                rrList = _dropDownCollection.GetRejectSummaryByDate(FromDate, ToDate);
                var avgAgingDays = _dropDownCollection.GetAvgAgingDaysByDate(FromDate, ToDate);
                var AverageAgingDays = Math.Round(avgAgingDays ?? 0, 2);
                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }


        }
        [HttpGet]
        public JsonResult GetDefaultInspAnalysis(string SupplierId)
        {
            if (SupplierId != "")
            {
                // Supp Current Month Data
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                int? pendingCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Pending", SupplierId);
                int? WaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Waiver", SupplierId);
                int? AcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Accepted", SupplierId);
                int? RejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rejected", SupplierId);
                int? ReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rework", SupplierId);
                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("InspQty", SupplierId);
                var TotalRejectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("RejectQty", SupplierId);
                var TotalReworkQty = _dropDownCollection.GetMonthlyQtyBySupplier("ReworkQty", SupplierId);
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryCurrentMonthBySupplier(SupplierId);

                var AvgAgingDays = _dropDownCollection.GetAvgAgingDaysCurrentMonthBySupplier(SupplierId);
                var AverageAgingDays = Math.Round(AvgAgingDays, 2);

                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                //int? pendingCalls = _db.QLT_PODetailsTrs
                //        .Where(s => s.Status != "Accepted" && s.Status != "Rejected" && s.Status != "Rework" && s.Status != "Waiver"
                //                    && s.TrType == 2 && s.IsDelete == false
                //                    && s.SuppOfferDate.HasValue
                //                    && s.SuppOfferDate.Value.Month == currentMonth
                //                    && s.SuppOfferDate.Value.Year == currentYear)
                //        .Count();

                //int? WaiverCalls = _db.QLT_PODetailsTrs.Where(s => s.Status == "Waiver" && s.TrType == 2 && s.IsDelete == false
                //                                        && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                //                                        && s.EngAttendedDate.Value.Year == currentYear).Count();

                //int? AcceptedCalls = _db.QLT_PODetailsTrs.Where(s => s.Status == "Accepted" && s.TrType == 2 && s.IsDelete == false
                //                                        && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                //                                        && s.EngAttendedDate.Value.Year == currentYear).Count();

                //int? RejectedCalls = _db.QLT_PODetailsTrs.Where(s => s.Status == "Rejected" && s.TrType == 2 && s.IsDelete == false
                //                                        && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                //                                        && s.EngAttendedDate.Value.Year == currentYear).Count();


                //int? ReworkCalls = _db.QLT_PODetailsTrs.Where(s => s.Status == "Rework" && s.TrType == 2 && s.IsDelete == false
                //                                        && s.ReworkDate.HasValue && s.ReworkDate.Value.Month == currentMonth
                //                                        && s.ReworkDate.Value.Year == currentYear).Count();

                int? pendingCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Pending");
                int? WaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Waiver");
                int? AcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Accepted");
                int? RejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Rejected");
                int? ReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCount("Rework");
                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;

                //var TotalInspectedQty = _db.QLT_PODetailsTrs
                //        .Where(s => s.TrType == 2 && s.IsDelete == false
                //                    && s.EngAttendedDate.HasValue
                //                    && s.EngAttendedDate.Value.Month == currentMonth
                //                    && s.EngAttendedDate.Value.Year == currentYear)
                //        .Sum(s => s.Unit == "KG" ? 1m : (decimal?)s.QtyUse) ?? 0;
                //var TotalRejectedQty = _db.QLT_PODetailsTrs
                //                    .Where(s => s.Status == "Rejected" && s.TrType == 2 && s.IsDelete == false
                //                    && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                //                    && s.EngAttendedDate.Value.Year == currentYear)
                //                    .Sum(s => (decimal?)s.QtyReject) ?? 0;
                //var TotalReworkQty = _db.QLT_PODetailsTrs
                //                   .Where(s => s.Status == "Rework" && s.TrType == 2 && s.IsDelete == false
                //                   && s.ReworkDate.HasValue && s.ReworkDate.Value.Month == currentMonth
                //                   && s.ReworkDate.Value.Year == currentYear)
                //                   .Sum(s => (decimal?)s.QtyRework) ?? 0;
                var TotalInspectedQty = _dropDownCollection.GetMonthlyQtyByAction("InspQty");
                var TotalRejectedQty = _dropDownCollection.GetMonthlyQtyByAction("RejectQty");
                var TotalReworkQty = _dropDownCollection.GetMonthlyQtyByAction("ReworkQty");
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();
                //if (RejectMasterData.Count > 0)
                //{
                //    foreach (var item in RejectMasterData)
                //    {
                //        var SumOfRejInspCall = _db.QLT_PODetailsTrs.Where(s => s.RejID == item.Id.ToString() && s.TrType == 2 && s.IsDelete == false
                //                                && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                //                                && s.EngAttendedDate.Value.Year == currentYear).Count();
                //        var SumOfRejQty = _db.QLT_PODetailsTrs.Where(s => s.RejID == item.Id.ToString() && s.TrType == 2 && s.IsDelete == false
                //                                && s.EngAttendedDate.HasValue && s.EngAttendedDate.Value.Month == currentMonth
                //                                && s.EngAttendedDate.Value.Year == currentYear).Sum(s => (decimal?)s.QtyReject) ?? 0;
                //        var RejReason = item.RReason?.Trim();
                //        rrList.Add(new RejectList
                //        {
                //            RejReason = RejReason,
                //            SumOfRejQty = SumOfRejQty,
                //            SumOfRejInspCall = SumOfRejInspCall
                //        });
                //    }
                //}
                rrList = _dropDownCollection.GetRejectSummaryCurrentMonth();
                //var Avgrecords = _db.QLT_PODetailsTrs
                //       .Where(x => x.TrType == 2 && x.IsDelete == false)
                //       .Where(x => x.SuppOfferDate.HasValue && x.EngAttendedDate.HasValue)
                //       .Where(x => x.SuppOfferDate.Value.Month == currentMonth && x.SuppOfferDate.Value.Year == currentYear)
                //       .ToList();
                //var AvgAgingDays = Avgrecords
                //.Select(x => (x.EngAttendedDate.Value - x.SuppOfferDate.Value).TotalDays)
                //.DefaultIfEmpty(0)
                //.Average();
                var AvgAgingDays = _dropDownCollection.GetAvgAgingDaysCurrentMonth();
                var AverageAgingDays = Math.Round(AvgAgingDays, 2);

                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }




        }
        [HttpGet]
        public JsonResult GetSuppInspAnalysisByDate(DateTime? FromDate, DateTime? ToDate)
        {
            string SupplierId = Session["UserID"].ToString().Trim();
            if (!string.IsNullOrEmpty(SupplierId) && FromDate != null && ToDate != null)
            {
                int? pendingCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Pending", SupplierId);
                int? WaiverCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Waiver", SupplierId);
                int? AcceptedCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Accepted", SupplierId);
                int? RejectedCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Rejected", SupplierId);
                int? ReworkCalls = _dropDownCollection.GetCallsBySupplier(FromDate, ToDate, "Rework", SupplierId);

                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "InspQty", SupplierId);
                var TotalRejectedQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "RejectQty", SupplierId);
                var TotalReworkQty = _dropDownCollection.GetCallsQtyBySupplier(FromDate, ToDate, "ReworkQty", SupplierId);
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryBySupplier(FromDate, ToDate, SupplierId);



                var avgAgingDays = _dropDownCollection.GetAvgAgingDaysBySupplier(FromDate, ToDate, SupplierId);
                var AverageAgingDays = Math.Round(avgAgingDays ?? 0, 2);


                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }

            else
            {
                return Json(new
                {
                    status = false
                }, JsonRequestBehavior.AllowGet);
            }


        }
        [HttpGet]
        public JsonResult GetSuppDefaultInspAnalysis()
        {
            string SupplierId = Session["UserID"].ToString().Trim();
            if (!string.IsNullOrEmpty(SupplierId))
            {
                // Supp Current Month Data
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                int? pendingCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Pending", SupplierId);
                int? WaiverCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Waiver", SupplierId);
                int? AcceptedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Accepted", SupplierId);
                int? RejectedCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rejected", SupplierId);
                int? ReworkCalls = _dropDownCollection.GetCurrentMonthlCallsCountBySupplier("Rework", SupplierId);
                int? AttendedCalls = AcceptedCalls + RejectedCalls + ReworkCalls;
                int? RaisedCalls = WaiverCalls + AttendedCalls + pendingCalls;

                decimal RejectPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(RejectedCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;
                decimal ReworkPercent = AttendedCalls > 0 ? Math.Round((Convert.ToDecimal(ReworkCalls) / Convert.ToDecimal(AttendedCalls)) * 100, 2) : 0;


                var TotalInspectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("InspQty", SupplierId);
                var TotalRejectedQty = _dropDownCollection.GetMonthlyQtyBySupplier("RejectQty", SupplierId);
                var TotalReworkQty = _dropDownCollection.GetMonthlyQtyBySupplier("ReworkQty", SupplierId);
                decimal RejectedQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalRejectedQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;
                decimal ReworkQtyPercent = TotalInspectedQty > 0 ? Math.Round((Convert.ToDecimal(TotalReworkQty) / Convert.ToDecimal(TotalInspectedQty)) * 100, 2) : 0;

                var RejectMasterData = _db.RejectMasters.Where(s => s.IsDelete == false).ToList();
                List<RejectList> rrList = new List<RejectList>();

                rrList = _dropDownCollection.GetRejectSummaryCurrentMonthBySupplier(SupplierId);

                var AvgAgingDays = _dropDownCollection.GetAvgAgingDaysCurrentMonthBySupplier(SupplierId);
                var AverageAgingDays = Math.Round(AvgAgingDays, 2);

                return Json(new
                {
                    raisedCalls = RaisedCalls,
                    waiverCalls = WaiverCalls,
                    acceptedCalls = AcceptedCalls,
                    rejectedCalls = RejectedCalls,
                    attendedCalls = AttendedCalls,
                    reworkCalls = ReworkCalls,
                    rejectPercent = RejectPercent,
                    reworkPercent = ReworkPercent,
                    totalInspectedQty = TotalInspectedQty,
                    totalRejectedQty = TotalRejectedQty,
                    totalReworkQty = TotalReworkQty,
                    rejectedQtyPercent = RejectedQtyPercent,
                    reworkQtyPercent = ReworkQtyPercent,
                    RejectionList = rrList,
                    avgAgingDays = AverageAgingDays
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new
                {
                    status = false
                }, JsonRequestBehavior.AllowGet);
            }



        }
        #endregion


        public ActionResult DataByMonthYear(int month, int year)
        {
            int? SId = Convert.ToInt32(Session["ID"].ToString());
            string SUserId = Session["UserID"].ToString();
            int? pId = Convert.ToInt32(Session["RoleID"].ToString());
            int? TotalList = null;
            int? PendingList = null;
            int? Allocated = null;
            int? Reworked = null;
            int? Approved = null;
            int? RejectedList = null;
            if (pId == 1 || pId == 2)
            {//SuperAdmin, Admin
                TotalList = _dropDownCollection.GetTotalListByMonYear(month, year, 1, "", "", 0);
                PendingList = _dropDownCollection.GetTotalListByMonYear(month, year, 5, "", "", 0);
                Allocated = _dropDownCollection.GetTotalListByMonYear(month, year, 9, "", "", 0);
                Reworked = _dropDownCollection.GetTotalListByMonYear(month, year, 13, "", "", 0);
                Approved = _dropDownCollection.GetTotalListByMonYear(month, year, 17, "", "", 0);
                RejectedList = _dropDownCollection.GetTotalListByMonYear(month, year, 21, "", "", 0);
            }
            else if (pId == 3)
            {//Supplier
                TotalList = _dropDownCollection.GetTotalListByMonYear(month, year, 2, SUserId, "", 0);
                PendingList = _dropDownCollection.GetTotalListByMonYear(month, year, 6, SUserId, "", 0);
                Allocated = _dropDownCollection.GetTotalListByMonYear(month, year, 10, SUserId, "", 0);
                Reworked = _dropDownCollection.GetTotalListByMonYear(month, year, 14, SUserId, "", 0);
                Approved = _dropDownCollection.GetTotalListByMonYear(month, year, 18, SUserId, "", 0);
                RejectedList = _dropDownCollection.GetTotalListByMonYear(month, year, 22, SUserId, "", 0);
            }
            else if (pId == 4 || pId == 6 || pId == 34)
            {
                //Buyer & QLTMgr & Planning
                string Office = Session["PO"].ToString();
                TotalList = _dropDownCollection.GetTotalListByMonYear(month, year, 3, "", Office, 0);
                PendingList = _dropDownCollection.GetTotalListByMonYear(month, year, 7, "", Office, 0);
                Allocated = _dropDownCollection.GetTotalListByMonYear(month, year, 11, "", Office, 0);
                Reworked = _dropDownCollection.GetTotalListByMonYear(month, year, 15, "", Office, 0);
                Approved = _dropDownCollection.GetTotalListByMonYear(month, year, 19, "", Office, 0);
                RejectedList = _dropDownCollection.GetTotalListByMonYear(month, year, 23, "", Office, 0);
            }
            else if (pId == 7)
            {//QLT Eng.  
                int? ENGId = Convert.ToInt32(Session["ENGId"].ToString());
                TotalList = _dropDownCollection.GetTotalListByMonYear(month, year, 4, "", "", ENGId);
                PendingList = _dropDownCollection.GetTotalListByMonYear(month, year, 8, "", "", ENGId);
                Allocated = _dropDownCollection.GetTotalListByMonYear(month, year, 12, "", "", ENGId);
                Reworked = _dropDownCollection.GetTotalListByMonYear(month, year, 16, "", "", ENGId);
                Approved = _dropDownCollection.GetTotalListByMonYear(month, year, 20, "", "", ENGId);
                RejectedList = _dropDownCollection.GetTotalListByMonYear(month, year, 24, "", "", ENGId);
            }


            // Your logic here
            return Json(new { month, year, TotalList, PendingList, Allocated, Reworked, Approved, RejectedList }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult BarChart()
        {
            int? pId = Convert.ToInt32(Session["RoleID"].ToString());
            List<object> data = new List<object>();
            if (pId == 1 || pId == 2 || pId == 4)
            {
                List<string> labels = _db.V_POMonthYearWiseOrder.Select(s => s.WareHouse).ToList();
                data.Add(labels);
                List<int> TotalOrder1 = _db.V_POMonthYearWiseOrder.Select(s => s.TotalCount).ToList();
                data.Add(TotalOrder1);
            }
            else if (pId == 3)
            {
                string BPCode = Session["UserID"].ToString();
                SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
                connection.Open();
                SqlCommand command = new SqlCommand($"SELECT Warehouse FROM(SELECT DISTINCT Warehouse, Order_Number FROM  dbo.PODetailsTrs where BP_Code = '{BPCode}') AS dt GROUP BY Warehouse", connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                List<string> labels = new List<string>();

                adapter.Fill(dataTable);
                foreach (DataRow row in dataTable.Rows)
                {
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        labels.Add(row[column.ColumnName].ToString());
                    }
                }
                connection.Close();

                List<int> TotalOrder1 = new List<int>();
                connection.Open();
                SqlCommand command1 = new SqlCommand($"SELECT COUNT(*) AS TotalCount FROM(SELECT DISTINCT Warehouse, Order_Number FROM  dbo.PODetailsTrs where BP_Code = '{BPCode}') AS dt GROUP BY Warehouse", connection);
                SqlDataAdapter adapter1 = new SqlDataAdapter(command1);
                DataTable dataTable1 = new DataTable();

                adapter1.Fill(dataTable1);
                foreach (DataRow row in dataTable1.Rows)
                {
                    foreach (DataColumn column in dataTable1.Columns)
                    {
                        string temp = row[column.ColumnName].ToString();
                        TotalOrder1.Add(int.Parse(temp));
                    }
                }
                connection.Close();
                data.Add(labels);
                data.Add(TotalOrder1);
            }
            return Json(data, JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult CircleChart()
        {
            List<object> data = new List<object>();
            int? pId = Convert.ToInt32(Session["RoleID"].ToString());
            if (pId == 1 || pId == 2 || pId == 4)
            {
                List<string> labels = _db.V_PMSCChart.Select(s => s.WareHouse).ToList();
                data.Add(labels);
                List<int> TotalOrder1 = _db.V_PMSCChart.Select(s => s.TotalCount).ToList();
                data.Add(TotalOrder1);
            }
            else if (pId == 3)
            {
                string BPCode = Session["UserID"].ToString();
                SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
                connection.Open();
                SqlCommand command = new SqlCommand($"SELECT Ship_From_Warehouse AS WareHouse FROM (SELECT DISTINCT Ship_From_Warehouse, Purchase_Order, PO_line FROM dbo.PMSCs  where BP_Code = '{BPCode}') AS dt GROUP BY Ship_From_Warehouse", connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                List<string> labels = new List<string>();

                adapter.Fill(dataTable);
                foreach (DataRow row in dataTable.Rows)
                {
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        labels.Add(row[column.ColumnName].ToString());
                    }
                }
                connection.Close();

                List<int> TotalOrder1 = new List<int>();
                connection.Open();
                SqlCommand command1 = new SqlCommand($"SELECT  COUNT(*) AS TotalCount FROM (SELECT DISTINCT Ship_From_Warehouse, Purchase_Order, PO_line FROM dbo.PMSCs  where BP_Code = '{BPCode}') AS dt GROUP BY Ship_From_Warehouse", connection);
                SqlDataAdapter adapter1 = new SqlDataAdapter(command1);
                DataTable dataTable1 = new DataTable();

                adapter1.Fill(dataTable1);
                foreach (DataRow row in dataTable1.Rows)
                {
                    foreach (DataColumn column in dataTable1.Columns)
                    {
                        string temp = row[column.ColumnName].ToString();
                        TotalOrder1.Add(int.Parse(temp));
                    }
                }
                connection.Close();
                data.Add(labels);
                data.Add(TotalOrder1);
            }


            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult CircleDueChart()
        {
            List<object> data = new List<object>();
            List<string> labels = _db.V_DashDueChart.Select(s => s.Label).ToList();
            data.Add(labels);
            List<int> TotalOrder1 = _db.V_DashDueChart.Select(s => s.Occurence).ToList();
            data.Add(TotalOrder1);

            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}