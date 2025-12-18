using Castle.Core.Logging;
using SUP_BAL.BAL;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SupplierPortal.CustomeAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Text;
using SUP_DAL.EFContextProvider;

namespace SupplierPortal.Controllers
{
    [SessionTimeout]
    [NoDirectAccess]
    public class SupAuditController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<SupplierAuditMasters> _genericSuppAuditRepository;
        private readonly IGenericRepository<SupAuditClauseDetail> _genericAuditDetailepository;
        private readonly IGenericRepository<SupAuditDetail> _genericSupAuditDetailsRep;
        private readonly IGenericRepository<UserMasters> _genericUserMasterRepository;
        private readonly IGenericRepository<SupSubTotal> _genericSupSubTotalRep;
        private readonly IGenericRepository<SupAuditClauseMaster> _genericsupauditClasueMaster;
        private readonly IGenericRepository<SupAuditTransition> _SupAuditTransition;
        
        private DropDownCollection _dropDownCollection;
        public SupAuditController(ILogger logger,IGenericRepository<SupAuditTransition> SupAuditTransition ,IGenericRepository<SupAuditClauseMaster> genericsupauditClasueMaster, IGenericRepository<SupSubTotal> genericSupSubTotalRep, IGenericRepository<SupAuditDetail> genericSupAuditDetailsRep, IGenericRepository<SupAuditClauseDetail> genericAuditDetailepository, IGenericRepository<UserMasters> genericUserMasterRepository, DropDownCollection dropDownCollection, IGenericRepository<SupplierAuditMasters> genericSuppAuditRepository)
        {
            _logger = logger;
            _genericAuditDetailepository = genericAuditDetailepository;
            _genericUserMasterRepository = genericUserMasterRepository;
            _genericSuppAuditRepository = genericSuppAuditRepository;
            _genericSupAuditDetailsRep = genericSupAuditDetailsRep;
            _genericSupSubTotalRep = genericSupSubTotalRep;
            _genericsupauditClasueMaster = genericsupauditClasueMaster;
            _SupAuditTransition = SupAuditTransition;
            
            _dropDownCollection = dropDownCollection;
        }
        [HttpGet]
        public ActionResult DeleteNewSupp(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
             var result = _genericUserMasterRepository.Find(s =>s.Id == id).FirstOrDefault();
            if (result == null)
            {
                return HttpNotFound();
            }
            NewSupplier mm = new NewSupplier();
            if(result != null)
            {
                mm.UserName = result.UserName;
                mm.Address1 = result.Address1;
                mm.Address2 = result.Address2 != null ? result.Address2 : "";
                mm.Address3 = result.Address3 != null ? result.Address3 : "";
                mm.Address4 = result.Address4 != null ? result.Address4 : "";
                mm.ZipCode = result.ZipCode;
                mm.City = result.City;
                mm.State = result.State;
                mm.Country = result.Country;
                mm.EmailID= result.EmailID;
                mm.Password = result.Password;
                mm.Id = result.Id;
            }
            return View(mm);
        }
        [HttpPost]
        public ActionResult DeleteNewSupp(int id)
        {
            var data = _genericUserMasterRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
            data.IsDelete = true;
            data.ModifiedBy = Session["UserName"].ToString();
            data.ModifiedDate = DateTime.Now;
            _genericUserMasterRepository.Update(data);
            _genericUserMasterRepository.Save();
            this.AddNotification("Record Deleted Successfully!!", "Warning");
            return RedirectToAction("NewSupplierList");
        }
        [HttpPost]
        public ActionResult EditNewSupp(NewSupplier mm, int id)
        {

            if (ModelState.IsValid)
            {
                var data = _genericUserMasterRepository.Find(s => s.Id == id).FirstOrDefault();
                    data.UserName  = mm.UserName; //SuuplierName
                    data.Address1 = mm.Address1;
                    data.Address2 = mm.Address2 != null ? mm.Address2 : "";
                    data.Address3 = mm.Address3 != null ? mm.Address3 : "";
                    data.Address4 = mm.Address4 != null ? mm.Address4 : "";
                    data.ZipCode = mm.ZipCode;
                    data.City = mm.City;
                    data.State = mm.State;
                    data.Country = mm.Country;
                    data.EmailID = mm.EmailID;
                    data.Password = mm.Password != null ? mm.Password : "";
                    data.ModifiedBy= Session["UserName"].ToString();
                    data.ModifiedDate = DateTime.Now;
                _genericUserMasterRepository.Update(data);
                _genericUserMasterRepository.Save();
                this.AddNotification("Record Updated Successfully!!", "Info");
                return RedirectToAction("NewSupplierList");
            }
            else
            {
                return View(mm);
            }
        }
        
