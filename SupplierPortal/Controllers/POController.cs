using Castle.Core.Logging;
using SUP_BAL.BAL;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SupplierPortal.CustomeAttribute;
using SupplierPortal.Utility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class POController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<PODetailsTr> _genericPOTrRepository;
        private IGenericRepository<QLT_PODetailsTrs> _genericQLTPOTrRepository;
        private IGenericRepository<EngineerMaster> _genericEngRepository;
        private PODetailsBAL _PODTrBAL;
        private DropDownCollection _dropDownCollection;
        //mail data
        string SUser = "Supplier", BUser = "Buyer", QUser = "QCMGR", EUser = "QCEng";
        decimal? ActualQty;
        string SupMail, BuyerMail, QLTMail, QLTEngMail, qtyOffer, createdate, ctNumbr, order_number, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit;
        int? line_number;
        public POController(ILogger logger, PODetailsBAL PODTrBAL, DropDownCollection dropDownCollection, IGenericRepository<QLT_PODetailsTrs> genericQLTPOTrRepository, IGenericRepository<EngineerMaster> genericEngRepository, IGenericRepository<PODetailsTr> genericPOTrRepository)
        {
            _logger = logger;
            _PODTrBAL = PODTrBAL;
            _genericPOTrRepository = genericPOTrRepository;
            _genericQLTPOTrRepository = genericQLTPOTrRepository;
            _genericEngRepository = genericEngRepository;
            _dropDownCollection = dropDownCollection;
        }
        // GET: PO
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult GetPOTableData(int draw, int start, int length)
        {
            string SUserId = Session["UserID"].ToString();
            int? SRoleId = Convert.ToInt32(Session["RoleID"].ToString());
            try
            {
                //var sortColumnIndex = HttpContext.Request.Params["order[0][column]"];
                //var sortColumn1 = Request["order[0][dir]"];
                //var sortColumn1 = Request.Params.Get("columns[" + Request.Params.Get("order[0][column]") + "][name]");
                var sortColumn = HttpContext.Request.Params["order[0][column]"];
                var sortColumnAscDesc = HttpContext.Request.Params["order[0][dir]"];
                var search_ONumbrValue = Request.Params.Get("search_OrderNumbr");
                var search_orderdate = Request.Params.Get("search_orderdate");
                var searchItem = Request.Params.Get("search_Item");
                var search_DescValue = Request.Params.Get("search_Desc");
                var search_dlvryValue = Request.Params.Get("search_dlvrydate");
                var search_salordrValue = Request.Params.Get("search_salesordr");
                var search_warehouse = Request.Params.Get("search_warehouse");
                var search_buyercode = Request.Params.Get("search_buyercode");
                var search_buyername = Request.Params.Get("search_buyername");
                var search_bpcode = Request.Params.Get("search_bpcode");
                var search_bpname = Request.Params.Get("search_bpname");
                var search_office = Request.Params.Get("search_office");

                int pageSize = length > 0 ? length : 0;
                int skip = start == 10 ? 2 : start > 0 ? (start / length) + 1 : 1;
                int resultTotal = 0;
                if (SRoleId == 1 || SRoleId == 2 || SRoleId == 4)
                {
                    var POdata = _PODTrBAL.AllAdminFilterApplyPO(search_orderdate, search_dlvryValue, search_ONumbrValue, skip, pageSize, sortColumn, sortColumnAscDesc, searchItem, search_DescValue, search_salordrValue
                        , search_warehouse, search_buyercode, search_buyername, search_bpcode, search_bpname, search_office).ToList();

                    if (!string.IsNullOrEmpty(search_orderdate))
                    {
                        POdata.Where(s => s.Order_Date == Convert.ToDateTime(search_orderdate)).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(searchItem))
                    {
                        POdata.Where(s => s.Item == searchItem).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_ONumbrValue))
                    {
                        POdata.Where(s => s.Order_Number == search_ONumbrValue).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_DescValue))
                    {
                        POdata.Where(s => s.Description == search_DescValue).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_dlvryValue))
                    {
                        POdata.Where(s => s.Planned_RC_DateLine == Convert.ToDateTime(search_dlvryValue)).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_salordrValue))
                    {
                        POdata.Where(s => s.Sales_Order == search_salordrValue).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    //////////////////////////
                    else if (!string.IsNullOrEmpty(search_warehouse))
                    {
                        POdata.Where(s => s.Warehouse.Contains(search_warehouse)).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_buyercode))
                    {
                        POdata.Where(s => s.Buyer_Code == search_buyercode).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_buyername))
                    {
                        POdata.Where(s => s.Buyer == search_buyername).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_bpcode))
                    {
                        POdata.Where(s => s.BP_Code == search_bpcode).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_bpname))
                    {
                        POdata.Where(s => s.BP_Name == search_bpname).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }


                    else
                    {
                        POdata.ToList();
                    }
                    resultTotal = POdata.Count > 0 ? POdata.FirstOrDefault().TotalRows : 0;
                    var result = Json(new
                    {
                        draw = draw,
                        recordsFiltered = resultTotal,
                        recordsTotal = resultTotal,
                        data = POdata,
                        MaxJsonLength = int.MaxValue
                    }, JsonRequestBehavior.AllowGet);
                    result.MaxJsonLength = Int32.MaxValue;
                    return result;
                }
                else
                {
                    // var POdata = _PODTrBAL.AllUserFilterApplyPO(search_orderdate, search_ONumbrValue, skip, pageSize, sortColumn, sortColumnAscDesc, searchItem, search_DescValue, SUserId).ToList();

                    var POdata = _PODTrBAL.AllUserFilterApplyPO(search_orderdate, search_dlvryValue, search_ONumbrValue, skip, pageSize, sortColumn, sortColumnAscDesc, searchItem, search_DescValue, search_salordrValue
                        , search_warehouse, search_buyercode, search_buyername, search_bpcode, search_bpname, search_office, SUserId).ToList();

                    if (!string.IsNullOrEmpty(search_orderdate))
                    {
                        POdata.Where(s => s.Order_Date == Convert.ToDateTime(search_orderdate)).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(searchItem))
                    {
                        POdata.Where(s => s.Item == searchItem).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_ONumbrValue))
                    {
                        POdata.Where(s => s.Order_Number == search_ONumbrValue).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_DescValue))
                    {
                        POdata.Where(s => s.Description == search_DescValue).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_dlvryValue))
                    {
                        POdata.Where(s => s.Planned_RC_DateLine == Convert.ToDateTime(search_dlvryValue)).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_salordrValue))
                    {
                        POdata.Where(s => s.Sales_Order == search_salordrValue).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    //////////////////////////
                    else if (!string.IsNullOrEmpty(search_warehouse))
                    {
                        POdata.Where(s => s.Warehouse.Contains(search_warehouse)).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_buyercode))
                    {
                        POdata.Where(s => s.Buyer_Code == search_buyercode).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_buyername))
                    {
                        POdata.Where(s => s.Buyer == search_buyername).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_bpcode))
                    {
                        POdata.Where(s => s.BP_Code == search_bpcode).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }
                    else if (!string.IsNullOrEmpty(search_bpname))
                    {
                        POdata.Where(s => s.BP_Name == search_bpname).GroupBy(s => s.Id).Select(s => s.FirstOrDefault());
                    }


                    else
                    {
                        POdata.ToList();
                    }
                    resultTotal = POdata.Count > 0 ? POdata.FirstOrDefault().TotalRows : 0;
                    var result = Json(new
                    {
                        draw = draw,
                        recordsFiltered = resultTotal,
                        recordsTotal = resultTotal,
                        data = POdata,
                        MaxJsonLength = int.MaxValue
                    }, JsonRequestBehavior.AllowGet);
                    result.MaxJsonLength = Int32.MaxValue;
                    return result;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public FileResult DownLoadPOPDF(string DrawingPOPath)
        {
            if (DrawingPOPath != null)
            {
                string path = DrawingPOPath;
                return File(path, "application/force-download", Path.GetFileName(path));
            }
            else
            {
                return null;
            }
        }

        #region supplier
        [HttpGet]
        public ActionResult QLTIndex()
        {
            string SUserId = Session["UserID"].ToString();
            string RoleID = Session["RoleID"].ToString();

            string PONumbr = "";
            var result = _PODTrBAL.FilterPONoListTRDTO(PONumbr, SUserId, RoleID);

            return View(result);
        }

        [HttpGet]
        public ActionResult QLTAssignIndex()
        {
            ViewBag.EngList = _dropDownCollection.EngineerList();
            string SUserId = Session["UserID"].ToString();
            string RoleID = Session["RoleID"].ToString();

            string PONumbr = "";
            var result = _PODTrBAL.FilterPONoListTRDTO(PONumbr, SUserId, RoleID);

            return View(result);
        }

        [HttpGet]
        public ActionResult QLTInspBulk()
        {
            ViewBag.SupList = _dropDownCollection.SupplierList();
            ViewBag.EngList = _dropDownCollection.EngineerList();

            string SUserId = Session["UserID"].ToString();
            string RoleID = Session["RoleID"].ToString();

            string PONumbr = "";
            var result = _PODTrBAL.FilterPONoListTRDTO(PONumbr, SUserId, RoleID); 
            return View(result);
        }
        [HttpGet]
        public ActionResult QLTCreate()
        {
            List<QLT_PODetailsTrs> qlt_podetailstrs = new List<QLT_PODetailsTrs>();
            QLT_PODetailsTrs qualitydetails = new QLT_PODetailsTrs();
            return View(qlt_podetailstrs);
        }
        //[HttpPost]
        //public ActionResult QLTCreate(QLT_PODetailsTr PMaster, HttpPostedFileBase FileUpload)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var t = _PODTrBAL.SaveData(PMaster, Session["UserName"].ToString());
        //         var GetLine = _genericQLTPOTrRepository.Find(s => s.Id == PMaster.Id).FirstOrDefault();
        //        string folderPath = @"/DocOfPO/QLTDOC/";
        //        var POReportfle = HttpContext.Request.Files["FileUpload"];
        //        string serverPath = Path.Combine(Server.MapPath("/DocOfPO/QLTDOC/"));
        //        string DocPath = FileUploadUtility.FileUpload(POReportfle, POReportfle.FileName, folderPath, serverPath);

        //        if (POReportfle?.ContentLength > 0)
        //        {
        //            if (!string.IsNullOrEmpty(DocPath))
        //                PMaster.GMM_Drw_Numbr = DocPath;
        //        }
        //        string SpTRNumbr = _dropDownCollection.GenerateTrID();
        //        PMaster.CTNumbr = SpTRNumbr;
        //        PMaster.CreatedBy = Session["UserID"].ToString();
        //        PMaster.SuppOfferDate = DateTime.Now.Date;
        //        PMaster.TrType = 2;
        //        // PMaster.Line_Number = GetLine.Line_Number;
        //        PMaster.GMM_Drw_Numbr = DocPath;
        //        _genericQLTPOTrRepository.Insert(PMaster);
        //        _genericQLTPOTrRepository.Save();
        //        this.AddNotification("Offer Created Successfully!!", "Success");
        //        return RedirectToAction("QLTIndex");
        //        //if (FileUpload.ContentLength < 20 * 1024 * 1024)
        //        //{
        //        //    var t = _PODTrBAL.SaveData(PMaster, Session["UserName"].ToString());
        //        //   // var GetLine = _genericQLTPOTrRepository.Find(s => s.Id == PMaster.Id).FirstOrDefault();
        //        //    string folderPath = @"/DocOfPO/QLTDOC/";
        //        //    var POReportfle = HttpContext.Request.Files["FileUpload"];
        //        //    string serverPath = Path.Combine(Server.MapPath("/DocOfPO/QLTDOC/"));
        //        //    string DocPath = FileUploadUtility.FileUpload(POReportfle, POReportfle.FileName, folderPath, serverPath);

        //        //    if (POReportfle?.ContentLength > 0)
        //        //    {
        //        //        if (!string.IsNullOrEmpty(DocPath))
        //        //            PMaster.GMM_Drw_Numbr = DocPath;
        //        //    }
        //        //    string SpTRNumbr = _dropDownCollection.GenerateTrID();
        //        //    PMaster.CTNumbr = SpTRNumbr;
        //        //    PMaster.CreatedBy = Session["UserID"].ToString();
        //        //    PMaster.SuppOfferDate = DateTime.Now.Date;
        //        //    PMaster.TrType = 2;
        //        //   // PMaster.Line_Number = GetLine.Line_Number;
        //        //    PMaster.GMM_Drw_Numbr = DocPath;
        //        //    _genericQLTPOTrRepository.Insert(PMaster);
        //        //    _genericQLTPOTrRepository.Save();
        //        //    this.AddNotification("Offer Created Successfully!!", "Success");
        //        //    return RedirectToAction("QLTIndex");
        //        //}
        //        //else
        //        //{
        //        //    this.AddNotification("File Size should not be more than 1MB", "Error");
        //        //    return View(PMaster);
        //        //}
        //    }
        //    else
        //    {
        //        this.AddNotification("Please Fill Required Details!!", "Error");
        //        return View(PMaster);
        //    }
        //}
        public JsonResult uploadQLTFile()
        {
            // check if the user selected a file to upload
            if (Request.Files.Count > 0)
            {
                try
                {
                    HttpFileCollectionBase files = Request.Files;

                    HttpPostedFileBase file = files[0];
                    string fileName = file.FileName;

                    // create the uploads folder if it doesn't exist
                    Directory.CreateDirectory(Server.MapPath("~/DocOfPO/QLTDOC/"));
                    string path = Path.Combine(Server.MapPath("~/DocOfPO/QLTDOC/"), fileName);

                    // save the file
                    file.SaveAs(path);
                    return Json("Inspection Added successfully");
                }

                catch (Exception e)
                {
                    return Json("error" + e.Message);
                }
            }

            return Json("no files were selected !");
        }

        //bulk submit from supplier
        //public JsonResult BulkSubmit(List<SUP_CORE.DTO.QLT_PODTO> qltpodetailstrs)
        //{
        //    foreach (SUP_CORE.DTO.QLT_PODTO qltdetails in qltpodetailstrs)
        //    { 
        //        var GetLine = _genericQLTPOTrRepository.Find(s => s.CTNumbr == qltdetails.CTNumbr).FirstOrDefault();


        //    }
        //    return Json(qltpodetailstrs.Count);
        //}

       //From QC manager
        public ActionResult BulkAssign(string[] SelectedIDs)
        {
            //if (SelectedIDs != null && SelectedIDs.Length >= 4) // Ensure that the array has at least 4 elements
            //{
            //    for (int index = 0; index < SelectedIDs.Length; index += 4) // Step through 4 elements at a time
            //    {
            //        // Fetch the IDs and data per group
            //        string IdString = SelectedIDs[index];
            //        string QLTRemarks = SelectedIDs[index + 1];
            //        int EngId;
            //        if (!int.TryParse(SelectedIDs[index + 2], out EngId)) // Ensure EngId is parsed correctly
            //        {
            //            continue; // Skip iteration if EngId parsing fails
            //        }
            //        string InspPLDate = SelectedIDs[index + 3];
            //        DateTime InspPlDate;

            //        if (!DateTime.TryParseExact(InspPLDate, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out InspPlDate))
            //        {
            //            continue; // Skip iteration if date parsing fails
            //        }

            //        // Parse the main ID from IdString
            //        List<int> srpIdNumbers = new List<int>(Array.ConvertAll(IdString.Split(','), int.Parse));
            //        int ServiceRptId = srpIdNumbers.FirstOrDefault();

            //        // Fetch the main data using the parsed ServiceRptId
            //        var data = _genericQLTPOTrRepository
            //            .Find(s => s.Id == ServiceRptId && s.TrType == 2 && s.IsDelete == false)
            //            .FirstOrDefault();

            //        // Fetch the engineering line using EngId
            //        var GetEngLine = _genericEngRepository.Find(s => s.Id == EngId).FirstOrDefault();

            //        // Perform further operations with 'data' and 'GetEngLine'
            //    }

            //    return Json(new { msg = "Assigned Successfully!!" });
            //}
            //return null;






            if (SelectedIDs != null)
            { 
                string QLTRemarks = SelectedIDs[1];
                int EngId = int.Parse(SelectedIDs[2]);
                string InspPLDate = SelectedIDs[3];
                InspPlannedDate = InspPLDate;
                DateTime InspPlDate = DateTime.ParseExact(InspPLDate, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                List<string> selectedAtIntervals = new List<string>();
                for (int i = 0; i < SelectedIDs.Length; i += 4)
                {
                    selectedAtIntervals.Add(SelectedIDs[i]); // Add the current element to the list
                }
                foreach (var Id in selectedAtIntervals)
                {
                     
                        List<int> srpIdNumbers = new List<int>(Array.ConvertAll(Id.Split(','), int.Parse));
                        var ServiceRptId = srpIdNumbers.FirstOrDefault();
                        var data = _genericQLTPOTrRepository.Find(s => s.Id == ServiceRptId && s.TrType == 2 && s.IsDelete == false).FirstOrDefault();
                        var GetEngLine = _genericEngRepository.Find(s => s.Id == EngId).FirstOrDefault();
                        var ActionTaken = "";
                        SPRemarks = data.Supp_Remarks;
                        QCRemarks = QLTRemarks;
                        Unit = data.Unit.ToString();

                        /////mail data
                        order_number = data.Order_Number;
                        line_number = data.Line_Number;
                        ctNumbr = data.CTNumbr;
                        SupMail = Getmails(ctNumbr, SUser);
                        BuyerMail = Getmails(ctNumbr, BUser);
                        QLTMail = Getmails(ctNumbr, QUser);
                        qtyOffer = data.Qty_Offered.ToString();
                        createdate = data.CreatedDate.ToString();
                    //// end mail data///////////////

                    data.EngId = EngId;
                    data.InspectionW = false;
                    data.QLT_Remarks = QLTRemarks;
                    data.QAssignedDate = DateTime.Now;
                    data.InspPlannedDate = InspPlDate;

                    data.Status = "Assigned";
                    ActionTaken = "Inspection call assigned";

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                        data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "assigned to QC Engineer - " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                        data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, Unit);

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                        data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "assigned to QC Engineer - " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                        data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, Unit);

                    EmailService.Mail_QCE_AssignProposal(ctNumbr, GetEngLine.EmailId, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                        data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "assigned to you.", data.Supplier_ID, data.BP_Name,
                        data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, Unit);

                    UpdateMail(ctNumbr, GetEngLine.EmailId);

                    data.ModifiedDate = DateTime.Now;
                    data.ModifiedBy = Session["UserID"].ToString();
                    _genericQLTPOTrRepository.Update(data);
                    _genericQLTPOTrRepository.Save();

                    //save transaction 
                    var QLTid = data.Id;
                    var UID = int.Parse(Session["ID"].ToString());
                    var QLTInspID = int.Parse(data.CTNumbr);
                    var AQTY = 0;
                    var RQTY = 0;
                    var RWQTY = 0;
                    AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, ""); 
                }
                return Json(new { msg = "Assigned Successfully!!" });
            }
            return null;
        }

        public ActionResult BulkWaiver(string[] SelectedIDs)
        {
            if (SelectedIDs != null)
            {
                int i = 0;
                string QLTRemarks = SelectedIDs[1];
                foreach (string Id in SelectedIDs)
                {
                    if (Int32.TryParse(Id, out i))
                    {
                        if (i > 10)//giving bug returned engineer id also so static value set
                        {
                            List<int> srpIdNumbers = new List<int>(Array.ConvertAll(Id.Split(','), int.Parse));
                            var ServiceRptId = srpIdNumbers.FirstOrDefault();
                            var data = _genericQLTPOTrRepository.Find(s => s.Id == ServiceRptId && s.IsDelete == false).FirstOrDefault();

                            var ActionTaken = "";
                            SPRemarks = data.Supp_Remarks;
                            QCRemarks = QLTRemarks;
                            Unit = data.Unit.ToString();

                            /////mail data
                            order_number = data.Order_Number;
                            line_number = data.Line_Number;
                            ctNumbr = data.CTNumbr;
                            //SetAllmails(ctNumbr, order_number, line_number);
                            SupMail = Getmails(ctNumbr, SUser);
                            BuyerMail = Getmails(ctNumbr, BUser);
                            QLTMail = Getmails(ctNumbr, QUser);
                            qtyOffer = data.Qty_Offered.ToString();
                            createdate = data.CreatedDate.ToString();
                            //// end mail data/////////////// 


                            data.InspectionW = true;
                            data.QLT_Remarks = QLTRemarks;
                            data.QAssignedDate = DateTime.Now;

                            data.Status = "Waiver";
                            ActionTaken = "Inspection call waiver by QC Manager";

                            EmailService.Mail_QCW_S_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                               data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "waiver by QC Manager.", data.Supplier_ID, data.BP_Name,
                               data.Line_Number, data.Sales_Order, "", SPRemarks, QCRemarks, Unit);

                            EmailService.Mail_QCW_S_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                                data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "waiver by QC Manager.", data.Supplier_ID, data.BP_Name,
                                data.Line_Number, data.Sales_Order, "", SPRemarks, QCRemarks, Unit);

                            data.ModifiedDate = DateTime.Now;
                            data.ModifiedBy = Session["UserID"].ToString();

                            // 3-11-2025  when Waiver by QC head
                            if (Session["RoleID"].ToString() == "6")
                            {
                                var currDateTime = DateTime.Now;
                                data.QAssignedDate = currDateTime;
                                data.InspPlannedDate = currDateTime;
                                data.EngAttendedDate = currDateTime;
                                data.QcHeadId = Convert.ToInt32(Session["ID"]);
                            }

                            _genericQLTPOTrRepository.Update(data);
                            _genericQLTPOTrRepository.Save();

                            //save transaction 
                            var QLTid = data.Id;
                            var UID = int.Parse(Session["ID"].ToString());
                             var QLTInspID = int.Parse(data.CTNumbr);
                            var AQTY = 0;
                            var RQTY = 0;
                            var RWQTY = 0;
                            AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");
                        }
                    }
                }
                return Json(new { msg = "Waiver Success!!" });
            }
            return null;
        }
        //end from qc//

       //from supplier
        public ActionResult BulkSubmit(string[] SelectedIDs)
        {
            if (SelectedIDs != null)
            {
                int i = 0;
                foreach (string Id in SelectedIDs)
                {
                    if (Int32.TryParse(Id, out i))
                    {
                        List<int> srpIdNumbers = new List<int>(Array.ConvertAll(Id.Split(','), int.Parse));
                        var ServiceRptId = srpIdNumbers.FirstOrDefault();
                        //var GetLine = _genericQLTPOTrRepository.Find(s => s.Id == ServiceRptId).FirstOrDefault();

                        var data = _genericQLTPOTrRepository.Find(s => s.Id == ServiceRptId && s.IsDelete == false).FirstOrDefault();
                        var ActionTaken = "Inspection call submitted";

                        /////mail data
                        order_number = data.Order_Number;
                        line_number = data.Line_Number;
                        ctNumbr = data.CTNumbr;
                        //SetAllmails(ctNumbr, order_number, line_number);
                        SupMail = Getmails(ctNumbr, SUser);
                        BuyerMail = Getmails(ctNumbr, BUser);
                        QLTMail = Getmails(ctNumbr, QUser);
                        qtyOffer = data.Qty_Offered.ToString();
                        createdate = data.CreatedDate.ToString();
                        SPRemarks = data.Supp_Remarks;
                        Unit = data.Unit.ToString();
                        if (data.Status != "Rework")
                        { data.SuppOfferDate = DateTime.Now; }
                        if (data.Status == "Rework")
                        {
                            data.Status = "Assigned";
                            ActionTaken = ActionTaken + " with rework";

                            //supplier mail
                            EmailService.Mail_CreateProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                                data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "rework.", data.Supplier_ID, data.BP_Name,
                                   data.Line_Number, data.Sales_Order, Unit);
                            //buyer mail
                            EmailService.Mail_CommonCreateProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                              data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "submitted with rework.", data.Supplier_ID, data.BP_Name,
                                   data.Line_Number, data.Sales_Order, SPRemarks, Unit);
                            //quality manager mail
                            EmailService.Mail_CommonCreateProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                                    data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "submitted with rework.", data.Supplier_ID, data.BP_Name,
                                   data.Line_Number, data.Sales_Order, SPRemarks, Unit);
                        }
                        else
                        {
                            data.Status = "Submitted";
                            EmailService.Mail_CreateProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                                data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "created successfully.", data.Supplier_ID, data.BP_Name,
                                   data.Line_Number, data.Sales_Order, Unit);

                            EmailService.Mail_CommonCreateProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                                data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "submitted successfully.", data.Supplier_ID, data.BP_Name,
                                   data.Line_Number, data.Sales_Order, SPRemarks, Unit);

                            EmailService.Mail_CommonCreateProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                                data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "submitted successfully.", data.Supplier_ID, data.BP_Name,
                                   data.Line_Number, data.Sales_Order, SPRemarks, Unit);

                        } 
                        data.ModifiedBy = Session["UserName"].ToString();
                        data.ModifiedDate = DateTime.Now;
                        _genericQLTPOTrRepository.Update(data);
                        _genericQLTPOTrRepository.Save();

                        //save transaction 
                        var QLTid = data.Id;
                        var UID = int.Parse(Session["ID"].ToString());
                         var QLTInspID = int.Parse(data.CTNumbr);
                        var AQTY = 0;
                        var RQTY = 0;
                        var RWQTY = 0;
                        AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");

                    }
                }
                return Json(new { msg = "Submitted Successfully!!" });
            }
            return null;
        }

        public ActionResult BulkDelete(string[] SelectedIDs)
        {
            if (SelectedIDs != null)
            {
                int i = 0;
                foreach (string Id in SelectedIDs)
                {
                    if (Int32.TryParse(Id, out i))
                    {
                        List<int> srpIdNumbers = new List<int>(Array.ConvertAll(Id.Split(','), int.Parse));
                        var ServiceRptId = srpIdNumbers.FirstOrDefault();
                        var data = _genericQLTPOTrRepository.Find(s => s.Id == ServiceRptId && s.IsDelete == false).FirstOrDefault();
                        data.IsDelete = true;
                        data.ModifiedBy = Session["UserName"].ToString();
                        data.ModifiedDate = DateTime.Now;
                        _genericQLTPOTrRepository.Update(data);
                        _genericQLTPOTrRepository.Save();

                        //update trtype 1 data of LN list
                        int lnid = int.Parse(data.RID);
                        var LNdata = _genericQLTPOTrRepository.Find(s => s.Id == lnid && s.IsDelete == false).FirstOrDefault();
                        var actualQty = decimal.Parse(LNdata.Pending_Quantity);
                        var dectoint = decimal.Parse(data.Qty_Offered.ToString().Split(',')[0]);
                        var dNew = actualQty + dectoint;
                        LNdata.Pending_Quantity = dNew.ToString();
                        LNdata.ModifiedDate = DateTime.Now;
                        LNdata.ModifiedBy = Session["UserID"].ToString();
                        _genericQLTPOTrRepository.Update(LNdata);
                        _genericQLTPOTrRepository.Save();

                        //save transaction 
                        var QLTid = data.Id;
                        var UID = int.Parse(Session["ID"].ToString());
                         var QLTInspID = int.Parse(data.CTNumbr);
                        var ActionTaken = "Inspection call deleted";
                        var AQTY = 0;
                        var RQTY = 0;
                        var RWQTY = 0;
                        AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");

                    }
                }
                return Json(new { msg = "Deleted Successfully!!" });
            }
            return null;
        }

        //from supplier

        //post method of create inspection call
        public JsonResult InsertQLT(List<QLT_PODetailsTrs> qltpodetailstrs)
        {
            if (qltpodetailstrs!=null)
            {
                foreach (QLT_PODetailsTrs qltdetails in qltpodetailstrs)
                {

                    var GetLine = _genericQLTPOTrRepository.Find(s => s.Id == qltdetails.Id).FirstOrDefault();
                    var filename = qltdetails.GMM_Drw_Numbr.Substring(12);
                    string folderPath = @"/DocOfPO/QLTDOC/" + filename;
                    string SpTRNumbr = _dropDownCollection.GenerateTrID();
                    qltdetails.CTNumbr = SpTRNumbr;
                    qltdetails.CreatedBy = Session["UserID"].ToString();
                    order_number = GetLine.Order_Number;
                    line_number = GetLine.Line_Number;

                    //qltdetails.SuppOfferDate = DateTime.Now.Date;
                    qltdetails.TrType = 2;
                    qltdetails.RID = GetLine.Id.ToString();
                    qltdetails.Sequence = GetLine.Sequence;
                    qltdetails.GMM_Drw_Numbr = folderPath;
                    qltdetails.Status = "Created";
                    qltdetails.Ordered_Quantity = GetLine.Ordered_Quantity;
                    qltdetails.Unit = GetLine.Unit;
                    qltdetails.Warehouse = GetLine.Warehouse;
                    qltdetails.Buyer = GetLine.Buyer;
                    qltdetails.Supplier_ID = GetLine.Supplier_ID;
                    qltdetails.Sales_Order = GetLine.Sales_Order;
                    qltdetails.BP_Name = GetLine.BP_Name;
                    qltdetails.GMM_Drw_Rev = GetLine.GMM_Drw_Rev;
                    qltdetails.Revision_Number = "0";
                    //var t = _PODTrBAL.SaveData(qltdetails, Session["UserName"].ToString());


                    //save transaction 
                    var QLTid = qltdetails.Id;
                    var UID = int.Parse(Session["ID"].ToString());
                    var QLTInspID = int.Parse(SpTRNumbr);
                    var ActionTaken = "Inspection call created";
                    var AQTY = 0;
                    var RQTY = 0;
                    var rwqty = qltdetails.Qty_Offered.ToString();
                    decimal RWQTY = decimal.Parse(rwqty);
                    AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");


                    //update pending qty of LN Data 
                    var pq = Decimal.Parse(GetLine.Pending_Quantity);
                    var oq = qltdetails.Qty_Offered;
                    var NewPQ = pq - oq;
                    GetLine.Pending_Quantity = NewPQ.ToString();
                    GetLine.ModifiedDate = DateTime.Now;
                    GetLine.ModifiedBy = Session["UserName"].ToString();
                    _genericQLTPOTrRepository.Update(GetLine);
                    _genericQLTPOTrRepository.Save();

                    qltdetails.Pending_Quantity = NewPQ.ToString();
                    _PODTrBAL.SaveData(qltdetails, Session["UserName"].ToString());
                    SetAllmails(SpTRNumbr, order_number, line_number);
                }
                return Json(qltpodetailstrs.Count);
            }
            else
            {
                return null;
            }
            
        }

        public JsonResult BulkInspUpdate(List<QLT_PODetailsTrs> qltpodetailstrs)
        {
            foreach (QLT_PODetailsTrs qltdetails in qltpodetailstrs)
            {
                var ActionTaken = "";
                var GetLine = _genericQLTPOTrRepository.Find(s => s.Id == qltdetails.Id).FirstOrDefault();
                var GetEngLine = _genericEngRepository.Find(s => s.Id == qltdetails.EngId).FirstOrDefault();

                /////mail data
                order_number = GetLine.Order_Number;
                line_number = GetLine.Line_Number;
                ctNumbr = GetLine.CTNumbr;
                //SetAllmails(ctNumbr, order_number, line_number);

                SupMail = Getmails(ctNumbr, SUser);
                BuyerMail = Getmails(ctNumbr, BUser);
                QLTMail = Getmails(ctNumbr, QUser);
                qtyOffer = GetLine.Qty_Offered.ToString();
                createdate = GetLine.CreatedDate.ToString();
                InspPlannedDate = GetLine.InspPlannedDate.ToString();

                SPRemarks = GetLine.Supp_Remarks;
                QCRemarks = qltdetails.QLT_Remarks;
                Unit = GetLine.Unit.ToString();
                /////////////// end mail data///////////////

                GetLine.InspectionW = qltdetails.InspectionW;
                GetLine.EngId = qltdetails.EngId;
                GetLine.QLT_Remarks = qltdetails.QLT_Remarks;
                GetLine.InspPlannedDate = qltdetails.InspPlannedDate;


                if (qltdetails.InspectionW == true)
                {
                    GetLine.Status = "Waiver";
                    ActionTaken = "Inspection call waiver by QC Manager";

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, SupMail, GetLine.BP_Name, GetLine.Order_Number, GetLine.Item, GetLine.Description, GetLine.Drawing_Number,
                        GetLine.Revision_Number, GetLine.Buyer, GetLine.Warehouse, qtyOffer, createdate, "waiver by QC Manager.", GetLine.Supplier_ID, GetLine.BP_Name,
                        GetLine.Line_Number, GetLine.Sales_Order, "",SPRemarks,QCRemarks,Unit);

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, BuyerMail, GetLine.Buyer, GetLine.Order_Number, GetLine.Item, GetLine.Description, GetLine.Drawing_Number,
                        GetLine.Revision_Number, GetLine.Buyer, GetLine.Warehouse, qtyOffer, createdate, "waiver by QC Manager.", GetLine.Supplier_ID, GetLine.BP_Name,
                        GetLine.Line_Number, GetLine.Sales_Order, "", SPRemarks, QCRemarks, Unit);
                }
                else if ((qltdetails.InspectionW == false || qltdetails.InspectionW == null) && qltdetails.EngId != null)
                {
                    GetLine.Status = "Assigned";
                    ActionTaken = "Inspection call assigned";

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, SupMail, GetLine.BP_Name, GetLine.Order_Number, GetLine.Item, GetLine.Description, GetLine.Drawing_Number,
                       GetLine.Revision_Number, GetLine.Buyer, GetLine.Warehouse, qtyOffer, createdate, "assigned to QC Engineer - " + GetEngLine.Name, GetLine.Supplier_ID, GetLine.BP_Name,
                       GetLine.Line_Number, GetLine.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, Unit);

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, BuyerMail, GetLine.Buyer, GetLine.Order_Number, GetLine.Item, GetLine.Description, GetLine.Drawing_Number,
                        GetLine.Revision_Number, GetLine.Buyer, GetLine.Warehouse, qtyOffer, createdate, "assigned to QC Engineer - " + GetEngLine.Name, GetLine.Supplier_ID, GetLine.BP_Name,
                        GetLine.Line_Number, GetLine.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, Unit);

                    EmailService.Mail_QCE_AssignProposal(ctNumbr, GetEngLine.EmailId, GetEngLine.Name, GetLine.Order_Number, GetLine.Item, GetLine.Description, GetLine.Drawing_Number,
                       GetLine.Revision_Number, GetLine.Buyer, GetLine.Warehouse, qtyOffer, createdate, "assigned to you.", GetLine.Supplier_ID, GetLine.BP_Name,
                       GetLine.Line_Number, GetLine.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, Unit);


                    UpdateMail(ctNumbr, GetEngLine.EmailId);

                }

                GetLine.ModifiedDate = DateTime.Now;
                GetLine.ModifiedBy = Session["UserID"].ToString();
                _genericQLTPOTrRepository.Update(GetLine);
                _genericQLTPOTrRepository.Save();



                //save transaction 
                var QLTid = GetLine.Id;
                var UID = int.Parse(Session["ID"].ToString());
                 var QLTInspID = int.Parse(ctNumbr);
                var AQTY = 0;
                var RQTY = 0;
                var RWQTY = 0;
                AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");

            }
            return Json(qltpodetailstrs.Count);
        }

        public void AddTransaction(int uid, int qltID, string actionTaken, decimal aQty, decimal rQty, decimal rwQty, string RejID)
        {
            if (RejID == null)
            { RejID = "0"; }
            try
            {
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
                SqlDataAdapter adp = new SqlDataAdapter("SP_AddTransaction", con);
                adp.SelectCommand.CommandType = CommandType.StoredProcedure;
                adp.SelectCommand.Parameters.AddWithValue("@UID", uid);
                adp.SelectCommand.Parameters.AddWithValue("@QLTInspID", qltID);
                adp.SelectCommand.Parameters.AddWithValue("@ActionTaken", actionTaken);
                adp.SelectCommand.Parameters.AddWithValue("@AQTY", aQty);
                adp.SelectCommand.Parameters.AddWithValue("@RQTY", rQty);
                adp.SelectCommand.Parameters.AddWithValue("@RWQTY", rwQty);
                adp.SelectCommand.Parameters.AddWithValue("@RejID", RejID);
                DataTable dt = new DataTable();
                adp.Fill(dt);
            }
            catch (Exception ex)
            {

            }
        }

        [HttpGet]
        public ActionResult QLTOffrEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var PMaster = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (PMaster == null)
            {
                return HttpNotFound();
            }
            return View(PMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult QLTOffrEdit(QLT_PODetailsTrs PMaster, int id)
        {
            if (ModelState.IsValid)
            {
                if (HttpContext.Request.Files["Proof1"].ContentLength > 0)
                {
                    string folderPath = @"/DocOfPO/QLTDOC/";
                    var POReportfle = HttpContext.Request.Files["Proof1"];
                    string serverPath = Path.Combine(Server.MapPath("/DocOfPO/QLTDOC/"));
                    string photoPath = FileUploadUtility.FileUpload(POReportfle, POReportfle.FileName, folderPath, serverPath);

                    if (POReportfle?.ContentLength > 0)
                    {
                        if (!string.IsNullOrEmpty(photoPath))
                            PMaster.GMM_Drw_Numbr = photoPath;
                    }
                    var data = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                    var dummyOQTY = data.Qty_Offered;
                    int? LNID = int.Parse(data.RID);
                    data.GMM_Drw_Numbr = photoPath;
                    data.Drawing_Number = PMaster.Drawing_Number;
                    data.Qty_Offered = PMaster.Qty_Offered;
                    var OQTY = PMaster.Qty_Offered;
                    data.Supp_Remarks = PMaster.Supp_Remarks;
                    data.ModifiedDate = DateTime.Now;
                    data.ModifiedBy = Session["UserID"].ToString();
                    _genericQLTPOTrRepository.Update(data);
                    _genericQLTPOTrRepository.Save();

                    //save transaction 
                    var QLTid = PMaster.Id;
                    var UID = int.Parse(Session["ID"].ToString());
                     var QLTInspID = int.Parse(data.CTNumbr);
                    var ActionTaken = "Inspection call edited with attachment";
                    var AQTY = 0;
                    var RQTY = 0;
                    //var rwqty = PMaster.Qty_Offered.ToString();
                    //int RWQTY = Int32.Parse(rwqty);
                    decimal value2 = PMaster.Qty_Offered ?? 0;
                    int RWQTY = (int)Math.Round(value2, 0);
                    AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");

                    //update trtype 1 data of LN list
                    var LNdata = _genericQLTPOTrRepository.Find(s => s.Id == LNID && s.IsDelete == false).FirstOrDefault();
                    decimal? PQty = decimal.Parse(LNdata.Pending_Quantity);
                    decimal? NPQty = 0;
                    if (OQTY < dummyOQTY)
                    {
                        var dNew = dummyOQTY - OQTY;
                        NPQty = PQty + dNew;
                        LNdata.Pending_Quantity = NPQty.ToString();
                        LNdata.ModifiedDate = DateTime.Now;
                        LNdata.ModifiedBy = Session["UserID"].ToString();
                        _genericQLTPOTrRepository.Update(LNdata);
                        _genericQLTPOTrRepository.Save();
                    }
                    else if (OQTY > dummyOQTY)
                    {
                        var dNew = OQTY - dummyOQTY;
                        NPQty = PQty - dNew;
                        LNdata.Pending_Quantity = NPQty.ToString();
                        LNdata.ModifiedDate = DateTime.Now;
                        LNdata.ModifiedBy = Session["UserID"].ToString();
                        _genericQLTPOTrRepository.Update(LNdata);
                        _genericQLTPOTrRepository.Save();
                    }

                    this.AddNotification("Record Updated Successfully!!", "Info");
                    return RedirectToAction("QLTIndex");
                }
                else
                {
                    var data = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                    var dummyOQTY = data.Qty_Offered;
                    int? LNID = int.Parse(data.RID);
                    data.Drawing_Number = PMaster.Drawing_Number;
                    data.Qty_Offered = PMaster.Qty_Offered;
                    var OQTY = PMaster.Qty_Offered;
                    data.Supp_Remarks = PMaster.Supp_Remarks;
                    data.ModifiedDate = DateTime.Now;
                    data.ModifiedBy = Session["UserID"].ToString();
                    _genericQLTPOTrRepository.Update(data);
                    _genericQLTPOTrRepository.Save();

                    //save transaction 
                    var QLTid = PMaster.Id;
                    var UID = int.Parse(Session["ID"].ToString());
                     var QLTInspID = int.Parse(data.CTNumbr);
                    var ActionTaken = "Inspection call edited";
                    var AQTY = 0;
                    var RQTY = 0;
                    //var rwqty = PMaster.Qty_Offered.ToString();
                    //int RWQTY = Int32.Parse(rwqty); 
                    decimal value2 = PMaster.Qty_Offered ?? 0;
                    int RWQTY = (int)Math.Round(value2, 0);
                    AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");

                    //update trtype 1 data of LN
                    var LNdata = _genericQLTPOTrRepository.Find(s => s.Id == LNID && s.IsDelete == false).FirstOrDefault();
                    decimal? PQty = decimal.Parse(LNdata.Pending_Quantity);
                    decimal? NPQty = 0;
                    if (OQTY < dummyOQTY)
                    {
                        var dNew = dummyOQTY - OQTY;
                        NPQty = PQty + dNew;
                        LNdata.Pending_Quantity = NPQty.ToString();
                        LNdata.ModifiedDate = DateTime.Now;
                        LNdata.ModifiedBy = Session["UserID"].ToString();
                        _genericQLTPOTrRepository.Update(LNdata);
                        _genericQLTPOTrRepository.Save();
                    }
                    else if (OQTY > dummyOQTY)
                    {
                        var dNew = OQTY - dummyOQTY;
                        NPQty = PQty - dNew;
                        LNdata.Pending_Quantity = NPQty.ToString();
                        LNdata.ModifiedDate = DateTime.Now;
                        LNdata.ModifiedBy = Session["UserID"].ToString();
                        _genericQLTPOTrRepository.Update(LNdata);
                        _genericQLTPOTrRepository.Save();
                    }
                    this.AddNotification("Record Updated Successfully!!", "Info");
                    return RedirectToAction("QLTIndex");
                }
            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
                return View(PMaster);
            }
        }

        ///QLTOffrConfirm/Submit
        [HttpGet]
        public ActionResult QLTOffrSubmit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var PTMaster = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();

            if (PTMaster == null)
            {
                return HttpNotFound();
            }
            return View(PTMaster);
        }


        [HttpPost, ActionName("QLTOffrSubmit")]
        [ValidateAntiForgeryToken]
        public ActionResult QLTOffrSubmitConfirmed(int id)
        {
            var data = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            var ActionTaken = "Inspection call submitted";

            /////mail data
            order_number = data.Order_Number;
            line_number = data.Line_Number;
            ctNumbr = data.CTNumbr;
            //SetAllmails(ctNumbr, order_number, line_number);
            SupMail = Getmails(ctNumbr, SUser);
            BuyerMail = Getmails(ctNumbr, BUser);
            QLTMail = Getmails(ctNumbr, QUser);
            qtyOffer = data.Qty_Offered.ToString();
            createdate = data.CreatedDate.ToString();
            SPRemarks = data.Supp_Remarks; 
            Unit = data.Unit.ToString();
            if (data.Status != "Rework")
            {
                data.SuppOfferDate = DateTime.Now;
            }
            if (data.Status == "Rework")
            {
                data.Status = "Assigned";
                ActionTaken = ActionTaken + " with rework";

                //supplier mail
                EmailService.Mail_CreateProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                    data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "rework.", data.Supplier_ID, data.BP_Name,
                       data.Line_Number, data.Sales_Order,Unit);
                //buyer mail
                EmailService.Mail_CommonCreateProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                  data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "submitted with rework.", data.Supplier_ID, data.BP_Name,
                       data.Line_Number, data.Sales_Order, SPRemarks, Unit);
                //quality manager mail
                EmailService.Mail_CommonCreateProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                        data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "submitted with rework.", data.Supplier_ID, data.BP_Name,
                       data.Line_Number, data.Sales_Order, SPRemarks, Unit);
            }
            else
            {
                data.Status = "Submitted";
                EmailService.Mail_CreateProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                    data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "created successfully.", data.Supplier_ID, data.BP_Name,
                       data.Line_Number, data.Sales_Order, Unit);

                EmailService.Mail_CommonCreateProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                    data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "submitted successfully.", data.Supplier_ID, data.BP_Name,
                       data.Line_Number, data.Sales_Order, SPRemarks, Unit);

                EmailService.Mail_CommonCreateProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                    data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "submitted successfully.", data.Supplier_ID, data.BP_Name,
                       data.Line_Number, data.Sales_Order, SPRemarks, Unit);

            }
            
            data.ModifiedBy = Session["UserName"].ToString();
            data.ModifiedDate = DateTime.Now;
            _genericQLTPOTrRepository.Update(data);
            _genericQLTPOTrRepository.Save();

            //save transaction 
            var QLTid = data.Id;
            var UID = int.Parse(Session["ID"].ToString());
             var QLTInspID = int.Parse(data.CTNumbr);
            var AQTY = 0;
            var RQTY = 0;
            var RWQTY = 0;
            AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");

            this.AddNotification("Inspection Call Submited Successfully!!", "Success");
            return RedirectToAction("QLTIndex");
        }

        ////// end offer submit

        [HttpGet]
        public ActionResult QLTOffrDelete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var PTMaster = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (PTMaster == null)
            {
                return HttpNotFound();
            }
            return View(PTMaster);
        }

        // GET: /Delete/5
        [HttpPost, ActionName("QLTOffrDelete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var data = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            data.IsDelete = true;
            data.ModifiedBy = Session["UserName"].ToString();
            data.ModifiedDate = DateTime.Now;
            _genericQLTPOTrRepository.Update(data);
            _genericQLTPOTrRepository.Save();

            //update trtype 1 data of LN list
            int lnid = int.Parse(data.RID);
            var LNdata = _genericQLTPOTrRepository.Find(s => s.Id == lnid && s.IsDelete == false).FirstOrDefault();
            var actualQty = decimal.Parse(LNdata.Pending_Quantity);
            var dectoint = decimal.Parse(data.Qty_Offered.ToString().Split(',')[0]);
            var dNew = actualQty + dectoint;
            LNdata.Pending_Quantity = dNew.ToString();
            LNdata.ModifiedDate = DateTime.Now;
            LNdata.ModifiedBy = Session["UserID"].ToString();
            _genericQLTPOTrRepository.Update(LNdata);
            _genericQLTPOTrRepository.Save();

            //save transaction 
            var QLTid = data.Id;
            var UID = int.Parse(Session["ID"].ToString());
             var QLTInspID = int.Parse(data.CTNumbr);
            var ActionTaken = "Inspection call deleted";
            var AQTY = 0;
            var RQTY = 0;
            var RWQTY = 0;
            AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");

            this.AddNotification("Record Deleted Successfully!!", "Warning");
            return RedirectToAction("QLTIndex");
        }
        #endregion

        #region Purchase
        [HttpGet]
        public ActionResult QLTPurIndex()
        {
            string SUserId = Session["UserID"].ToString();
            string RoleID = Session["RoleID"].ToString();
            string PONumbr = "";
            var result = _PODTrBAL.FilterPONoListTRDTO(PONumbr, SUserId, RoleID);
            if (RoleID == "4" || RoleID == "34")
            {
                string PO = Session["PO"].ToString();
                result = _PODTrBAL.FilterQLTPOList(PO);
            } 

            return View(result);
        }
        [HttpGet]
        public ActionResult QLTPurEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var PMaster = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (PMaster == null)
            {
                return HttpNotFound();
            }
            return View(PMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult QLTPurEdit(QLT_PODetailsTrs PMaster, int id)
        {
            if (ModelState.IsValid)
            {
                var data = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                data.Purchase_Remarks = PMaster.Purchase_Remarks;
                data.Status = "Buyer-Approved";
                data.ModifiedDate = DateTime.Now;
                data.ModifiedBy = Session["UserID"].ToString();
                _genericQLTPOTrRepository.Update(data);
                _genericQLTPOTrRepository.Save();

                //save transaction 
                var QLTid = data.Id;
                var UID = int.Parse(Session["ID"].ToString());
                 var QLTInspID = int.Parse(data.CTNumbr);
                var ActionTaken = "Inspection call updated by purchaser";
                var AQTY = 0;
                var RQTY = 0;
                var RWQTY = 0;
                AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");

                this.AddNotification("Record Updated Successfully!!", "Info");
                return RedirectToAction("QLTPurIndex");
            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
                return View(PMaster);
            }
        }
        #endregion

        #region Quality
        [HttpGet]
        public ActionResult QLTInspIndex()
        {
            ViewBag.EngList = _dropDownCollection.EngineerList();
            string RoleID = Session["RoleID"].ToString();
            string PO = "";
            if (Session["PO"].ToString() != null)
            {
                PO = Session["PO"].ToString();
            }

            var GetData = _PODTrBAL.QLTiInspList();
            if (RoleID == "6")
            {
                GetData = _PODTrBAL.QLTiInspList(PO);
            }

            return View(GetData);
        }
        public PartialViewResult QLTFiltrDateWise(DateTime? min, DateTime? max)
        {
            if (min != null && max != null)
            {
                int? ENgId = Convert.ToInt32(Session["ENGId"].ToString());
                var GetData = _PODTrBAL.FilterDateWiseList(min, max, ENgId);
                return PartialView("_QLTOffrSumry", GetData);
            }
            return null;
        }
        [HttpGet]
        public ActionResult QLTInspEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var PMaster = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (PMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.EngList = _dropDownCollection.EngineerList();
            return View(PMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult QLTInspEdit(QLT_PODetailsTrs PMaster, int id)
        {
            

            ViewBag.EngList = _dropDownCollection.EngineerList();
            InspPlannedDate = PMaster.InspPlannedDate.ToString();
            if ((PMaster.InspectionW == false || PMaster.InspectionW == null) && InspPlannedDate == "")
            {
                this.AddNotification("Select inspection planned date", "Error");
                return View(PMaster);
            }
            else if (ModelState.IsValid)
            {
                var data = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                var GetEngLine = _genericEngRepository.Find(s => s.Id == PMaster.EngId).FirstOrDefault();
                var ActionTaken = "";
                SPRemarks = data.Supp_Remarks;
                QCRemarks = data.QLT_Remarks;
                Unit = data.Unit.ToString();

                /////mail data
                order_number = data.Order_Number;
                line_number = data.Line_Number;
                ctNumbr = data.CTNumbr;
                //SetAllmails(ctNumbr, order_number, line_number);
                SupMail = Getmails(ctNumbr, SUser);
                BuyerMail = Getmails(ctNumbr, BUser);
                QLTMail = Getmails(ctNumbr, QUser);
                qtyOffer = data.Qty_Offered.ToString();
                createdate = data.CreatedDate.ToString();
                
                //// end mail data///////////////

                data.EngId = PMaster.EngId;
                data.InspectionW = PMaster.InspectionW;
                data.QLT_Remarks = PMaster.QLT_Remarks;
                data.QAssignedDate = DateTime.Now;
                data.InspPlannedDate = PMaster.InspPlannedDate;
                if (PMaster.InspectionW == true)
                {
                    data.Status = "Waiver";
                    ActionTaken = "Inspection call waiver by QC Manager";

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                       data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "waiver by QC Manager.", data.Supplier_ID, data.BP_Name,
                       data.Line_Number, data.Sales_Order, "", SPRemarks, QCRemarks, Unit);

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                        data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "waiver by QC Manager.", data.Supplier_ID, data.BP_Name,
                        data.Line_Number, data.Sales_Order, "", SPRemarks, QCRemarks, Unit);
                }
                else if ((PMaster.InspectionW == false || PMaster.InspectionW == null) && PMaster.EngId != null)
                {
                    data.Status = "Assigned";
                    ActionTaken = "Inspection call assigned";

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                      data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "assigned to QC Engineer - " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                      data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, Unit);

                    EmailService.Mail_QCW_S_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                        data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "assigned to QC Engineer - " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                        data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, Unit);

                    EmailService.Mail_QCE_AssignProposal(ctNumbr, GetEngLine.EmailId, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                       data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "assigned to you.", data.Supplier_ID, data.BP_Name,
                       data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, Unit);

                    UpdateMail(ctNumbr, GetEngLine.EmailId);
                }
                data.ModifiedDate = DateTime.Now;
                data.ModifiedBy = Session["UserID"].ToString();
                _genericQLTPOTrRepository.Update(data);
                _genericQLTPOTrRepository.Save();

                //save transaction 
                var QLTid = data.Id;
                var UID = int.Parse(Session["ID"].ToString());
                 var QLTInspID = int.Parse(data.CTNumbr);
                var AQTY = 0;
                var RQTY = 0;
                var RWQTY = 0;
                AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, "");

                this.AddNotification("Record Updated Successfully!!", "Info");
                return RedirectToAction("QLTInspIndex");
            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
                return View(PMaster);
            }
        }
        #endregion

        public JsonResult AutoGetPONoList(string Prefix)
        {
            string SUserId = Session["UserID"].ToString();
            var GetPONoData = (from POList in _genericQLTPOTrRepository.GetAll(s => s.IsDelete == false && s.Supplier_ID == SUserId)
                               where POList.Order_Number.StartsWith(Prefix)
                               select new
                               {
                                   POList.Order_Number
                               }).Distinct();
            return Json(GetPONoData, JsonRequestBehavior.AllowGet);
        }
        public PartialViewResult GetPOTableData(string search_BName)
        {
            string SUserId = Session["UserID"].ToString();
            string RoleID = Session["RoleID"].ToString();
            var result = _PODTrBAL.FilterPONoListTRDTO(search_BName, SUserId, RoleID);
            return PartialView("_OpenPOSummry", result);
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
        public JsonResult GetSequenceList(string OrdNumber)
        {
            var dropDownList = _genericQLTPOTrRepository.Find(t => t.IsDelete == false && t.Order_Number == OrdNumber && t.TrType == 1).Select(x => new
            {
                Value = x.Sequence,
                Text = x.Sequence.ToString()
            }).Distinct().ToList();
            var result = new { data = dropDownList };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetLineNoList(string OrdNumber)
        {
            string SUserId = Session["UserID"].ToString();
            var dropDownList = _genericQLTPOTrRepository.Find(t => t.IsDelete == false && t.Order_Number == OrdNumber && t.TrType == 1 && t.Supplier_ID == SUserId).Select(x => new
            {
                Value = x.Id,
                Text = x.Line_Number.ToString()
            }).Distinct().ToList();
            var result = new { data = dropDownList };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLineNoBList(string OrdNumber)
        {
            var dropDownList = _genericQLTPOTrRepository.Find(t => t.IsDelete == false && t.Order_Number == OrdNumber && t.TrType == 2 && t.Status == "Submitted").Select(x => new
            {
                Value = x.Id,
                Text = x.Line_Number.ToString()
            }).Distinct().ToList();
            var result = new { data = dropDownList };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetOrderNoList(string SupplierID)
        {
            var dropDownList = _genericQLTPOTrRepository.Find(t => t.IsDelete == false && t.Supplier_ID == SupplierID && t.TrType == 2 && t.Status == "Submitted").Select(x => new
            {
                Value = x.Order_Number,
                Text = x.Order_Number.ToString()
            }).Distinct().ToList();
            var result = new { data = dropDownList };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetLineDetails(int? LineId)
        {
            var getDT = _genericQLTPOTrRepository.Find(t => t.Id == LineId).FirstOrDefault();
            var result = new { data1 = getDT.Item, data2 = getDT.Description, data3 = getDT.GMM_Drw_Numbr, data4 = getDT.Pending_Quantity, data5 = getDT.Revision_Number };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBLineDetails(int? LineId)
        {
            var getDT = _genericQLTPOTrRepository.Find(t => t.Id == LineId).FirstOrDefault();
            var result = new { data1 = getDT.Item, data2 = getDT.Description, data3 = getDT.Drawing_Number, data4 = getDT.Qty_Offered, data5 = getDT.Revision_Number, data6 = getDT.Supp_Remarks, data7 = getDT.Buyer, data8 = getDT.Purchase_Remarks, data9 = getDT.BP_Name, data10 = getDT.GMM_Drw_Rev };
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRecordsCount(string Supplier_ID)
        {
            var dropDownList = _genericQLTPOTrRepository.Find(t => t.IsDelete == false && t.TrType == 2 && t.Status == "Buyer-Approved").Select(x => new
            {
                data = x.Id
            }).Distinct().ToList();
            var result = new { data = dropDownList };
            return Json(result, JsonRequestBehavior.AllowGet);

            // var getDT = _genericQLTPOTrRepository.Find(t => t.Supplier_ID == Supplier_ID).FirstOrDefault();
            //var result = new { data1 = getDT.Item, data2 = getDT.Description, data3 = getDT.Drawing_Number, data4 = getDT.Pending_Quantity, data5 = getDT.Revision_Number };
            //return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLineDetails2(int? Id)
        {
            var getDT = _genericQLTPOTrRepository.Find(t => t.Id == Id).FirstOrDefault();
            var result = new { data0 = getDT.Id, data1 = getDT.Item, data2 = getDT.Description, data3 = getDT.Drawing_Number, data4 = getDT.Qty_Offered, data5 = getDT.Revision_Number, data6 = getDT.Order_Number, data7 = getDT.Line_Number, data8 = getDT.Supp_Remarks, data9 = getDT.Purchase_Remarks };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UpdateData(QLT_PODetailsTrs supplr)
        {
            var supd = _genericQLTPOTrRepository.Find(t => t.Id == supplr.Id).FirstOrDefault();
            supd.ModifiedBy = User.Identity.Name;
            supd.ModifiedDate = DateTime.Now;
            supd.QLT_Remarks = supplr.QLT_Remarks;
            _genericQLTPOTrRepository.Update(supd);
            _genericQLTPOTrRepository.Save();
            return Json("1", JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult DeleteData(int Id)
        {
            var vd = _genericQLTPOTrRepository.Find(t => t.Id == Id).FirstOrDefault();
            vd.ModifiedBy = User.Identity.Name;
            vd.ModifiedDate = DateTime.Now;
            vd.IsDelete = true;
            _genericQLTPOTrRepository.Update(vd);
            _genericQLTPOTrRepository.Save();
            return Json("1", JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult QLTInspEngIndex()
        {
            int? ENgId = Convert.ToInt32(Session["ENGId"].ToString());
            var GetData = _PODTrBAL.QLTiInspEngList(ENgId);
            return View(GetData);
        }
        [HttpGet]
        public ActionResult QLTInspEngEdit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var PMaster = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            if (PMaster == null)
            {
                return HttpNotFound();
            }
            ViewBag.RejectList = _dropDownCollection.RejectList();
            return View(PMaster);
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult QLTInspEngEdit(QLT_PODetailsTrs PMaster, int id)
        {
            ViewBag.RejectList = _dropDownCollection.RejectList();
            SPRemarks = PMaster.Supp_Remarks;
            QCRemarks = PMaster.QLT_Remarks;
            InspRemarks = PMaster.Remarks;
           
            if (ModelState.IsValid)
            {//with qlt inspection file
                if (HttpContext.Request.Files["Proof1"].ContentLength > 0)
                {
                    string folderPath = @"/DocOfPO/QLTDOC/";
                    var POReportfle = HttpContext.Request.Files["Proof1"];
                    string serverPath = Path.Combine(Server.MapPath("/DocOfPO/QLTDOC/"));
                    string DocPath = FileUploadUtility.FileUpload(POReportfle, POReportfle.FileName, folderPath, serverPath);

                    if (POReportfle?.ContentLength > 0)
                    {
                        if (!string.IsNullOrEmpty(DocPath))
                            PMaster.GMM_Insp_File = DocPath;
                    }

                    if ((PMaster.QtyUse + PMaster.QtyReject + PMaster.QtyRework) == (PMaster.Qty_Offered))
                    {
                        int? ENGId = Convert.ToInt32(Session["ENGId"].ToString());
                        var GetEngLine = _genericEngRepository.Find(s => s.Id == ENGId).FirstOrDefault();
                        var data = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();

                        //for actual qty update
                        int Rev_No= Convert.ToInt32(data.Revision_Number);
                        if (Rev_No == 0)
                        {
                            if (PMaster.QLTInspStatus == "Waiver" || PMaster.QLTInspStatus == "Accepted" || PMaster.QLTInspStatus == "Rejected")
                            {
                                data.ActualQty = data.Qty_Offered;
                                data.EngAttendedDate = DateTime.Now;   // 10-11-2025
                            }
                            else if (PMaster.QLTInspStatus == "Rework")
                            {
                                data.Revision_Number = (decimal.Parse(data.Revision_Number) + 1).ToString();
                                data.ActualQty = PMaster.QtyUse;
                                data.ReworkDate = DateTime.Now; // 10-11-2025
                            }
                        }
                        else if (Rev_No > 0)
                        {
                            if (PMaster.QLTInspStatus == "Waiver" && PMaster.QLTInspStatus == "Accepted" && PMaster.QLTInspStatus == "Rejected")
                            {
                                data.ActualQty = data.ActualQty+data.Qty_Offered;
                                data.EngAttendedDate = DateTime.Now;   // 10-11-2025
                            }
                            else if (PMaster.QLTInspStatus == "Rework")
                            {
                                data.Revision_Number = (decimal.Parse(data.Revision_Number) + 1).ToString();
                                data.ActualQty = data.ActualQty + PMaster.QtyUse;
                                data.ReworkDate = DateTime.Now; // 10-11-2025
                            }
                        }
                        ////for actual qty update end

                        //for reject reason validation
                        if ((PMaster.QLTInspStatus=="Rejected" || PMaster.QLTInspStatus == "Rework")&&(PMaster.RejID==null))
                        {
                            this.AddNotification("Select Reason of Reject/Rework!!", "Info");
                            return View(PMaster);
                        }
                        //for reject reason check validation



                        /////mail data
                        order_number = data.Order_Number;
                        line_number = data.Line_Number;
                        ctNumbr = data.CTNumbr;
                        //SetAllmails(ctNumbr, order_number, line_number);
                        SupMail = Getmails(ctNumbr, SUser);
                        BuyerMail = Getmails(ctNumbr, BUser);
                        QLTMail = Getmails(ctNumbr, QUser);
                        QLTEngMail = Getmails(ctNumbr, EUser);
                        qtyOffer = data.Qty_Offered.ToString();
                        createdate = data.CreatedDate.ToString();
                        InspPlannedDate = data.InspPlannedDate.ToString();
                        Unit = data.Unit.ToString();
                        //// end mail data///////////////

                        var ActionTaken = "Inspection call ";
                        data.InspectionW = PMaster.InspectionW;
                        data.QLTInspStatus = PMaster.QLTInspStatus;
                        data.Status = PMaster.QLTInspStatus; 
                        if (PMaster.InspectionW == true)
                        {
                            data.EngAttendedDate = DateTime.Now;
                            ActionTaken = ActionTaken + "Waiver - ";
                            data.EngId = ENGId;
                            data.Status = "Waiver";
                            data.ActualQty = data.Qty_Offered;

                                    EmailService.Mail_QCE_S_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                              data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Waiver", "waiver by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                              data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                                    EmailService.Mail_QCE_S_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Waiver", "waiver by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                                    EmailService.Mail_QCE_S_AssignProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Waiver", "waiver by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                                    EmailService.Mail_QCE_S_AssignProposal(ctNumbr, QLTEngMail, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Waiver", "waiver by " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);
                        }
                        else if (PMaster.QLTInspStatus == "Accepted")
                        {
                            data.EngAttendedDate = DateTime.Now;
                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                              data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Accepted", "accepted by Inspection Engineer.", data.Supplier_ID, data.BP_Name,
                              data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Accepted", "accepted by Inspection Engineer.", data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Accepted", "accepted by Inspection Engineer.", data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, QLTEngMail, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Accepted", "accepted.", data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);
                        }
                        string QltStatus = PMaster.QLTInspStatus;
                        data.GMM_Insp_File = DocPath;
                        data.RejID = PMaster.RejID;
                        data.Remarks = PMaster.Remarks;
                        ActionTaken = ActionTaken + QltStatus + " by Eng.";
                        data.QtyUse = PMaster.QtyUse;//
                        data.QtyReject = PMaster.QtyReject;//
                        data.QtyRework = PMaster.QtyRework;// 
                        data.ModifiedDate = DateTime.Now;
                        data.ModifiedBy = Session["UserID"].ToString();
                        int? LNID = int.Parse(data.RID); 
                        string TTLQty = PMaster.Qty_Offered.ToString();
                        string AcceptedQty = PMaster.QtyUse.ToString();
                        string RejectQty = PMaster.QtyReject.ToString();
                        string ReworkQty = PMaster.QtyRework.ToString();

                        if (PMaster.QLTInspStatus == "Rework")
                        {
                            data.ReworkDate = DateTime.Now; // 10-11-2025
                            data.Qty_Offered = PMaster.QtyRework; 
                            //data.Revision_Number = (decimal.Parse(data.Revision_Number) + 1).ToString();
                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                              data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Rework", "rework by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                              data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Rework", "rework by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Rework", "rework by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, QLTEngMail, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Rework", "rework by " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);
                        }
                        _genericQLTPOTrRepository.Update(data);
                        _genericQLTPOTrRepository.Save();

                        //if reject or partial - update call qty as well LN Qty.
                        var LNdata = _genericQLTPOTrRepository.Find(s => s.Id == LNID && s.IsDelete == false).FirstOrDefault();
                        if (PMaster.QLTInspStatus == "Rejected")
                        {
                            // do LNID stuff here  
                            decimal? PQty = decimal.Parse(LNdata.Pending_Quantity);
                            decimal? NPQty = PQty + PMaster.QtyReject;
                            LNdata.EngAttendedDate = DateTime.Now;
                            LNdata.Pending_Quantity = NPQty.ToString();
                            LNdata.ModifiedDate = DateTime.Now;
                            LNdata.ModifiedBy = Session["UserID"].ToString();
                            _genericQLTPOTrRepository.Update(LNdata);
                            _genericQLTPOTrRepository.Save();

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                              data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, PMaster.QLTInspStatus, "rejected by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                              data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, PMaster.QLTInspStatus, "rejected by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, PMaster.QLTInspStatus, "rejected by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, QLTEngMail, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, PMaster.QLTInspStatus, "rejected by " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                        }

                        //save transaction 
                        var QLTid = data.Id;
                        var UID = int.Parse(Session["ID"].ToString());
                         var QLTInspID = int.Parse(data.CTNumbr);
                        var aqty = PMaster.QtyUse.ToString();
                        decimal AQTY = decimal.Parse(aqty);
                        var rqty = PMaster.QtyReject.ToString();
                        decimal RQTY = decimal.Parse(rqty);
                        var rwqty = PMaster.QtyRework.ToString();
                        decimal RWQTY = decimal.Parse(rwqty);
                        String RejID = PMaster.RejID;
                        AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, RejID);

                        this.AddNotification("Record Updated Successfully!!", "Info");
                        return RedirectToAction("QLTInspEngIndex");
                    }
                    else
                    {
                        this.AddNotification("QTY Approve, Rejected or Rework not matched!!", "Info");
                        return View(PMaster);
                    }

                }
                else
                {
                    if ((PMaster.QtyUse + PMaster.QtyReject + PMaster.QtyRework) == (PMaster.Qty_Offered))
                    {
                        int? ENGId = Convert.ToInt32(Session["ENGId"].ToString());
                        var data = _genericQLTPOTrRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                        var GetEngLine = _genericEngRepository.Find(s => s.Id == ENGId).FirstOrDefault();

                        //for actual qty update
                        int Rev_No = Convert.ToInt32(data.Revision_Number);
                        if (Rev_No == 0)
                        {
                            if (PMaster.QLTInspStatus == "Waiver" || PMaster.QLTInspStatus == "Accepted" || PMaster.QLTInspStatus == "Rejected")
                            {
                                data.ActualQty = data.Qty_Offered;
                                data.EngAttendedDate = DateTime.Now;   // 10-11-2025
                            }
                            else if (PMaster.QLTInspStatus == "Rework")
                            {
                                data.Revision_Number = (decimal.Parse(data.Revision_Number) + 1).ToString();
                                data.ActualQty = PMaster.QtyUse;
                                data.ReworkDate = DateTime.Now; // 10-11-2025
                            }
                        }
                        else if (Rev_No > 0)
                        {
                            if (PMaster.QLTInspStatus == "Waiver" || PMaster.QLTInspStatus == "Accepted" || PMaster.QLTInspStatus == "Rejected")
                            {
                                data.ActualQty = data.ActualQty + data.Qty_Offered;
                                data.EngAttendedDate = DateTime.Now;   // 10-11-2025
                            }
                            else if (PMaster.QLTInspStatus == "Rework")
                            {
                                data.Revision_Number = (decimal.Parse(data.Revision_Number) + 1).ToString();
                                data.ActualQty = data.ActualQty + PMaster.QtyUse;
                                data.ReworkDate = DateTime.Now; // 10-11-2025
                            }
                        }
                        ////for actual qty update end

                        //for reject reason validation
                        if ((PMaster.QLTInspStatus == "Rejected" || PMaster.QLTInspStatus == "Rework") && (PMaster.RejID == null))
                        {
                            this.AddNotification("Select Reason of Reject/Rework!!", "Info");
                            return View(PMaster);
                        }
                        //for reject reason check validation

                        var ActionTaken = "Inspection call ";
                        data.InspectionW = PMaster.InspectionW;
                        data.QLTInspStatus = PMaster.QLTInspStatus;
                        data.Status = PMaster.QLTInspStatus;


                        /////mail data
                        order_number = data.Order_Number;
                        line_number = data.Line_Number;
                        ctNumbr = data.CTNumbr;
                        //SetAllmails(ctNumbr, order_number, line_number);
                        SupMail = Getmails(ctNumbr, SUser);
                        BuyerMail = Getmails(ctNumbr, BUser);
                        QLTMail = Getmails(ctNumbr, QUser);
                        QLTEngMail = Getmails(ctNumbr, EUser);
                        qtyOffer = data.Qty_Offered.ToString();
                        createdate = data.CreatedDate.ToString();
                        InspPlannedDate = data.InspPlannedDate.ToString();
                        Unit = data.Unit;
                        //// end mail data///////////////
                        if (PMaster.InspectionW == true)
                        {
                            data.EngAttendedDate = DateTime.Now;
                            ActionTaken = ActionTaken + "Waiver - ";
                            data.EngId = ENGId;
                            data.Status = "Waiver";

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                          data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Waiver", "waiver by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                          data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                     data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Waiver", "waiver by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                     data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                     data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Waiver", "waiver by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                     data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, QLTEngMail, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                     data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Waiver", "waiver by" + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                     data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);
                        }
                        else if (PMaster.QLTInspStatus == "Accepted")
                        {
                            data.EngAttendedDate = DateTime.Now;
                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Accepted", "accepted by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Accepted", "accepted by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Accepted", "accepted by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_S_AssignProposal(ctNumbr, QLTEngMail, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Accepted", "accepted by " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, SPRemarks, QCRemarks, InspRemarks, Unit);
                        }
                        string QltStatus = PMaster.QLTInspStatus;
                        data.RejID = PMaster.RejID;
                        data.Remarks = PMaster.Remarks;
                        data.QtyUse = PMaster.QtyUse;

                        ActionTaken = ActionTaken + QltStatus + " by Eng.";
                        data.QtyReject = PMaster.QtyReject;
                        data.QtyRework = PMaster.QtyRework;
                        data.ModifiedDate = DateTime.Now;
                        data.ModifiedBy = Session["UserID"].ToString();
                        int? LNID = int.Parse(data.RID);

                        //data.Qty_Offered = PMaster.QtyRework;
                        string TTLQty = PMaster.Qty_Offered.ToString();
                        string AcceptedQty = PMaster.QtyUse.ToString();
                        string RejectQty = PMaster.QtyReject.ToString();
                        string ReworkQty = PMaster.QtyRework.ToString();
                        if (PMaster.QLTInspStatus == "Rework")
                        {
                            data.ReworkDate = DateTime.Now; // 10-11-2025
                            data.Qty_Offered = PMaster.QtyRework; 
                           // data.Revision_Number = (decimal.Parse(data.Revision_Number) + 1).ToString();
                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Rework", "rework by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Rework", "rework by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Rework", "rework by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, QLTEngMail, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, "Rework", "rework by" + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);
                        }
                        _genericQLTPOTrRepository.Update(data);
                        _genericQLTPOTrRepository.Save();

                        //update ln data
                        var LNdata = _genericQLTPOTrRepository.Find(s => s.Id == LNID && s.IsDelete == false).FirstOrDefault();
                        if (PMaster.QLTInspStatus == "Rejected")
                        {
                            // do LNID stuff here  
                            decimal? PQty = decimal.Parse(LNdata.Pending_Quantity);
                            decimal? NPQty = PQty + PMaster.QtyReject;
                            LNdata.EngAttendedDate = DateTime.Now;
                            LNdata.Pending_Quantity = NPQty.ToString();
                            LNdata.ModifiedDate = DateTime.Now;
                            LNdata.ModifiedBy = Session["UserID"].ToString();
                            _genericQLTPOTrRepository.Update(LNdata);
                            _genericQLTPOTrRepository.Save();

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, SupMail, data.BP_Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                              data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, PMaster.QLTInspStatus, "rejected by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                              data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, BuyerMail, data.Buyer, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, PMaster.QLTInspStatus, "rejected by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, QLTMail, "Quality Manager", data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, PMaster.QLTInspStatus, "rejected by Inspection Engineer " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);

                            EmailService.Mail_QCE_Rework_AssignProposal(ctNumbr, QLTEngMail, GetEngLine.Name, data.Order_Number, data.Item, data.Description, data.Drawing_Number,
                             data.Revision_Number, data.Buyer, data.Warehouse, qtyOffer, createdate, PMaster.QLTInspStatus, "rejected by " + GetEngLine.Name, data.Supplier_ID, data.BP_Name,
                             data.Line_Number, data.Sales_Order, InspPlannedDate, TTLQty, AcceptedQty, RejectQty, ReworkQty, SPRemarks, QCRemarks, InspRemarks, Unit);
                        }

                        //save transaction 
                        var QLTid = data.Id;
                        var UID = int.Parse(Session["ID"].ToString());
                         var QLTInspID = int.Parse(data.CTNumbr);
                        var aqty = PMaster.QtyUse.ToString();
                        decimal AQTY = decimal.Parse(aqty);
                        var rqty = PMaster.QtyReject.ToString();
                        decimal RQTY = decimal.Parse(rqty);
                        var rwqty = PMaster.QtyRework.ToString();
                        decimal RWQTY = decimal.Parse(rwqty);
                        String RejID = PMaster.RejID;
                        AddTransaction(UID, QLTInspID, ActionTaken, AQTY, RQTY, RWQTY, RejID);

                        this.AddNotification("Record Updated Successfully!!", "Info");
                        return RedirectToAction("QLTInspEngIndex");

                    }
                    else
                    {
                        this.AddNotification("QTY Approve, Rejected or Rework not matched!!", "Info");
                        return View(PMaster);
                    }
                }
            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
                return View(PMaster);
            }
        }
        public PartialViewResult QLTFiltrEngDateWise(DateTime? min, DateTime? max)
        {
            if (min != null && max != null)
            {
                int? ENgId = Convert.ToInt32(Session["ENGId"].ToString());
                var GetData = _PODTrBAL.FilterDateWiseList(min, max, ENgId);
                return PartialView("_QLTOffrEngSummry", GetData);
            }
            return null;
        }

        public string SetAllmails(string ctNumbr, string Order_Number, int? Line_Number)
        {  ////insert all mails on table
            try
            {
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
                SqlDataAdapter adp = new SqlDataAdapter("SP_SetIMail", con);
                adp.SelectCommand.CommandType = CommandType.StoredProcedure;
                adp.SelectCommand.Parameters.AddWithValue("@CTNumbr", ctNumbr);
                adp.SelectCommand.Parameters.AddWithValue("@Order_Number", Order_Number);
                adp.SelectCommand.Parameters.AddWithValue("@Line_Number", Line_Number);
                DataTable dt = new DataTable();
                adp.Fill(dt);
                string Output = dt.Rows[0]["Output"].ToString();
                return Output;
            }
            catch (Exception ex)
            {
                return "False";
            }
        }


        public string Getmails(string ctNumbr, string user)
        {   //get mails to respective role

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
            SqlCommand cmd = new SqlCommand("SP_GetIMail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CTNumbr", ctNumbr);
            cmd.Parameters.AddWithValue("@user", user);
            con.Open();
            string result = cmd.ExecuteScalar().ToString();
            con.Close();
            return result;
        }

        public void UpdateMail(string ctNumbr, string EmailId)
        {
            try
            {
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
                SqlDataAdapter adp = new SqlDataAdapter("SP_UpdateIMail", con);
                adp.SelectCommand.CommandType = CommandType.StoredProcedure;
                adp.SelectCommand.Parameters.AddWithValue("@CTNumbr", ctNumbr);
                adp.SelectCommand.Parameters.AddWithValue("@QCEngMail", EmailId);
                DataTable dt = new DataTable();
                adp.Fill(dt);
            }
            catch (Exception ex)
            {

            }
        } 
    }
}