        [HttpGet]
        public ActionResult EditNewSupp(int Id) 
        {
            if (Id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
             var result = _genericUserMasterRepository.Find(s =>s.Id == Id).FirstOrDefault();
            if (result == null)
            {
                return HttpNotFound();
            }
            NewSupplier mm = new NewSupplier();
            if(result != null)
            {
                mm.UserName = result.UserName;
                mm.Address1 = result.Address1;
                mm.Address2 = result.Address2 != null ? result.Address2 : "";
                mm.Address3 = result.Address3 != null ? result.Address3 : "";
                mm.Address4 = result.Address4 != null ? result.Address4 : "";
                 mm.ZipCode = result.ZipCode;
                mm.City = result.City;
                mm.State = result.State;
                mm.Country = result.Country;
                mm.EmailID= result.EmailID;
                mm.Password = result.Password;
                mm.Id = result.Id;
            }
            
            return View(mm);

        }
        [HttpGet]
        public ActionResult NewSupplierList()
        {
            var Users = _dropDownCollection.GetAllNewSuuplier("M100000");
            return View(Users);
        }
        [HttpGet]
        public ActionResult AddNewSupplier()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddNewSupplier(NewSupplier ss)
        {
            if (ModelState.IsValid)
            {
                UserMasters mm = new UserMasters();
                
                string startUserId = "M100000";
                var lastUserId = _dropDownCollection.GetLastUserId(startUserId);
                string newUserId;

                if (lastUserId != null)
                {
                    var lastNumber = int.Parse(lastUserId.Substring(8)); // Assuming ID format is M100000XX
                    newUserId = $"M100000{lastNumber + 1:D2}";
                }
                else
                {
                    newUserId = "M10000001"; // Start from this if none exist
                }
                mm.UserID = newUserId;
                bool? dbdata = _dropDownCollection.CheckUserName(mm.UserID);
                if (dbdata == false)
                {
                    mm.UserName = ss.UserName; // SuuplierName
                    mm.Address1 = ss.Address1;
                    mm.Address2 = ss.Address2 != null ? ss.Address2 : "";
                    mm.Address3 = ss.Address3 != null ? ss.Address3 : "";
                    mm.Address4 = ss.Address4 != null ? ss.Address4 : "";
                    mm.ZipCode = ss.ZipCode;
                    mm.City = ss.City;
                    mm.State = ss.State;
                    mm.Country = ss.Country;
                    mm.EmailID = ss.EmailID;
                    mm.Password = ss.Password != null ? ss.Password : "";
                    mm.RoleId=3;
                    mm.Status = "Active";
                    mm.CreatedBy = Session["UserID"].ToString();
                    mm.CreatedDate = DateTime.Now;
                    mm.Active=true;
                    mm.IsDelete = false;
                    _genericUserMasterRepository.Insert(mm);
                    _genericUserMasterRepository.Save();
                    this.AddNotification("Supplier Created Successfully!!", "Success");
                    return RedirectToAction("AddNewSupplier");
                }
                else
                {
                    this.AddNotification("This Supplier Already Exists!", "Error");
                    return View(ss);
                }
                //return View();
            }
            else
            {
                this.AddNotification("Please Fill Required Details!!", "Error");
                return View(ss);
            }
        }
       
        [HttpGet]
        public ActionResult ViewSupAuditCollection(int? Id)
        {
            if (Id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var result = _genericSupAuditDetailsRep.GetAllQueryable(s => s.HeaderId == Id).ToList();
            ViewBag.HeaderId = Id;
            
            return View(result);
        }
        [HttpGet]
        public ActionResult ViewSupAuditTranisition(int Id)
        {
            var result = _genericSupAuditDetailsRep.GetAllQueryable(s => s.HeaderId == Id).OrderBy(s=>s.ClauseName).ToList();
            ViewBag.HeaderId = Id;
            var totalsByClauseNo = result
                .GroupBy(m => m.ClauseName)
                .Select(g => new ClauseTotalViewModel
                {
                    ClauseNo = g.Key,
                    TotalAchievedScore = g.Sum(x => x.AchievedScore ?? 0),
                })
                .ToList();

            ViewBag.TotalsByClauseNo = totalsByClauseNo;
            return View(result);
        }
        [HttpPost]
        public ActionResult EditSupAuditCollection(List<SupAuditDetail> details, int? HeaderId, FormCollection form)
        {
            
            List<Tuple<string, string, string>> subTotalsList = new List<Tuple<string, string, string>>();

            foreach (var key in form.AllKeys)
            {
                if (key.StartsWith("SubTotalRevisedClause_"))
                {
                    var clauseNo = key.Replace("SubTotalRevisedClause_", "");
                    var subTotalRevisedScore = form[key];

                    // Find or create tuple for this clauseNo and update subTotalAchievedScore
                    var existingTuple = subTotalsList.FirstOrDefault(t => t.Item1 == clauseNo);

                    if (existingTuple != null)
                    {
                        // Update existing tuple with subTotalAchievedScore
                        var updatedTuple = Tuple.Create(existingTuple.Item1, subTotalRevisedScore, existingTuple.Item3);
                        subTotalsList.Remove(existingTuple);
                        subTotalsList.Add(updatedTuple);
                    }
                    else
                    {
                        // Create new tuple and add to the list
                        var newTuple = Tuple.Create(clauseNo, subTotalRevisedScore, "");
                        subTotalsList.Add(newTuple);
                    }
                }
                else if (key.StartsWith("SubTotalMaxScore_"))
                {
                    var clauseNo = key.Replace("SubTotalMaxScore_", "");
                    var subTotalMaxScore = form[key];

                    // Find or create tuple for this clauseNo and update subTotalMaxScore
                    var existingTuple = subTotalsList.FirstOrDefault(t => t.Item1 == clauseNo);

                    if (existingTuple != null)
                    {
                        // Update existing tuple with subTotalMaxScore
                        var updatedTuple = Tuple.Create(existingTuple.Item1, existingTuple.Item2, subTotalMaxScore);
                        subTotalsList.Remove(existingTuple);
                        subTotalsList.Add(updatedTuple);
                    }
                    else
                    {
                        // Create new tuple and add to the list
                        var newTuple = Tuple.Create(clauseNo, "", subTotalMaxScore);
                        subTotalsList.Add(newTuple);
                    }
                }

            }
            var totalRevisedScore = form["TotRevisedScore"];
            var totalMaxScore = form["totalMaxScore"];
            double TotalRevisedScore = totalRevisedScore != "" ? Convert.ToDouble(totalRevisedScore) : 0;
            double TotalMaxScore = totalMaxScore != "" ? Convert.ToDouble(totalMaxScore) : 0;
            double EachClausePercentage, FinalPercentage;
            foreach (var tuple in subTotalsList)
            {

                int clauseNo = Convert.ToInt32(tuple.Item1);
                var SubTotalRevisedScore = Convert.ToInt32(tuple.Item2);
                var SubTotalMaxScore = Convert.ToInt32(tuple.Item3);
                EachClausePercentage = Math.Round((Convert.ToDouble(SubTotalRevisedScore) / Convert.ToDouble(SubTotalMaxScore)) * 100, 2);
                // Update SuppSubTotal                   
                var existingRecord = _genericSupSubTotalRep.Find(s => s.HeaderId == HeaderId && s.ClauseName == clauseNo).FirstOrDefault();

                if (existingRecord != null)
                {
                    // Update the existing entity
                    existingRecord.SubTotalRevisedScore = SubTotalRevisedScore;
                    existingRecord.SubTotalMaxScore = SubTotalMaxScore;
                    existingRecord.UpdatedDate = DateTime.Now;
                    existingRecord.UpdatedBy = Session["UserID"].ToString();

                    // Update using repository
                    _genericSupSubTotalRep.Update(existingRecord);
                }
                // Update SupAuditTransitions                   
                var TransRecord = _SupAuditTransition.Find(s => s.SupMasterId == HeaderId && s.ClauseId == clauseNo).FirstOrDefault();

                if (TransRecord != null)
                {
                    // Update the existing entity
                    TransRecord.ReviseScoreEachSection = SubTotalRevisedScore.ToString();
                    TransRecord.MaxScoreEachSection = SubTotalMaxScore;
                    TransRecord.REachClausePercentage = EachClausePercentage.ToString();
                    TransRecord.UpdatedDate = DateTime.Now;
                    TransRecord.UpdatedBy = Session["UserID"].ToString();

                    // Update using repository
                    _SupAuditTransition.Update(TransRecord);
                }
            }
            _genericSupSubTotalRep.Save();
            _SupAuditTransition.Save();
            FinalPercentage = Math.Round((TotalRevisedScore / TotalMaxScore) * 100, 2);
            string RGrade="";
             if (FinalPercentage <= 40) {
                RGrade = "Grade - D";
            }else if(FinalPercentage > 40 && FinalPercentage < 60){
                RGrade = "Grade - C";
            }
            else if (FinalPercentage >= 60 && FinalPercentage < 80)
            {
                RGrade = "Grade - B";
            }else{
                RGrade = "Grade - A";
            }
            foreach (var item in details)
            {

                var existingEntity = _genericSupAuditDetailsRep.GetAllQueryable(s => s.HeaderId == HeaderId && s.ClauseName == item.ClauseName && s.ClauseTag == item.ClauseTag && s.Description.Trim() == item.Description.Trim() && s.EvaluationCritera.Trim() == item.EvaluationCritera.Trim()).FirstOrDefault();
                if (existingEntity != null)
                {

                    existingEntity.MaxScore = item.MaxScore;
                    existingEntity.AchievedScore = item.AchievedScore != null ? item.AchievedScore : 0;
                    existingEntity.RevisedScore = item.RevisedScore != null ? item.RevisedScore : 0;
                    existingEntity.IsAcceptable = item.IsAcceptable;
                    existingEntity.Applicbility = item.Applicbility;
                    existingEntity.Remark = item.Remark != null ? item.Remark : "";
                    existingEntity.CorrectiveAction = item.CorrectiveAction != null ? item.CorrectiveAction : "";
                    existingEntity.Responsibility = item.Responsibility != null ? item.Responsibility : "";
                    existingEntity.TargetDate = item.TargetDate;
                    existingEntity.Status = item.Status != null ? item.Status : "";
                    existingEntity.DateOfClosure = item.DateOfClosure;
                    existingEntity.UpdatedBy = Session["UserID"].ToString();
                    existingEntity.UpdatedDate = DateTime.Now;
                    // Call the repository's update method
                    _genericSupAuditDetailsRep.Update(existingEntity);
                }

            }
            _genericSupAuditDetailsRep.Save();
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
            SqlCommand cmd = new SqlCommand("UPDATE SupplierAuditMasters SET MaxScore = @MaxScore, RevisedScore = @RevisedScore,RClauseTotalPercentage=@ClauseTotalPercentage,RGrade=@RGrade,LastReviewDate=@LastReviewDate,UpdatedDate=@UpdatedDate,UpdatedBy=@UpdatedBy WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", HeaderId);
            cmd.Parameters.AddWithValue("@MaxScore", TotalMaxScore);
            cmd.Parameters.AddWithValue("@RevisedScore", TotalRevisedScore);
            cmd.Parameters.AddWithValue("@RGrade", RGrade);
            cmd.Parameters.AddWithValue("@ClauseTotalPercentage", FinalPercentage);
            cmd.Parameters.AddWithValue("@LastReviewDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@UpdatedBy", Session["UserID"].ToString());
            //cmd.Parameters.AddWithValue("@Status", 4);

            try
            {
                con.Open();
                int r = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return RedirectToAction("SupAuditCollection");
            }
            finally
            {
                con.Close();
            }
            
            //return RedirectToAction("SupAuditCollection");
            return RedirectToAction("SupAuditRevise",new{HeaderId = HeaderId});
        }
         [HttpPost]
        public ActionResult SupAuditRevise(SupReviseModel mm) 
        {
           
            SupReviseModel sm = new SupReviseModel();
             var supData = _genericSuppAuditRepository.Find(s => s.Id == mm.SupMasterId).FirstOrDefault();
                supData.ConclusionRemark = mm.ConclusionRemark;
                supData.RClauseTotalPercentage = mm.FinalPercentage.ToString();
                supData.RGrade = mm.RGrade;
                supData.Status = 4;  // submitted to Supplier
                 supData.UpdatedBy = Session["UserID"].ToString();
                    supData.UpdatedDate = DateTime.Now;
            _genericSuppAuditRepository.Update(supData);
            _genericSuppAuditRepository.Save();
           
            string emailBody = GenerateReviseEmailBody(mm);
            return RedirectToAction("SupAuditCollection");
        }
        public string GenerateReviseEmailBody(SupReviseModel mm)
        {
            var sb = new StringBuilder();
            string baseUrl = $"{Request.Url.Scheme}://{Request.Url.Authority}";
            string LogoimagePath = Url.Content("~/Content/Images/gmmLogo.png");
            string LogoImageUrl = $"{baseUrl}{LogoimagePath}";
            string CircleimagePath = Url.Content("~/Content/Images/SmallCricle.png");
            string CircleImageUrl = $"{baseUrl}{CircleimagePath}";
            sb.Append("<html>");
            sb.Append("<head>");
            sb.Append("<style>");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<body>");
            sb.Append("<table border='1' cellpadding='5' cellspacing='0'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align: center; vertical-align: middle;'>");
            sb.Append($"<img src='{LogoImageUrl}' alt='Logo' style='max-width: 100%; height: auto; display: block; margin: auto;' />");
            sb.Append("</td>");
            sb.Append("<td rowspan='3'colspan='3' style='text-align: center;'><h2>Supplier Audit Form</h2></td>");
            sb.Append("<td colspan='2'>"); // Start of the third column cell that spans 3 rows

           

            sb.Append("<strong>Document Number : </strong>");
            sb.Append(HttpUtility.HtmlEncode(mm.DocumentNo));
            sb.Append("<br/>");
            sb.Append("<strong>Revision Number : </strong>");
            sb.Append(HttpUtility.HtmlEncode(mm.RevisionNo));
            sb.Append("<br/>");
            sb.Append("<strong>Date :</strong>");
            sb.Append(HttpUtility.HtmlEncode(mm.SDate));
            

            sb.Append("</td>");
            sb.Append("</tr>"); // Close the first row

            sb.Append("<tr><td></td></tr>");
            sb.Append("<tr><td></td></tr>");
      
            sb.Append("<tr>");
            
            sb.Append("<td><strong>Supplier Name :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.SupplierName) +"</td>");
            sb.Append("<td><strong>Supplier's Address :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.SupplierAddress) +"</td>");
            sb.Append("<td><strong>Date of Assessment :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.AssessmentDate) +"</td>");
            sb.Append("</tr>");
          
            sb.Append("<tr>");
            
            sb.Append("<td><strong>Overall Contact Person :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.ContactPerson) +"</td>");
            sb.Append("<td><strong>Email :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.Email) +"</td>");
            sb.Append("<td><strong>Phone Number :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.MobileNo) +"</td>");
            sb.Append("</tr>");
            
            sb.Append("<tr>");
            
             sb.Append("<td><strong>Product Category :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.ProdCatName) +"</td>");
             sb.Append("<td><strong>Purchaser :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.Purchaser) +"</td>");
             sb.Append("<td><strong>Audities Name :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.AuditiesName) +"</td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            sb.Append("<td><strong>Auditor Name :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.AuditorName) +"</td>");
            sb.Append("<td colspan='4'></td>");
            sb.Append("</tr>");
            
            sb.Append("<tr>");
            sb.Append("<td colspan='6' style='text-align: center;'><h3>Details of Sectionwise Score Achieved by Supplier</h3></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<th>Sr No.</th>");
            sb.Append("<th>Section</th>");
            sb.Append("<th colspan='2'>Max Score Each Section</th>");
            sb.Append("<th>Actual Score Each Section</th>");
            sb.Append("<th>% Actual Each Section</th>");
            sb.Append("<th></th>");
            sb.Append("</tr>");

           
            // Add rows from the list
            if(mm.TransitionList != null){
                if(mm.TransitionList.Count > 0){
                    foreach (var item in mm.TransitionList)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(item.SerialNumber) + "</td>");
                        sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(item.Clause_Name) + "</td>");
                        sb.Append("<td colspan='2' style='text-align: center;'>" + HttpUtility.HtmlEncode(item.MaxScoreEachSection) + "</td>");
                        sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(item.ReviseScoreEachSection) + "</td>");
                        double REachClausePercentage = item.REachClausePercentage;
                        if (REachClausePercentage <= 40)
                        {
                            sb.Append("<td style='text-align: center; background-color: red;'>" + HttpUtility.HtmlEncode(REachClausePercentage) + "%</td>");
                        }
                        else if (REachClausePercentage > 40 && REachClausePercentage < 60) {
                            sb.Append("<td style='text-align: center; background-color: yellow;'>" + HttpUtility.HtmlEncode(REachClausePercentage) + "%</td>");
                        }
                        else if (REachClausePercentage >= 60 && REachClausePercentage < 80)
                        {
                            sb.Append("<td style='text-align: center; background-color: lightgreen;'>" + HttpUtility.HtmlEncode(REachClausePercentage) + "%</td>");
                        }
                        else
                        {
                            sb.Append("<td style='text-align: center;background-color: green;'>" + HttpUtility.HtmlEncode(REachClausePercentage) + "%</td>");
                        }
                

                        sb.Append("</tr>");
                    }
                }
            }
            
            string GradeVal = "", SupplierClass="";
            sb.Append("<tr>");
            sb.Append("<td colspan='2' style='text-align: center;'><strong>OverAll Score</strong></td>");
            sb.Append("<td colspan='2' style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.TotalMaxScore) + "</td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.TotalReviseScore) + "</td>");
            if (mm.FinalPercentage <= 40)
            {
                sb.Append("<td style='text-align: center; background-color: red;'>" + HttpUtility.HtmlEncode(mm.FinalPercentage) + "%</td>");
                GradeVal = "D";
                SupplierClass = "Rejected";
            }
            else if (mm.FinalPercentage > 40 && mm.FinalPercentage < 60)
            {
                sb.Append("<td style='text-align: center; background-color: yellow;'>" + HttpUtility.HtmlEncode(mm.FinalPercentage) + "%</td>");
                GradeVal = "C";
                SupplierClass = "Interim Approval";
            }
            else if (mm.FinalPercentage >= 60 && mm.FinalPercentage < 80)
            {
                sb.Append("<td style='text-align: center; background-color: lightgreen;'>" + HttpUtility.HtmlEncode(mm.FinalPercentage) + "%</td>");
                GradeVal = "B";
                 SupplierClass = "Approved Supplier";
            }
            else
            {
                sb.Append("<td style='text-align: center;background-color: green;'>" + HttpUtility.HtmlEncode(mm.FinalPercentage) + "%</td>");
                GradeVal = "A";
                SupplierClass = "Best In Class Supplier";
            }
               
            sb.Append("</tr>");

            

            
            
            sb.Append("<tr>");
            sb.Append("<td colspan='6'>");
            sb.Append("<div style='text-align: center;'><strong><h3>Conclusion of the Audit </h3></strong></div>");
            sb.Append("<strong>Grade :</strong> " + GradeVal + "<br><br>");
            sb.Append("<strong>Class :</strong> " + SupplierClass + "<br><br>");
            sb.Append("<strong>Remark :</strong> " + mm.ConclusionRemark + "<br><br>");
            sb.Append("</td>"); 
            sb.Append("</tr>");

                        //sb.Append("<tr>");
                        //sb.Append("<td style='text-align: center; vertical-align: middle;'>");
                        //sb.Append($"<img src='{CircleImageUrl}' alt='Logo' style='max-width: 100%; height: auto; display: block; margin: auto;' />");
                        //sb.Append("</td>");
                        //sb.Append("<td colspan='2' style='background-color: green; text-align: center; vertical-align: middle;'><strong>Best in Class Supplier</strong></td>");
                        //sb.Append("<td style='background-color: lightgreen; text-align: center; vertical-align: middle;'><strong>Approved Supplier</strong> </td>");
                        //sb.Append("<td style='background-color: yellow; text-align: center; vertical-align: middle;'><strong>Interim Approval</strong> </td>");
                        //sb.Append("<td style='background-color: red; text-align: center; vertical-align: middle;'><strong>Rejected</strong> </td>");
                        //sb.Append("</tr>");


            sb.Append("<tr>");
            sb.Append("<td colspan='6' style='text-align: center;font-weight: bold''>Acceptance Criteria Guideline for Supplier (New or Existing):-</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='background-color: green;'><strong>Grade A</strong> </td>");
            sb.Append("<td style='background-color: green;' colspan='2'><strong>Best In Class Supplier</strong> </td>");
            sb.Append("<td style='background-color: green;' colspan='3'><strong>Minimum approval limit 80% for Best in Class Supplier</strong></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='background-color: lightgreen;'><strong>Grade B</strong> </td>");
            sb.Append("<td style='background-color: lightgreen;' colspan='2'><strong>Approved Supplier</strong> </td>");
            sb.Append("<td style='background-color: lightgreen;' colspan='3'><strong>Minimum Approval Limit. Approve only when each section actual score is >= 60%. N.A. is exclusion.</strong> </td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='background-color: yellow;'><strong>Grade C</strong> </td>");
            sb.Append("<td style='background-color: yellow;' colspan='2'><strong>Interim Approval</strong>  </td>");
            sb.Append("<td style='background-color: yellow;' colspan='3'><strong>Interim Approval for 3 months if overall actual score is > 40%</strong> </td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='background-color: red;'><strong>Grade D</strong></td>");
            sb.Append("<td style='background-color: red;' colspan='2'><strong>Rejected</strong> </td>");
            sb.Append("<td style='background-color: red;' colspan='3'><strong>Rejected if overall actual score is < 40% </strong> </td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td colspan='6' style='text-align: center;'><h3>Assessment Completed and approved By</h3></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='text-align: center;width: 25%;'><h3>Supplier Quality Assurance</h3></td>");
            sb.Append("<td style='text-align: center;width: 25%;'><h3>Procurement Manager </h3></td>");
            sb.Append("<td colspan='2' style='text-align: center;width: 25%;'><h3>Engineering / Manufacturing Manager (If Required)</h3></td>");
            sb.Append("<td colspan='2' style='text-align: center;width: 25%;'><h3>Quality Manager (If Required)</h3></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='width: 25%;'><div style='margin-bottom: 10px;'>Name : Krunal Bhatt</div><div style='margin-bottom: 5px;'>Signature : </div></td>");
            sb.Append("<td style='width: 25%;'><div style='margin-bottom: 10px;'>Name : Sandip Kachhia</div><div style='margin-bottom: 5px;'>Signature : </div></td>");
            sb.Append("<td style='width: 25%;' colspan='2'><div style='margin-bottom: 10px;'>Name : "+ mm.EnggManager+" </div><div style='margin-bottom: 5px;'>Signature : </div></td>");
            sb.Append("<td style='width: 25%;' colspan='2'><div style='margin-bottom: 10px;'>Name : "+ mm.QualityManager+" </div><div style='margin-bottom: 5px;'>Signature : </div></td>");
            sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</body>");
            sb.Append("</html>");

            return sb.ToString();
        }
        [HttpGet]
        public ActionResult SupAuditRevise(int? HeaderId)
        {
             SupReviseModel mm = new SupReviseModel();
            double TotalRevisedScore=0.00, TotalMaxScore=0.00;
            var suppMasterData = _genericSuppAuditRepository.Find(s => s.Id == HeaderId).FirstOrDefault();
            if (suppMasterData != null) {
                mm.SupMasterId = HeaderId;
                mm.ProdCatName = suppMasterData.ProdCatName;
                mm.ContactPerson = suppMasterData.ContactPerson;
                mm.Email = suppMasterData.Email;
                mm.SupplierAddress = suppMasterData.SupplierAddress;
                mm.MobileNo = suppMasterData.MobileNo;
                mm.AuditiesName = suppMasterData.AuditiesName;
                mm.AuditorName = suppMasterData.AuditorName;
                mm.DocumentNo = suppMasterData.DocumentNo;
                mm.RevisionNo = suppMasterData.RevisionNo;
                
                mm.TotalMaxScore  =suppMasterData.MaxScore;
                mm.TotalReviseScore = Convert.ToDouble(suppMasterData.RevisedScore);
                mm.FinalPercentage = Convert.ToDouble(suppMasterData.RClauseTotalPercentage);
                var suppname = _genericUserMasterRepository.GetByIdQueryable(s => s.Id.ToString() == suppMasterData.SupplierName).UserName;
                mm.SupplierName = suppname != null ? suppname : "";
                var UserList = _genericUserMasterRepository.Find(s => s.Id.ToString() == suppMasterData.Purchaser).ToList();
                if (UserList.Count > 0)
                {
                    mm.Purchaser = UserList.FirstOrDefault().UserName != null ? UserList.FirstOrDefault().UserName : "";
                    mm.Email = UserList.FirstOrDefault().EmailID != null ? UserList.FirstOrDefault().EmailID : "";
                  
                }
                //mm.SDate = suppMasterData.SDate;
                //mm.AssessmentDate = suppMasterData.AssessmentDate;
                 var Assessment_Date = string.Format("{0:dd-MM-yyyy}", suppMasterData.AssessmentDate);
                mm.AssessmentDate = Assessment_Date;
                var SDate = string.Format("{0:dd-MM-yyyy}", suppMasterData.SDate);
                mm.SDate = SDate;
                TotalRevisedScore =Convert.ToDouble(mm.RevisedScore);
                TotalMaxScore = Convert.ToDouble(mm.MaxScore);
                mm.ConclusionRemark = suppMasterData.ConclusionRemark;
                if(suppMasterData.IsEnggMngReq == true)
                {
                    mm.EnggManager = "Satvik Patel";
                }else{
                    mm.EnggManager = "NA";
                }
                if(suppMasterData.IsQltyMngReq == true)
                {
                    mm.QualityManager = "Dhiren Panchal";
                }else{
                    mm.QualityManager = "NA";
                }

            }
            if (mm.FinalPercentage <= 40) {
                mm.RGrade = "Grade - D";
            }else if(mm.FinalPercentage > 40 && mm.FinalPercentage < 60){
                mm.RGrade = "Grade - C";
            }
            else if (mm.FinalPercentage >= 60 && mm.FinalPercentage < 80)
            {
                mm.RGrade = "Grade - B";
            }else{
                mm.RGrade = "Grade - A";
            }

            List<SupTransition> TranList = new List<SupTransition>();
            var TransData = _SupAuditTransition.Find(s => s.SupMasterId == HeaderId).ToList();
                int SerialNumber=1;
            foreach(var i in TransData){
                var newTransitionData = new SupTransition
                {
                    Id = i.Id,
                    SerialNumber = SerialNumber,
                    SupMasterId = i.SupMasterId,
                    ClauseId=i.ClauseId,
                    Clause_Name=i.Clause_Name,
                    MaxScoreEachSection=i.MaxScoreEachSection,
                    ReviseScoreEachSection= Convert.ToDouble(i.ReviseScoreEachSection),
                    REachClausePercentage= Convert.ToDouble(i.REachClausePercentage)
                };

                TranList.Add(newTransitionData);
                SerialNumber++;
            }
            mm.TransitionList = TranList;
            return View(mm);
        }

        [HttpGet]
        public ActionResult EditSupAuditCollection(int Id)
        {
            var result = _genericSupAuditDetailsRep.GetAllQueryable(s => s.HeaderId == Id).OrderBy(s=>s.ClauseName).ToList();
            foreach (var i in result)
            {
                i.IsAcceptable = i.IsAcceptable != null ? i.IsAcceptable.Trim() : "";
            }
            ViewBag.HeaderId = Id;
            var totalsByClauseNo = result
                .GroupBy(m => m.ClauseName)
                .Select(g => new ClauseTotalViewModel
                {
                    ClauseNo = g.Key,
                    TotalAchievedScore = g.Sum(x => x.AchievedScore ?? 0),
                })
                .ToList();

            ViewBag.TotalsByClauseNo = totalsByClauseNo;
            if(Id != null){
               string SuppComment =   _genericSuppAuditRepository.Find(s=>s.Id == Id).FirstOrDefault().SupplierComment.ToString();
                ViewBag.SupplierComment = SuppComment;
            }
           
            return View(result);
        }
        [HttpGet]
        public ActionResult SupAuditCollection()
        {
            string LogginId = Session["ID"].ToString();
            int sRoleId = Convert.ToInt32(Session["RoleID"]);
            ViewBag.RoleId = sRoleId;
            List<SupplierAuditMasters> result = new List<SupplierAuditMasters>();
            if (sRoleId == 1 || sRoleId == 6)
            {
                 result = _genericSuppAuditRepository.Find(s => s.IsDelete == false && (s.Status == 3 || s.Status == 4)).ToList();
                foreach (var r in result)
                {
                    var PurchaserName = _genericUserMasterRepository.Find(s => s.Id.ToString() == r.Purchaser).FirstOrDefault().UserName;
                    r.Purchaser = PurchaserName;
                }
            }
            else
            {
                result = new List<SupplierAuditMasters>(); // Return an empty list or fetch appropriate data based on the role
            }


            return View(result);



        }
        [HttpGet]
        public ActionResult SupAuditTranisition() 
        {
            string UserId = Session["ID"].ToString();

            var result = _genericSuppAuditRepository.Find(s => s.SupplierName.Trim() == UserId.Trim() && (s.Status == 2 || s.Status == 3 || s.Status == 4)).ToList();
            foreach(var r in result){
                var PurchaserName = _genericUserMasterRepository.Find(s => s.Id.ToString() == r.Purchaser).FirstOrDefault().UserName;
                r.Purchaser = PurchaserName;
            }
              
            return View(result);

         

        }
        [HttpGet]
        public ActionResult ViewSubToAuditor(int Id)
        {
            var result = _genericSupAuditDetailsRep.GetAllQueryable(s =>s.HeaderId == Id).ToList();
            ViewBag.HeaderId = Id;
            var totalsByClauseNo = result
                .GroupBy(m => m.ClauseName)
                .Select(g => new ClauseTotalViewModel
                {
                    ClauseNo = g.Key,
                    TotalAchievedScore = g.Sum(x => x.AchievedScore ?? 0),
                })
                .ToList();

            ViewBag.TotalsByClauseNo = totalsByClauseNo; 
            if(Id != null){
               string SuppComment =   _genericSuppAuditRepository.Find(s=>s.Id == Id).FirstOrDefault().SupplierComment.ToString();
                ViewBag.SupplierComment = SuppComment;
            }
            return View(result);
        }
        [HttpGet]
        public ActionResult EditSupAuditTranisition(int Id) 
        {
            var result = _genericSupAuditDetailsRep.GetAllQueryable(s =>s.HeaderId == Id).OrderBy(s=>s.ClauseName).ToList();
            ViewBag.HeaderId = Id;
            var totalsByClauseNo = result
                .GroupBy(m => m.ClauseName)
                .Select(g => new ClauseTotalViewModel
                {
                    ClauseNo = g.Key,
                    TotalAchievedScore = g.Sum(x => x.AchievedScore ?? 0),
                })
                .ToList();
            ViewBag.TotalsByClauseNo = totalsByClauseNo; 
            return View(result);
        }

        [HttpPost]
        public ActionResult EditSupAuditTranisition(List<SupAuditDetail> details, int? HeaderId, FormCollection form)
        {
                string SupplierComment = form["SupplierComment"];
                foreach (var item in details)
                {
                    // Perform insert operation for each AuditClauseDetail
                    var existingEntity = _genericSupAuditDetailsRep.GetAllQueryable(s=>s.HeaderId == HeaderId && s.ClauseName == item.ClauseName && s.ClauseTag == item.ClauseTag && s.Description.Trim() == item.Description.Trim() && s.EvaluationCritera.Trim() == item.EvaluationCritera.Trim()).FirstOrDefault();
                    if (existingEntity != null)
                    {
                        
                        existingEntity.MaxScore = item.MaxScore;
                        existingEntity.AchievedScore = item.AchievedScore;
                        existingEntity.Applicbility = item.Applicbility;
                        existingEntity.Remark = item.Remark != null ? item.Remark : "";
                        existingEntity.CorrectiveAction = item.CorrectiveAction != null ? item.CorrectiveAction :"";
                        existingEntity.Responsibility = item.Responsibility != null ? item.Responsibility : "";
                        existingEntity.TargetDate = item.TargetDate;
                        existingEntity.Status = item.Status != null ? item.Status : "";
                        existingEntity.DateOfClosure = item.DateOfClosure;
                        existingEntity.UpdatedBy=Session["UserID"].ToString();
                        existingEntity.UpdatedDate =  DateTime.Now;
                        // Call the repository's update method
                        _genericSupAuditDetailsRep.Update(existingEntity);
                    }
               
                }
            _genericSupAuditDetailsRep.Save();
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
            SqlCommand cmd = new SqlCommand("UPDATE SupplierAuditMasters SET SupplierComment=@SupplierComment,Status=@Status WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", HeaderId);
            cmd.Parameters.AddWithValue("@SupplierComment", SupplierComment);
            cmd.Parameters.AddWithValue("@Status", 3);
            try
            {
                con.Open();
                int r = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return RedirectToAction("SupAuditTranisition");
            }
            finally
            {
                con.Close();
            }
             return RedirectToAction("SupAuditTranisition");
        }
        [HttpGet]
        public ActionResult ViewSubAudit(int? id)
        {
            var PurchaserEmail = "";
            var supData = _genericSuppAuditRepository.GetById(id);
            
            SupAuditSummary mm = new SupAuditSummary();
            if(supData != null)
            {
                if(supData.IsEnggMngReq == true)
                {
                    mm.EnggManager = "Satvik Patel";
                }else{
                    mm.EnggManager = "NA";
                }
                if(supData.IsQltyMngReq == true)
                {
                    mm.QualityManager = "Dhiren Panchal";
                }else{
                    mm.QualityManager = "NA";
                }
                mm.SupMasterId = Convert.ToInt32(id);
                mm.ConclusionRemark = supData.ConclusionRemark != null ? supData.ConclusionRemark : "";
                mm.ProdCatName = supData.ProdCatName;
                mm.DocumentNo = supData.DocumentNo;
                mm.RevisionNo = supData.RevisionNo;
                mm.SupplierAddress = supData.SupplierAddress;
                mm.ContactPerson = supData.ContactPerson;
                mm.Email = supData.Email;
                mm.AuditiesName = supData.AuditiesName;
                mm.AuditorName = supData.AuditorName;
                mm.MobileNo = supData.MobileNo;
               
                var Assessment_Date = string.Format("{0:dd-MM-yyyy}", supData.AssessmentDate);
                mm.AssessmentDate = Assessment_Date;
                var SDate = string.Format("{0:dd-MM-yyyy}", supData.SDate);
                mm.sDate = SDate;
            
                var suppname = _genericUserMasterRepository.GetByIdQueryable(s => s.Id.ToString() == supData.SupplierName).UserName;
                mm.SupplierName = suppname != null ? suppname : "";
                var UserList = _genericUserMasterRepository.Find(s => s.Id.ToString() == supData.Purchaser).ToList();
                if (UserList.Count > 0) {
                    var PurchaserName = UserList.FirstOrDefault().UserName != null ? UserList.FirstOrDefault().UserName : "";
                    PurchaserEmail = UserList.FirstOrDefault().EmailID != null ? UserList.FirstOrDefault().EmailID : "";
                    mm.PurchaserEmail = PurchaserEmail;
                    mm.Purchaser = PurchaserName;
                }
            }
            

            var AuditData = _genericSupAuditDetailsRep.Find(s => s.HeaderId == supData.Id).OrderBy(s => s.ClauseName).ToList();
            if (AuditData.Count > 0)
            {
                var groupedData = AuditData
            .GroupBy(a => a.ClauseName)
            .Select(group => new
            {
                ClauseName = group.Key,
                TotalAchieveScore = group.Sum(a => a.AchievedScore),
                TotalMaxScore = group.Where(a=>a.Applicbility == 1).Sum(a => a.MaxScore)

            })
            .ToList();
                if (groupedData.Count > 0)
                {
                    int serialNumber = 1;
                    //var auditSummaryList = new List<AuditSummaryDetail>();
                    List<AuditSummaryDetail> AuditSummaryList = new List<AuditSummaryDetail>();
                    double FinalPercentage; double EachClausePercentage; var Clause_Name = ""; var MaxScoreEachSection = 0;
                    double AchivedScoreTotal = 0; var MaxScoreTotal = 0; double AchivedScoreEachSection;
                    foreach (var item in groupedData)
                    {
                        Clause_Name = _genericsupauditClasueMaster.Find(s => s.Id == item.ClauseName).FirstOrDefault().ClauseName;
                        MaxScoreEachSection = item.TotalMaxScore;
                        AchivedScoreEachSection = Convert.ToDouble(item.TotalAchieveScore);
                        EachClausePercentage = Math.Round((AchivedScoreEachSection / MaxScoreEachSection) * 100,2);

                        MaxScoreTotal = supData.MaxScore;
                        AchivedScoreTotal = supData.AchievedScore;
                        mm.MaxScoreTotal = MaxScoreTotal;
                        mm.AchivedScoreTotal = AchivedScoreTotal;
                        FinalPercentage = Math.Round((AchivedScoreTotal / MaxScoreTotal) * 100,2);
                        mm.FinalPercentage = FinalPercentage;
                        var auditSummaryDetail = new AuditSummaryDetail
                        {
                            serialNumber = serialNumber,
                            Clause_Name = Clause_Name,
                            ClauseId =item.ClauseName,
                            MaxScoreEachSection = MaxScoreEachSection,
                            AchivedScoreEachSection = AchivedScoreEachSection,
                            MaxScoreTotal = MaxScoreTotal,
                            AchivedScoreTotal = AchivedScoreTotal,
                            EachClausePercentage = EachClausePercentage,
                            FinalPercentage = FinalPercentage
                        };
                        AuditSummaryList.Add(auditSummaryDetail);
                        serialNumber++;
                    }
                    mm.AuditSummaryList = AuditSummaryList;
                    

                }
            }
            if (mm.FinalPercentage <= 40) {
                mm.Grade = "Grade - D";
            }else if(mm.FinalPercentage > 40 && mm.FinalPercentage < 60){
                mm.Grade = "Grade - C";
            }
            else if (mm.FinalPercentage >= 60 && mm.FinalPercentage < 80)
            {
                mm.Grade = "Grade - B";
            }else{
                mm.Grade = "Grade - A";
            }

            return View(mm);
        }
        [HttpGet]
        public ActionResult SubmitAudit(int? id)
        {
            var PurchaserEmail = "";
            var supData = _genericSuppAuditRepository.GetById(id);
            
            SupAuditSummary mm = new SupAuditSummary();
            if(supData != null)
            {
                if(supData.IsEnggMngReq == true)
                {
                    mm.EnggManager = "Satvik Patel";
                }else{
                    mm.EnggManager = "NA";
                }
                if(supData.IsQltyMngReq == true)
                {
                    mm.QualityManager = "Dhiren Panchal";
                }else{
                    mm.QualityManager = "NA";
                }
                mm.SupMasterId = Convert.ToInt32(id);
                mm.ConclusionRemark = supData.ConclusionRemark != null ? supData.ConclusionRemark : "";
                mm.ProdCatName = supData.ProdCatName;
                mm.DocumentNo = supData.DocumentNo;
                mm.RevisionNo = supData.RevisionNo;
                mm.SupplierAddress = supData.SupplierAddress;
                mm.ContactPerson = supData.ContactPerson;
                mm.Email = supData.Email;
                mm.AuditiesName = supData.AuditiesName;
                mm.AuditorName = supData.AuditorName;
                mm.MobileNo = supData.MobileNo;
               
                var Assessment_Date = string.Format("{0:dd-MM-yyyy}", supData.AssessmentDate);
                mm.AssessmentDate = Assessment_Date;
                var SDate = string.Format("{0:dd-MM-yyyy}", supData.SDate);
                mm.sDate = SDate;
            
                var suppname = _genericUserMasterRepository.GetByIdQueryable(s => s.Id.ToString() == supData.SupplierName).UserName;
                mm.SupplierName = suppname != null ? suppname : "";
                var UserList = _genericUserMasterRepository.Find(s => s.Id.ToString() == supData.Purchaser).ToList();
                if (UserList.Count > 0) {
                    var PurchaserName = UserList.FirstOrDefault().UserName != null ? UserList.FirstOrDefault().UserName : "";
                    PurchaserEmail = UserList.FirstOrDefault().EmailID != null ? UserList.FirstOrDefault().EmailID : "";
                    mm.PurchaserEmail = PurchaserEmail;
                    mm.Purchaser = PurchaserName;
                }
            }
            

            var AuditData = _genericSupAuditDetailsRep.Find(s => s.HeaderId == supData.Id).OrderBy(s => s.ClauseName).ToList();
            if (AuditData.Count > 0)
            {
                var groupedData = AuditData
            .GroupBy(a => a.ClauseName)
            .Select(group => new
            {
                ClauseName = group.Key,
                TotalAchieveScore = group.Sum(a => a.AchievedScore),
                TotalMaxScore = group.Where(a=>a.Applicbility == 1).Sum(a => a.MaxScore)

            })
            .ToList();
                if (groupedData.Count > 0)
                {
                    int serialNumber = 1;
                    //var auditSummaryList = new List<AuditSummaryDetail>();
                    List<AuditSummaryDetail> AuditSummaryList = new List<AuditSummaryDetail>();
                    double FinalPercentage; double EachClausePercentage; var Clause_Name = ""; var MaxScoreEachSection = 0;
                    double AchivedScoreTotal = 0; var MaxScoreTotal = 0; double AchivedScoreEachSection;
                    foreach (var item in groupedData)
                    {
                        Clause_Name = _genericsupauditClasueMaster.Find(s => s.Id == item.ClauseName).FirstOrDefault().ClauseName;
                        MaxScoreEachSection = item.TotalMaxScore;
                        AchivedScoreEachSection = Convert.ToDouble(item.TotalAchieveScore);
                        EachClausePercentage = Math.Round((AchivedScoreEachSection / MaxScoreEachSection) * 100,2);

                        MaxScoreTotal = supData.MaxScore;
                        AchivedScoreTotal = supData.AchievedScore;
                        mm.MaxScoreTotal = MaxScoreTotal;
                        mm.AchivedScoreTotal = AchivedScoreTotal;
                        FinalPercentage = Math.Round((AchivedScoreTotal / MaxScoreTotal) * 100,2);
                        mm.FinalPercentage = FinalPercentage;
                        var auditSummaryDetail = new AuditSummaryDetail
                        {
                            serialNumber = serialNumber,
                            Clause_Name = Clause_Name,
                            ClauseId =item.ClauseName,
                            MaxScoreEachSection = MaxScoreEachSection,
                            AchivedScoreEachSection = AchivedScoreEachSection,
                            MaxScoreTotal = MaxScoreTotal,
                            AchivedScoreTotal = AchivedScoreTotal,
                            EachClausePercentage = EachClausePercentage,
                            FinalPercentage = FinalPercentage
                        };
                        AuditSummaryList.Add(auditSummaryDetail);
                        serialNumber++;
                    }
                    mm.AuditSummaryList = AuditSummaryList;
                    

                }
            }
            if (mm.FinalPercentage <= 40) {
                mm.Grade = "Grade - D";
            }else if(mm.FinalPercentage > 40 && mm.FinalPercentage < 60){
                mm.Grade = "Grade - C";
            }
            else if (mm.FinalPercentage >= 60 && mm.FinalPercentage < 80)
            {
                mm.Grade = "Grade - B";
            }else{
                mm.Grade = "Grade - A";
            }

            return View(mm);
        }
        [HttpPost]
        public ActionResult SubmitAudit(SupAuditSummary mm) 
        {
           
            SupplierAuditMasters sm = new SupplierAuditMasters();
             var supData = _genericSuppAuditRepository.Find(s => s.Id == mm.Id).FirstOrDefault();
                supData.ConclusionRemark = mm.ConclusionRemark;
                supData.ClauseTotalPercentage = mm.FinalPercentage.ToString();
                supData.Grade = mm.Grade;
                supData.Status = 2;  // submitted to Supplier
            _genericSuppAuditRepository.Update(supData);
            _genericSuppAuditRepository.Save();
            if(mm.AuditSummaryList != null){
                if(mm.AuditSummaryList.Count > 0){
                    foreach (var item in mm.AuditSummaryList){
                        if (item.Id == 0)
                        {
                            var supTransitionData = new SupAuditTransition
                            {
                                SupMasterId = mm.SupMasterId,
                                ClauseId=Convert.ToInt32(item.ClauseId),
                                Clause_Name = item.Clause_Name,
                                MaxScoreEachSection = item.MaxScoreEachSection,
                                AchivedScoreEachSection = item.AchivedScoreEachSection.ToString(),
                                EachClausePercentage = item.EachClausePercentage.ToString(),
                                CreatedBy = Session["UserName"].ToString(),
                                CreatedDate = DateTime.Now
                            };
                            _SupAuditTransition.Insert(supTransitionData);
                            _SupAuditTransition.Save();
                        }
                        else
                            {
                                var supTransitionData = new SupAuditTransition
                                {
                                    Id = item.Id,
                                    SupMasterId = mm.SupMasterId,
                                    ClauseId=Convert.ToInt32(item.ClauseId),
                                    Clause_Name = item.Clause_Name,
                                    MaxScoreEachSection = item.MaxScoreEachSection,
                                    AchivedScoreEachSection = item.AchivedScoreEachSection.ToString(),
                                    EachClausePercentage = item.EachClausePercentage.ToString(),
                                    UpdatedBy = Session["UserName"].ToString(),
                                    UpdatedDate = DateTime.Now
                                };
                                _SupAuditTransition.Update(supTransitionData);
                                _SupAuditTransition.Save();
                            }
                    }
                }
            }
            string emailBody = GenerateEmailBody(mm);
            return RedirectToAction("Index");
        }
        public string GenerateEmailBody(SupAuditSummary mm)
        {
            var sb = new StringBuilder();
            string baseUrl = $"{Request.Url.Scheme}://{Request.Url.Authority}";
            string LogoimagePath = Url.Content("~/Content/Images/gmmLogo.png");
            string LogoImageUrl = $"{baseUrl}{LogoimagePath}";
            string CircleimagePath = Url.Content("~/Content/Images/SmallCricle.png");
            string CircleImageUrl = $"{baseUrl}{CircleimagePath}";
            sb.Append("<html>");
            sb.Append("<head>");
            sb.Append("<style>");
            sb.Append("</style>");
            sb.Append("</head>");
            sb.Append("<body>");
            sb.Append("<table border='1' cellpadding='5' cellspacing='0'>");
            sb.Append("<tr>");
            sb.Append("<td rowspan='3' style='text-align: center; vertical-align: middle;'>");
            sb.Append($"<img src='{LogoImageUrl}' alt='Logo' style='max-width: 100%; height: auto; display: block; margin: auto;' />");
            sb.Append("</td>");
            sb.Append("<td rowspan='3'colspan='3' style='text-align: center;'><h2>Supplier Audit Form</h2></td>");
            sb.Append("<td colspan='2'>"); // Start of the third column cell that spans 3 rows

           

            sb.Append("<strong>Document Number : </strong>");
            sb.Append(HttpUtility.HtmlEncode(mm.DocumentNo));
            sb.Append("<br/>");
            sb.Append("<strong>Revision Number : </strong>");
            sb.Append(HttpUtility.HtmlEncode(mm.RevisionNo));
            sb.Append("<br/>");
            sb.Append("<strong>Date :</strong>");
            sb.Append(HttpUtility.HtmlEncode(mm.sDate));
            

            sb.Append("</td>");
            sb.Append("</tr>"); // Close the first row

            sb.Append("<tr><td></td></tr>");
            sb.Append("<tr><td></td></tr>");
      
            sb.Append("<tr>");
            
            sb.Append("<td><strong>Supplier Name :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.SupplierName) +"</td>");
            sb.Append("<td><strong>Supplier's Address :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.SupplierAddress) +"</td>");
            sb.Append("<td><strong>Date of Assessment :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.AssessmentDate) +"</td>");
            sb.Append("</tr>");
          
            sb.Append("<tr>");
            
            sb.Append("<td><strong>Overall Contact Person :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.ContactPerson) +"</td>");
            sb.Append("<td><strong>Email :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.Email) +"</td>");
            sb.Append("<td><strong>Phone Number :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.MobileNo) +"</td>");
            sb.Append("</tr>");
            
            sb.Append("<tr>");
            
             sb.Append("<td><strong>Product Category :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.ProdCatName) +"</td>");
             sb.Append("<td><strong>Purchaser :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.Purchaser) +"</td>");
             sb.Append("<td><strong>Audities Name :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.AuditiesName) +"</td>");
            sb.Append("</tr>");

            sb.Append("<tr>");
            
            sb.Append("<td><strong>Auditor Name :</strong></td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.AuditorName) +"</td>");
            sb.Append("<td colspan='4'></td>");
            sb.Append("</tr>");
            
            sb.Append("<tr>");
            sb.Append("<td colspan='6' style='text-align: center;'><h3>Details of Sectionwise Score Achieved by Supplier</h3></td>");
            sb.Append("</tr>");
            
            sb.Append("<tr>");
            sb.Append("<th>Sr No.</th>");
            sb.Append("<th>Section</th>");
            
            sb.Append("<th colspan='2'>Max Score Each Section</th>");
            sb.Append("<th>Actual Score Each Section</th>");
            sb.Append("<th>% Actual Each Section</th>");
            sb.Append("<th></th>");
            sb.Append("</tr>");

           
            // Add rows from the list
            foreach (var item in mm.AuditSummaryList)
            {
                sb.Append("<tr>");
                sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(item.serialNumber) + "</td>");
                sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(item.Clause_Name) + "</td>");
                sb.Append("<td colspan='2' style='text-align: center;'>" + HttpUtility.HtmlEncode(item.MaxScoreEachSection) + "</td>");
                sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(item.AchivedScoreEachSection) + "</td>");
                if (item.EachClausePercentage <= 40)
                {
                    sb.Append("<td style='text-align: center; background-color: red;'>" + HttpUtility.HtmlEncode(item.EachClausePercentage) + "%</td>");
                }
                else if (item.EachClausePercentage > 40 && item.EachClausePercentage < 60) {
                    sb.Append("<td style='text-align: center; background-color: yellow;'>" + HttpUtility.HtmlEncode(item.EachClausePercentage) + "%</td>");
                }
                else if (item.EachClausePercentage >= 60 && item.EachClausePercentage < 80)
                {
                    sb.Append("<td style='text-align: center; background-color: lightgreen;'>" + HttpUtility.HtmlEncode(item.EachClausePercentage) + "%</td>");
                }
                else
                {
                    sb.Append("<td style='text-align: center;background-color: green;'>" + HttpUtility.HtmlEncode(item.EachClausePercentage) + "%</td>");
                }
                

                sb.Append("</tr>");
            }
            string GradeVal = "", SupplierClass="";
            sb.Append("<tr>");
            sb.Append("<td colspan='2' style='text-align: center;'><strong>OverAll Score</strong></td>");
            sb.Append("<td colspan='2' style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.MaxScoreTotal) + "</td>");
            sb.Append("<td style='text-align: center;'>" + HttpUtility.HtmlEncode(mm.AchivedScoreTotal) + "</td>");
            if (mm.FinalPercentage <= 40)
            {
                sb.Append("<td style='text-align: center; background-color: red;'>" + HttpUtility.HtmlEncode(mm.FinalPercentage) + "%</td>");
                GradeVal = "D";
                SupplierClass = "Rejected";
            }
            else if (mm.FinalPercentage > 40 && mm.FinalPercentage < 60)
            {
                sb.Append("<td style='text-align: center; background-color: yellow;'>" + HttpUtility.HtmlEncode(mm.FinalPercentage) + "%</td>");
                GradeVal = "C";
                SupplierClass = "Interim Approval";
            }
            else if (mm.FinalPercentage >= 60 && mm.FinalPercentage < 80)
            {
                sb.Append("<td style='text-align: center; background-color: lightgreen;'>" + HttpUtility.HtmlEncode(mm.FinalPercentage) + "%</td>");
                GradeVal = "B";
                 SupplierClass = "Approved Supplier";
            }
            else
            {
                sb.Append("<td style='text-align: center;background-color: green;'>" + HttpUtility.HtmlEncode(mm.FinalPercentage) + "%</td>");
                GradeVal = "A";
                SupplierClass = "Best In Class Supplier";
            }
               
            sb.Append("</tr>");

            

            
            
            sb.Append("<tr>");
            sb.Append("<td colspan='6'>");
            sb.Append("<div style='text-align: center;'><strong><h3>Conclusion of the Audit </h3></strong></div>");
            sb.Append("<strong>Grade :</strong> " + GradeVal + "<br><br>");
            sb.Append("<strong>Class :</strong> " + SupplierClass + "<br><br>");
            sb.Append("<strong>Remark :</strong> " + mm.ConclusionRemark + "<br><br>");
            sb.Append("</td>"); 
            sb.Append("</tr>");

                        //sb.Append("<tr>");
                        //sb.Append("<td style='text-align: center; vertical-align: middle;'>");
                        //sb.Append($"<img src='{CircleImageUrl}' alt='Logo' style='max-width: 100%; height: auto; display: block; margin: auto;' />");
                        //sb.Append("</td>");
                        //sb.Append("<td colspan='2' style='background-color: green; text-align: center; vertical-align: middle;'><strong>Best in Class Supplier</strong></td>");
                        //sb.Append("<td style='background-color: lightgreen; text-align: center; vertical-align: middle;'><strong>Approved Supplier</strong> </td>");
                        //sb.Append("<td style='background-color: yellow; text-align: center; vertical-align: middle;'><strong>Interim Approval</strong> </td>");
                        //sb.Append("<td style='background-color: red; text-align: center; vertical-align: middle;'><strong>Rejected</strong> </td>");
                        //sb.Append("</tr>");


            sb.Append("<tr>");
            sb.Append("<td colspan='6' style='text-align: center;font-weight: bold''>Acceptance Criteria Guideline for Supplier (New or Existing):-</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='background-color: green;'><strong>Grade A</strong> </td>");
            sb.Append("<td style='background-color: green;' colspan='2'><strong>Best In Class Supplier</strong> </td>");
            sb.Append("<td style='background-color: green;' colspan='3'><strong>Minimum approval limit 80% for Best in Class Supplier</strong></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='background-color: lightgreen;'><strong>Grade B</strong> </td>");
            sb.Append("<td style='background-color: lightgreen;' colspan='2'><strong>Approved Supplier</strong> </td>");
            sb.Append("<td style='background-color: lightgreen;' colspan='3'><strong>Minimum Approval Limit. Approve only when each section actual score is >= 60%. N.A. is exclusion.</strong> </td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='background-color: yellow;'><strong>Grade C</strong> </td>");
            sb.Append("<td style='background-color: yellow;' colspan='2'><strong>Interim Approval</strong>  </td>");
            sb.Append("<td style='background-color: yellow;' colspan='3'><strong>Interim Approval for 3 months if overall actual score is > 40%</strong> </td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='background-color: red;'><strong>Grade D</strong></td>");
            sb.Append("<td style='background-color: red;' colspan='2'><strong>Rejected</strong> </td>");
            sb.Append("<td style='background-color: red;' colspan='3'><strong>Rejected if overall actual score is < 40% </strong> </td>");
            sb.Append("</tr>");
           
            sb.Append("<tr>");
            sb.Append("<td colspan='6' style='text-align: center;'><h3>Assessment Completed and approved By</h3></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='text-align: center;width: 25%;'><h3>Supplier Quality Assurance</h3></td>");
            sb.Append("<td style='text-align: center;width: 25%;'><h3>Procurement Manager </h3></td>");
            sb.Append("<td colspan='2' style='text-align: center;width: 25%;'><h3>Engineering / Manufacturing Manager (If Required)</h3></td>");
            sb.Append("<td colspan='2' style='text-align: center;width: 25%;'><h3>Quality Manager (If Required)</h3></td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='width: 25%;'><div style='margin-bottom: 10px;'>Name : Krunal Bhatt</div><div style='margin-bottom: 5px;'>Signature : </div></td>");
            sb.Append("<td style='width: 25%;'><div style='margin-bottom: 10px;'>Name : Sandip Kachhia</div><div style='margin-bottom: 5px;'>Signature : </div></td>");
            sb.Append("<td style='width: 25%;' colspan='2'><div style='margin-bottom: 10px;'>Name : "+ mm.EnggManager+" </div><div style='margin-bottom: 5px;'>Signature : </div></td>");
            sb.Append("<td style='width: 25%;' colspan='2'><div style='margin-bottom: 10px;'>Name : "+ mm.QualityManager+" </div><div style='margin-bottom: 5px;'>Signature : </div></td>");
            sb.Append("</tr>");
            sb.Append("</table>");
            sb.Append("</body>");
            sb.Append("</html>");

            return sb.ToString();
        }
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var mm = _genericSuppAuditRepository.GetById(id);
            if (mm == null)
            {
                return HttpNotFound();
            }
            var suppname = _genericUserMasterRepository.GetByIdQueryable(s => s.Id.ToString() == mm.SupplierName).UserName;
            var PurchaserName = _genericUserMasterRepository.GetByIdQueryable(s => s.Id.ToString() == mm.Purchaser).UserName;
            mm.SupplierName = suppname != null ? suppname : "";
            mm.Purchaser = PurchaserName != null ? PurchaserName : "";
            return View(mm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var mm = _genericSuppAuditRepository.GetById(id);
            mm.IsDelete = true;
            mm.UpdatedBy = Session["UserID"].ToString();
            mm.UpdatedDate = DateTime.Now;
            _genericSuppAuditRepository.Update(mm);
            _genericSuppAuditRepository.Save();
            this.AddNotification("Supplier Audit deleted Successfully !", "Info");
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Index()
        {
            string LogginId = Session["ID"].ToString();
            int sRoleId = Convert.ToInt32(Session["RoleID"]);
            ViewBag.RoleId = sRoleId;
            List<SupplierAuditMasters> result  = new List<SupplierAuditMasters>();;
           
            if (sRoleId == 1 || sRoleId == 6)
            {
                // For Auditor
                result = _genericSuppAuditRepository.GetAllQueryable(s => s.IsDelete == false).OrderByDescending(s=>s.Id).ToList();
                if (result.Count() > 0) 
                {
                    foreach (var r in result)
                    {
                            var suppname = _genericUserMasterRepository.GetByIdQueryable(s => s.Id.ToString() == r.SupplierName).UserName;
                            var PurchaserName = _genericUserMasterRepository.GetByIdQueryable(s => s.Id.ToString() == r.Purchaser).UserName;
                            suppname = suppname != null ? suppname : "";
                            PurchaserName = PurchaserName != null ? PurchaserName : "";
                            r.SupplierName = suppname;
                            r.Purchaser = PurchaserName;
                    }
                }
                 
            }
            else
            {
                
                result = new List<SupplierAuditMasters>(); // Return an empty list or fetch appropriate data based on the role
            }

            return View(result);
            
        }
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var EMMaster = _genericSuppAuditRepository.Find(s => s.Id == id).FirstOrDefault();
           
            if (EMMaster == null)
            {
                return HttpNotFound();
            }
           
            ViewBag.SupplierList = _dropDownCollection.SupplierListForAudit();
            ViewBag.PurchaserList = _dropDownCollection.PurchaserListForAudit();
            return View(EMMaster);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SupplierAuditMasters mm, int id)
        {

            if (ModelState.IsValid)
            {
                var data = _genericSuppAuditRepository.Find(s => s.Id == id).FirstOrDefault();
                data.SupplierName = mm.SupplierName;
                data.ProdCatName = mm.ProdCatName;
                data.AssessmentDate = mm.AssessmentDate;
                data.ContactPerson = mm.ContactPerson;
                data.Email = mm.Email;
                data.SupplierAddress = mm.SupplierAddress;
                data.MobileNo = mm.MobileNo;
                data.Purchaser = mm.Purchaser;
                data.AuditiesName = mm.AuditiesName;
                data.AuditorName = mm.AuditorName;
                data.DocumentNo = mm.DocumentNo;
                data.RevisionNo = mm.RevisionNo;
                data.SDate = mm.SDate;
                data.AuditorComment = mm.AuditorComment;
                data.UpdatedBy = Session["UserID"].ToString();
                data.UpdatedDate = DateTime.Now;
                data.IsDelete = false;
                data.IsEnggMngReq = mm.IsEnggMngReq;
                data.IsQltyMngReq = mm.IsQltyMngReq;
                _genericSuppAuditRepository.Update(data);
                _genericSuppAuditRepository.Save();
                this.AddNotification("Record Updated Successfully!!", "Info");
                return RedirectToAction("Edit", new { HeaderId = id });
            }
            else
            {
                ViewBag.SupplierList = _dropDownCollection.SupplierListForAudit();
                ViewBag.PurchaserList = _dropDownCollection.PurchaserListForAudit();
                return View(mm);
            }
        }
       
        [HttpGet]
        public ActionResult EditDetails(int HeaderId)
        {
           
            ViewBag.LastHeaderId = HeaderId;
            return RedirectToAction("AuditDetailsAdd", new { HeaderId = HeaderId });
            //ViewBag.LastHeaderId = HeaderId;
            //var data = _genericSupAuditDetailsRep.GetAllQueryable(s => s.HeaderId == HeaderId).ToList();
            //if (data.Count == 0)
            //{
            //    return RedirectToAction("AuditDetailsAdd", new { HeaderId = HeaderId });
               
            //}
            //else {
            //    return View(data);
            //}
            
        }
        [HttpGet]
        public ActionResult AuditDetailsAdd(int HeaderId) 
        {
            //ViewBag.LastHeaderId = HeaderId;
            //var result = _genericAuditDetailepository.GetAllQueryable(s => s.Status == true).OrderBy(s => s.ClauseName).ToList();
            //return View(result);

            ViewBag.LastHeaderId = HeaderId;
            var result = _genericAuditDetailepository.GetAllQueryable(s => s.Status == true).OrderBy(s => s.ClauseName).ThenBy(s=>s.ClauseTag).ToList();
            foreach (var i in result) {
                var Userdata = _genericSupAuditDetailsRep.GetAllQueryable(s => s.HeaderId == HeaderId && s.ClauseName == i.ClauseName && s.ClauseTag.Trim() == i.ClauseTag.Trim() && s.Description.Trim() == i.Description.Trim() && s.EvaluationCritera.Trim() == i.EvaluationCritera.Trim()).ToList();
                if (Userdata.Count > 0) {
                    i.MaxScore = Userdata.FirstOrDefault().MaxScore != null ? Userdata.FirstOrDefault().MaxScore : 0;
                    i.AchievedScore = Userdata.FirstOrDefault().AchievedScore;
                    i.Applicbility = Userdata.FirstOrDefault().Applicbility;
                    i.Remark = Userdata.FirstOrDefault().Remark != null ? Userdata.FirstOrDefault().Remark : "";
                }
            }
            return View(result);
        }
        [HttpPost]
        public ActionResult EditDetails(List<AuditClauseDetail> details, int? LastHeaderId, FormCollection form)
        {
            List<Tuple<string, string, string>> subTotalsList = new List<Tuple<string, string, string>>();

            // Iterate through form keys to extract subTotalAchievedScore and subTotalMaxScore
            foreach (var key in form.AllKeys)
            {
                if (key.StartsWith("SubTotalAchievedClause_"))
                {
                    var clauseNo = key.Replace("SubTotalAchievedClause_", "");
                    var subTotalAchievedScore = form[key];

                    // Find or create tuple for this clauseNo and update subTotalAchievedScore
                    var existingTuple = subTotalsList.FirstOrDefault(t => t.Item1 == clauseNo);

                    if (existingTuple != null)
                    {
                        // Update existing tuple with subTotalAchievedScore
                        var updatedTuple = Tuple.Create(existingTuple.Item1, subTotalAchievedScore, existingTuple.Item3);
                        subTotalsList.Remove(existingTuple);
                        subTotalsList.Add(updatedTuple);
                    }
                    else
                    {
                        // Create new tuple and add to the list
                        var newTuple = Tuple.Create(clauseNo, subTotalAchievedScore, "");
                        subTotalsList.Add(newTuple);
                    }
                }
                else if (key.StartsWith("SubTotalMaxScore_"))
                {
                    var clauseNo = key.Replace("SubTotalMaxScore_", "");
                    var subTotalMaxScore = form[key];

                    // Find or create tuple for this clauseNo and update subTotalMaxScore
                    var existingTuple = subTotalsList.FirstOrDefault(t => t.Item1 == clauseNo);

                    if (existingTuple != null)
                    {
                        // Update existing tuple with subTotalMaxScore
                        var updatedTuple = Tuple.Create(existingTuple.Item1, existingTuple.Item2, subTotalMaxScore);
                        subTotalsList.Remove(existingTuple);
                        subTotalsList.Add(updatedTuple);
                    }
                    else
                    {
                        // Create new tuple and add to the list
                        var newTuple = Tuple.Create(clauseNo, "", subTotalMaxScore);
                        subTotalsList.Add(newTuple);
                    }
                }
            }

            int? headerId = LastHeaderId.GetValueOrDefault();
            foreach (var tuple in subTotalsList)
            {
                int clauseNo = Convert.ToInt32(tuple.Item1);
               

                // Fetch the existing record from the repository
                var existingRecord = _genericSupSubTotalRep.Find(s => s.HeaderId == headerId && s.ClauseName == clauseNo).FirstOrDefault();

                if (existingRecord != null)
                {
                    // Update the existing entity
                    existingRecord.SubTotalAcheivedScore = Convert.ToInt32(tuple.Item2);
                    existingRecord.SubTotalMaxScore = Convert.ToInt32(tuple.Item3);
                    existingRecord.UpdatedDate = DateTime.Now;
                    existingRecord.UpdatedBy = Session["UserID"].ToString();

                    // Update using repository
                    _genericSupSubTotalRep.Update(existingRecord);
                }
                else {
                    SupSubTotal mm = new SupSubTotal();
                    mm.HeaderId = headerId;
                    mm.ClauseName = clauseNo;
                    mm.SubTotalAcheivedScore = Convert.ToInt32(tuple.Item2);
                    mm.SubTotalMaxScore = Convert.ToInt32(tuple.Item3);
                    mm.CreaetdDate = DateTime.Now;
                    mm.CreatedBy = Session["UserID"].ToString();
                    _genericSupSubTotalRep.Insert(mm);
                }
               
                
            }
            _genericSupSubTotalRep.Save();


            var totalAchiveScore = form["TotAchiveScore"];
            var totalMaxScore = form["totalMaxScore"];
            int TotalAchiveScore = totalAchiveScore != "" ? Convert.ToInt32(totalAchiveScore) : 0;
            int TotalMaxScore = totalMaxScore != "" ? Convert.ToInt32(totalMaxScore) : 0;
            foreach (var item in details)
            {
                // Perform insert operation for each AuditClauseDetail
                var existingEntity = _genericSupAuditDetailsRep.GetAllQueryable(s=>s.HeaderId == headerId && s.ClauseName == item.ClauseName && s.ClauseTag == item.ClauseTag && s.Description.Trim() == item.Description.Trim() && s.EvaluationCritera.Trim() == item.EvaluationCritera.Trim()).FirstOrDefault();
                if (existingEntity != null)
                {
                    existingEntity.ClauseName = item.ClauseName;
                    existingEntity.ClauseTag = item.ClauseTag;
                    existingEntity.HeaderId = LastHeaderId;
                    existingEntity.MaxScore = item.MaxScore;
                    existingEntity.AchievedScore = item.AchievedScore;
                    existingEntity.Applicbility = item.Applicbility;
                    existingEntity.Remark = item.Remark != null ? item.Remark : "";
                    existingEntity.UpdatedBy=Session["UserID"].ToString();
                    existingEntity.UpdatedDate =  DateTime.Now;
                    // Call the repository's update method
                    _genericSupAuditDetailsRep.Update(existingEntity);
                }
                else {
                    var clauseDetail = new SupAuditDetail
                    {
                        //Id = item.Id,
                        HeaderId = LastHeaderId,
                        ClauseName = item.ClauseName,
                        ClauseTag = item.ClauseTag,
                        Description = item.Description,
                        EvaluationCritera = item.EvaluationCritera,
                        MaxScore = item.MaxScore,
                        AchievedScore = item.AchievedScore,
                        Applicbility = item.Applicbility,
                        Remark = item.Remark != null ? item.Remark : "",
                        CreatedBy=Session["UserID"].ToString(),
                        CreatedDate = DateTime.Now,
                    };

                    _genericSupAuditDetailsRep.Insert(clauseDetail);
                }
                
               
            }
            _genericSupAuditDetailsRep.Save();
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
            SqlCommand cmd = new SqlCommand("UPDATE SupplierAuditMasters SET MaxScore = @MaxScore, AchievedScore = @AchievedScore,Status=@Status WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", LastHeaderId);
            cmd.Parameters.AddWithValue("@MaxScore", TotalMaxScore);
            cmd.Parameters.AddWithValue("@AchievedScore", TotalAchiveScore);
            cmd.Parameters.AddWithValue("@Status", 1);
            try
            {
                con.Open();
                int r = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index");
            }
            finally
            {
                con.Close();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Create()
        {
            int? SRoleId = Convert.ToInt32(Session["RoleID"].ToString());
            ViewBag.SupplierList = _dropDownCollection.SupplierListForAudit();
            ViewBag.PurchaserList = _dropDownCollection.PurchaserListForAudit();
            return View();
        }
        [HttpPost]
        public ActionResult Create(SupplierAuditMasters mm) 
        {
            if (ModelState.IsValid)
            {
                    mm.CreatedBy =  Session["UserID"].ToString();
                    mm.CreatedDate = DateTime.Now;
                    mm.IsDelete = false;
                    mm.Status = 0;
                    _genericSuppAuditRepository.Insert(mm);
                    _genericSuppAuditRepository.Save();
                    this.AddNotification("Audit Header Created Successfully!!", "Success");
                    return RedirectToAction("Index");
            }
            else
            {
                ViewBag.SupplierList = _dropDownCollection.SupplierListForAudit();
                ViewBag.PurchaserList = _dropDownCollection.PurchaserListForAudit();
                this.AddNotification("Invalid Input", "Error");
            }
            return View(mm);
        }
        [HttpPost]
        public ActionResult AddDetails(int id)
        {

            return RedirectToAction("EditDetails", new { HeaderId  = id});
           
        }
        [HttpPost]
        public ActionResult AddAuditDetails(List<AuditClauseDetail> details, int? LastHeaderId, FormCollection form)
        {
            
            //foreach (var key in form.AllKeys.Where(k => k.StartsWith("SubTotalAchievedClause_")))
            //{
            //    var clauseNo = key.Replace("SubTotalAchievedClause_", "");
            //    var subTotalAchievedScore = form[key];
               
            //}
            //foreach (var key in form.AllKeys.Where(k => k.StartsWith("SubTotalMaxScore_")))
            //{
            //    var clauseNo = key.Replace("SubTotalMaxScore_", "");
            //    var subTotalMaxScore = form[key];
            //}

            List<Tuple<string, string, string>> subTotalsList = new List<Tuple<string, string, string>>();

            // Iterate through form keys to extract subTotalAchievedScore and subTotalMaxScore
            foreach (var key in form.AllKeys)
            {
                if (key.StartsWith("SubTotalAchievedClause_"))
                {
                    var clauseNo = key.Replace("SubTotalAchievedClause_", "");
                    var subTotalAchievedScore = form[key];

                    // Find or create tuple for this clauseNo and update subTotalAchievedScore
                    var existingTuple = subTotalsList.FirstOrDefault(t => t.Item1 == clauseNo);

                    if (existingTuple != null)
                    {
                        // Update existing tuple with subTotalAchievedScore
                        var updatedTuple = Tuple.Create(existingTuple.Item1, subTotalAchievedScore, existingTuple.Item3);
                        subTotalsList.Remove(existingTuple);
                        subTotalsList.Add(updatedTuple);
                    }
                    else
                    {
                        // Create new tuple and add to the list
                        var newTuple = Tuple.Create(clauseNo, subTotalAchievedScore, "");
                        subTotalsList.Add(newTuple);
                    }
                }
                else if (key.StartsWith("SubTotalMaxScore_"))
                {
                    var clauseNo = key.Replace("SubTotalMaxScore_", "");
                    var subTotalMaxScore = form[key];

                    // Find or create tuple for this clauseNo and update subTotalMaxScore
                    var existingTuple = subTotalsList.FirstOrDefault(t => t.Item1 == clauseNo);

                    if (existingTuple != null)
                    {
                        // Update existing tuple with subTotalMaxScore
                        var updatedTuple = Tuple.Create(existingTuple.Item1, existingTuple.Item2, subTotalMaxScore);
                        subTotalsList.Remove(existingTuple);
                        subTotalsList.Add(updatedTuple);
                    }
                    else
                    {
                        // Create new tuple and add to the list
                        var newTuple = Tuple.Create(clauseNo, "", subTotalMaxScore);
                        subTotalsList.Add(newTuple);
                    }
                }
            }


            foreach (var tuple in subTotalsList)
            {
                var singleRecord = new SupSubTotal
                {
                    HeaderId = LastHeaderId,
                    ClauseName = Convert.ToInt32(tuple.Item1),
                    SubTotalAcheivedScore = Convert.ToInt32(tuple.Item2),
                    SubTotalMaxScore = Convert.ToInt32(tuple.Item3),
                    CreaetdDate = DateTime.Now,
                    CreatedBy = Session["UserID"].ToString()
                };

                _genericSupSubTotalRep.Insert(singleRecord);
                _genericSupSubTotalRep.Save();
            }
               
            

            var totalAchiveScore = form["TotAchiveScore"];
            var totalMaxScore = form["totalMaxScore"];
            int TotalAchiveScore = totalAchiveScore != "" ? Convert.ToInt32(totalAchiveScore) : 0;
            int TotalMaxScore = totalMaxScore != "" ? Convert.ToInt32(totalMaxScore) : 0;
            
            foreach (var item in details)
            {
                // Perform insert operation for each AuditClauseDetail
                var clauseDetail = new SupAuditDetail
                {
                    HeaderId = LastHeaderId,
                    ClauseName = item.ClauseName,
                    Description = item.Description,
                    EvaluationCritera = item.EvaluationCritera,
                    MaxScore = item.MaxScore,
                    AchievedScore = item.AchievedScore,
                    Applicbility = item.Applicbility,
                    Remark = item.Remark,
                    
                };
                _genericSupAuditDetailsRep.Insert(clauseDetail);
                _genericSupAuditDetailsRep.Save();
            }
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ToString());
            SqlCommand cmd = new SqlCommand("UPDATE SupplierAuditMasters SET MaxScore = @MaxScore, AchievedScore = @AchievedScore, Status=@Status WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", LastHeaderId);
            cmd.Parameters.AddWithValue("@MaxScore", TotalMaxScore);
            cmd.Parameters.AddWithValue("@AchievedScore", TotalAchiveScore);
            cmd.Parameters.AddWithValue("@Status", 1);
            try
            {
                con.Open();
                int r = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index");
            }
            finally
            {
                con.Close();
            }
            return RedirectToAction("Index");
        }
     
        [HttpGet]
        public ActionResult GetSupplierDetails(int id)
        {

            var SupplerData = _genericUserMasterRepository.Find(s => s.Id == id).FirstOrDefault();
            var Add1 = SupplerData.Address1 != null ? SupplerData.Address1.Replace(",","") : "";
            var Add2 = SupplerData.Address2 != null ? SupplerData.Address2.Replace(",", "") : "";
            var Add3 = SupplerData.Address3 != null ? SupplerData.Address3.Replace(",", "") : "";
            var Add4 = SupplerData.Address4 != null ? SupplerData.Address4.Replace(",", "") : "";
            var zipcode = SupplerData.ZipCode != null ? SupplerData.ZipCode.Replace(",", "") : "";
            var city = SupplerData.City != null ? SupplerData.City.Replace(",", "") : "";
            var state = SupplerData.State != null ? SupplerData.State.Replace(",", "") : "";
            var country = SupplerData.Country != null ? SupplerData.Country.Replace(",", "") : "";
            var email = SupplerData.EmailID != null ? SupplerData.EmailID : "";
            zipcode = (zipcode == null || zipcode == "NULL") ? "" : zipcode;
            Add1 = (Add1 == null || Add1 == "NULL") ? "" : Add1;
            Add2 = (Add2 == null || Add2 == "NULL") ? "" : Add2;
            Add3 = (Add3 == null || Add3 == "NULL") ? "" : Add3;
            Add4 = (Add4 == null || Add4 == "NULL") ? "" : Add4;
            city = (city == null || city == "NULL") ? "" : city;
            state = (state == null || state == "NULL") ? "" : state;
            country = (country == null || country == "NULL") ? "" : country;
            email = (email == null || email == "NULL") ? "" : email; 
            var Address = Add1 + "," + Add2 + "," + Add3 + "," + Add4 + "," + city + "," + state + " " +zipcode + ","+ country;
            if (SupplerData == null)
            {
                return Json(new { Data = new { AddressData = "", EmailData = "" } }, JsonRequestBehavior.AllowGet);
            }
            else {
                return Json(new { Data = new { AddressData = Address, EmailData = email } }, JsonRequestBehavior.AllowGet);
            }
            //return Json(SupplerData, JsonRequestBehavior.AllowGet);
        }
        
    }
}