using SUP_CORE.DTO;
using SUP_DAL.EFContextProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Data.Entity;
using SUP_CORE.EFModel;
using SUP_CORE.EFModelViews;

namespace SupplierPortal.CustomeAttribute
{
    public class DropDownCollection
    {
        private readonly SupplierDbContext _db;
        public DropDownCollection(SupplierDbContext DbContext)
        {
            this._db = DbContext;
        }

        #region Dashboard - Insepction Call by Engg
        public int GetCurrentMonthlCallsCountByEngg(string action, string EngineerId)
        {
            var actionParam = new SqlParameter("@Action", action);
            var enggParam = new SqlParameter("@EngineerId", EngineerId);

            int? count = _db.Database
                .SqlQuery<int?>("EXEC sp_GetCurrentMonthlCallsCountByEngg @Action,@EngineerId", actionParam, enggParam)
                .FirstOrDefault();

            return count ?? 0; // return 0 if null
        }
        public int? GetEnggCallsByStatus(DateTime? fromDate, DateTime? toDate, string action)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);
            var actionParam = new SqlParameter("@Action", action);

            int? count = _db.Database
                .SqlQuery<int?>("EXEC sp_GetEnggCallsCountByStatus @FromDate, @ToDate, @Action",
                                fromParam, toParam, actionParam)
                .FirstOrDefault();

            return count ?? 0; // return 0 instead of null if you want a safe default
        }
        public int? GetCallsByEngineer(DateTime? fromDate, DateTime? toDate, string action, string EngineerId)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);
            var actionParam = new SqlParameter("@Action", action);
            var EnggParam = new SqlParameter("@EngineerId", EngineerId);
            int? count = _db.Database
                .SqlQuery<int?>("EXEC sp_GetCallsCountByEngineer @FromDate, @ToDate, @Action,@EngineerId",
                                fromParam, toParam, actionParam, EnggParam)
                .FirstOrDefault();

            return count ?? 0; // return 0 instead of null if you want a safe default
        }
        public int GetEnggCurrentMonthlCallsCount(string action)
        {
            var actionParam = new SqlParameter("@Action", action);

            int? count = _db.Database
                .SqlQuery<int?>("EXEC sp_GetEnggCurrentMonthlCallsCount @Action", actionParam)
                .FirstOrDefault();

            return count ?? 0; // return 0 if null
        }
        public SelectList GetEngineerList()
        {
            return new SelectList(_db.UserMasters.Where(s => s.IsDelete == false && s.Active == true && s.RoleId == 7).Distinct(), "ENGId", "UserName");
        }

        #endregion


        #region InspAnalysis By Supplier
        public decimal GetAvgAgingDaysCurrentMonthBySupplier(string SupplierId)
        {
            var supplierParam = new SqlParameter("@SupplierId", SupplierId);

            decimal? avgDays = _db.Database
                .SqlQuery<decimal?>("EXEC sp_GetAvgAgingDaysCurrentMonthBySupplier @SupplierId", supplierParam)
                .FirstOrDefault();

            return avgDays ?? 0;
        }
        public List<RejectList> GetRejectSummaryCurrentMonthBySupplier(string SupplierId)
        {
            var supplierParam = new SqlParameter("@SupplierId", SupplierId);
            var result = _db.Database
                .SqlQuery<RejectList>("EXEC sp_GetRejectSummary_CurrentMonthBySupplier @SupplierId", supplierParam)
                .ToList();

            return result;
        }
        public decimal GetMonthlyQtyBySupplier(string action, string SupplierId)
        {
            var actionParam = new SqlParameter("@Action", action);
            var supplierParam = new SqlParameter("@SupplierId", SupplierId);

            decimal? totalQty = _db.Database
                .SqlQuery<decimal?>("EXEC sp_GetMonthlyQtyBySupplier @Action,@SupplierId", actionParam, supplierParam)
                .FirstOrDefault();

            return totalQty ?? 0;
        }
        public int GetCurrentMonthlCallsCountBySupplier(string action, string SupplierId)
        {
            var actionParam = new SqlParameter("@Action", action);
            var supplierParam = new SqlParameter("@SupplierId", SupplierId);

            int? count = _db.Database
                .SqlQuery<int?>("EXEC sp_GetCurrentMonthlCallsCountBySupplier @Action,@SupplierId", actionParam, supplierParam)
                .FirstOrDefault();

            return count ?? 0; // return 0 if null
        }
        public decimal? GetAvgAgingDaysBySupplier(DateTime? fromDate, DateTime? toDate, string SupplierId)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);
            var supplierParam = new SqlParameter("@SupplierId", SupplierId);

            decimal? avgDays = _db.Database
                .SqlQuery<decimal?>("EXEC sp_GetAvgAgingDaysBySupplier @FromDate, @ToDate,@SupplierId",
                                     fromParam, toParam, supplierParam)
                .FirstOrDefault();

            return avgDays; // can be null
        }
        public List<RejectList> GetRejectSummaryBySupplier(DateTime? fromDate, DateTime? toDate, string SupplierId)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);
            var supplierParam = new SqlParameter("@SupplierId", SupplierId);

            var rrList = _db.Database
                .SqlQuery<RejectList>("EXEC sp_GetRejectSummaryBySupplier @FromDate, @ToDate,@SupplierId", fromParam, toParam, supplierParam)
                .ToList();

            return rrList;
        }
        public decimal? GetCallsQtyBySupplier(DateTime? fromDate, DateTime? toDate, string action, string SupplierId)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);
            var actionParam = new SqlParameter("@Action", action);
            var supplierParam = new SqlParameter("@SupplierId", SupplierId);

            decimal? totalQty = _db.Database
                .SqlQuery<decimal?>("EXEC sp_GetCallsQtyBySupplier @FromDate, @ToDate, @Action,@SupplierId",
                                    fromParam, toParam, actionParam, supplierParam)
                .FirstOrDefault();

            return totalQty ?? 0; // fallback to 0 if null
        }
        public int? GetCallsBySupplier(DateTime? fromDate, DateTime? toDate, string action, string SupplierId)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);
            var actionParam = new SqlParameter("@Action", action);
            var supplierParam = new SqlParameter("@SupplierId", SupplierId);
            int? count = _db.Database
                .SqlQuery<int?>("EXEC sp_GetCallsCountBySupplier @FromDate, @ToDate, @Action,@SupplierId",
                                fromParam, toParam, actionParam, supplierParam)
                .FirstOrDefault();

            return count ?? 0; // return 0 instead of null if you want a safe default
        }
        public SelectList GetSupplierList()
        {
            return new SelectList(_db.UserMasters.Where(s => s.IsDelete == false && s.Active == true && s.RoleId == 3).Distinct(), "UserID", "UserName");
        }

        public List<RejectList> GetRejectSummaryByDate(DateTime? fromDate, DateTime? toDate)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);

            var rrList = _db.Database
                .SqlQuery<RejectList>("EXEC sp_GetRejectSummaryByDate @FromDate, @ToDate", fromParam, toParam)
                .ToList();

            return rrList;
        }
        public List<RejectList> GetRejectSummaryCurrentMonth()
        {
            var result = _db.Database
                .SqlQuery<RejectList>("EXEC sp_GetRejectSummary_CurrentMonth")
                .ToList();

            return result;
        }
        public decimal GetAvgAgingDaysCurrentMonth()
        {
            decimal? avgDays = _db.Database
                .SqlQuery<decimal?>("EXEC sp_GetAvgAgingDaysCurrentMonth")
                .FirstOrDefault();

            return avgDays ?? 0;
        }
        public decimal GetMonthlyQtyByAction(string action)
        {
            var actionParam = new SqlParameter("@Action", action);

            decimal? totalQty = _db.Database
                .SqlQuery<decimal?>("EXEC sp_GetMonthlyQtyByAction @Action", actionParam)
                .FirstOrDefault();

            return totalQty ?? 0;
        }
        public int GetCurrentMonthlCallsCount(string action)
        {
            var actionParam = new SqlParameter("@Action", action);

            int? count = _db.Database
                .SqlQuery<int?>("EXEC sp_GetCurrentMonthlCallsCount @Action", actionParam)
                .FirstOrDefault();

            return count ?? 0; // return 0 if null
        }
        public decimal? GetAvgAgingDaysByDate(DateTime? fromDate, DateTime? toDate)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);

            decimal? avgDays = _db.Database
                .SqlQuery<decimal?>("EXEC sp_GetAvgAgingDaysByDate @FromDate, @ToDate",
                                     fromParam, toParam)
                .FirstOrDefault();

            return avgDays; // can be null
        }
        public decimal? GetCallsQtyByDate(DateTime? fromDate, DateTime? toDate, string action)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);
            var actionParam = new SqlParameter("@Action", action);

            decimal? totalQty = _db.Database
                .SqlQuery<decimal?>("EXEC sp_GetCallsQtyByDate @FromDate, @ToDate, @Action",
                                    fromParam, toParam, actionParam)
                .FirstOrDefault();

            return totalQty ?? 0; // fallback to 0 if null
        }
        public int? GetCallsByStatus(DateTime? fromDate, DateTime? toDate, string action)
        {
            var fromParam = new SqlParameter("@FromDate", fromDate);
            var toParam = new SqlParameter("@ToDate", toDate);
            var actionParam = new SqlParameter("@Action", action);

            int? count = _db.Database
                .SqlQuery<int?>("EXEC sp_GetCallsCountByStatus @FromDate, @ToDate, @Action",
                                fromParam, toParam, actionParam)
                .FirstOrDefault();

            return count ?? 0; // return 0 instead of null if you want a safe default
        }

        #endregion


        public bool? CheckCountry(string Name)
        {
            var data = _db.CountryMasters.Any(o => o.IsDelete == false && o.CountryName == Name);
            return data;
        }
        public SelectList MainClauseList()
        {
            return new SelectList(_db.SupAuditClauseMasters.Where(s => s.IsDelete == false), "Id", "ClauseName");
        }
        public int CheckClauseDetails(string ClauseName, string ClauseTag, string Description, string EvaluationCritera, int id)
        {
            var data = _db.SupAuditClauseDetails.Where(o => o.Status == true && o.ClauseName.ToString() == ClauseName && o.ClauseTag.Trim() == ClauseTag.Trim() && o.EvaluationCritera == EvaluationCritera && o.Id != id).Count();
            return data;
        }
        public List<UserMasters> GetAllNewSuuplier(string prefix)
        {
            return _db.UserMasters
                .Where(u => u.UserID.StartsWith(prefix) && u.IsDelete == false)
                .ToList();
        }
        public bool? CheckUserName(string userID)
        {
            var data = _db.UserMasters.Any(o => o.UserID.Trim() == userID.Trim() && o.IsDelete == false);
            return data;
        }
        public SelectList SupplierListForAudit()
        {
            return new SelectList(_db.UserMasters.Where(s => s.RoleId == 3 && s.IsDelete == false).OrderBy(s => s.UserName), "Id", "UserName");
        }
        public SelectList PurchaserListForAudit()
        {
            return new SelectList(_db.UserMasters.Where(s => s.RoleId == 4 && s.IsDelete == false).OrderBy(s => s.UserName), "Id", "UserName");
        }

        public string GetLastUserId(string prefix)
        {
            return _db.UserMasters
                .Where(u => u.UserID.StartsWith(prefix))
                .OrderByDescending(u => u.UserID)
                .Select(u => u.UserID)
                .FirstOrDefault();
        }
        public int CheckClause(string Name, int id)
        {
            var data = _db.SupAuditClauseMasters.Where(o => o.IsDelete == false && o.ClauseName == Name && o.Id != id).Count();
            return data;
        }
        public bool? CheckState(string Name)
        {
            var data = _db.StateMasters.Any(o => o.IsDelete == false && o.StateName == Name);
            return data;
        }
        public bool? CheckCurrency(string CrName)
        {
            var data = _db.CurrencyMasters.Any(o => o.IsDelete == false && o.CurrencyName == CrName);
            return data;
        }
        //Check Engineer Exist or Not
        public bool? CheckEngineer(string Name, string EmlId)
        {
            var data = _db.EngineerMasters.Any(o => o.IsDelete == false && o.Name == Name && o.EmailId == EmlId);
            return data;
        }

        //Check Role Department Wise Exist or Not
        public bool? CheckRole(string Role)
        {
            var data = _db.RoleMasters.Any(o => o.IsDelete == false && o.Role == Role);
            return data;
        }
         
        //Bind RoleType List into Drp
        public SelectList RoleTypeList()
        {
            return new SelectList(_db.RoleMasters.Where(s => s.IsDelete == false && s.Id != 1).Distinct(), "Id", "Role");
        }
        //Bind RoleType List into Drp
        public SelectList EngRoleTypeList()
        {
            return new SelectList(_db.RoleMasters.Where(s => s.IsDelete == false && s.Id > 6).Distinct(), "Id", "Role");
        }
        public SelectList CountryList()
        {
            return new SelectList(_db.CountryMasters.Where(s => s.IsDelete == false).Distinct(), "Id", "CountryName");
        }
        public SelectList StatusList()
        {
            return new SelectList(_db.StatusMasters.Where(s => s.IsDelete == false).Distinct(), "SID", "Status");
        }
        public SelectList StateList()
        {
            return new SelectList(_db.StateMasters.Where(s => s.IsDelete == false).Distinct(), "Id", "StateName");
        }
        public SelectList CurrencyList()
        {
            return new SelectList(_db.CurrencyMasters.Where(s => s.IsDelete == false).Distinct(), "Id", "CurrencyName");
        }
        public SelectList BaseONCountryStateList(int? CTID)
        {
            return new SelectList(_db.StateMasters.Where(s => s.IsDelete == false && s.CountryMaster_Id == CTID).Distinct(), "Id", "StateName");
        }
        public int? GetSupplier()
        {
            int? Sdata = _db.UserMasters.Where(s => s.RoleId == 3).Distinct().Count();
            return Sdata;
        }
        public int? GetSupplierOPenPO()
        {
            int? Sdata = _db.PODetailsTr.GroupBy(s => s.BP_Code).Count();
            return Sdata;
        }
        public int? GetINVDetaills()
        {
            int? Sdata = _db.InvoiceDetails.Where(s => s.IsDelete == false).Distinct().Count();
            return Sdata;
        }
        public int? GetPODetaills()
        {
            int? Sdata = _db.PODetailsTr.Where(s => s.IsDelete == false).Distinct().Count();
            return Sdata;
        }

        public int? GetTotalList()
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status != "Created").Distinct().Count();
            return Sdata;
        }

        public int? GetPOTotalList(string office)
        {
            //_db.Database.SqlQuery<InspSupDTO>($"SP_InspSuplier"), "UserID", "UserName"
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>($"SP_POWiseDash").Where(s => s.Office == office && s.Status != "Created").Distinct().Count();
            return Sdata;
        }

        public int? GetTotalList(string SUserId)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status != "Created" && s.CreatedBy == SUserId).Distinct().Count();
            return Sdata;
        }

        public int? GetIETotalList(int? Id)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status != "Created" && s.EngId == Id).Distinct().Count();
            return Sdata;
        }

        public int? GetPendingList()
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Submitted").Distinct().Count();
            return Sdata;
        }

        public int? GetPOPendingList(string office)
        {
            //_db.Database.SqlQuery<InspSupDTO>($"SP_InspSuplier"), "UserID", "UserName"
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>($"SP_POWiseDash").Where(s => s.Office == office && s.Status == "Submitted").Distinct().Count();
            return Sdata;
        }
        public int? GetPendingList(string SUserId)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Submitted" && s.CreatedBy == SUserId).Distinct().Count();
            return Sdata;
        }
        public int? GetRejectedList()
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Rejected").Distinct().Count();
            return Sdata;
        }
        public int? GetPrevPORaisedCallDetails(string office)
        {
            DateTime curDate = DateTime.Now;
            DateTime startOfPreviousDay = curDate.Date.AddDays(-1);
            //DateTime endOfPreviousDay = curDate.Date.AddTicks(-1);
            DateTime endOfPreviousDay = curDate.Date;
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>("SP_POWiseDash").Where(s => s.Office == office && s.Status != null && (s.Status == "Accepted" || s.Status == "Waiver" || s.Status == "Rejected") && s.SuppOfferDate >= startOfPreviousDay && s.SuppOfferDate < endOfPreviousDay).Distinct().Count();
            return Sdata;
        }
        public int? GetPrevPOAttendedCallDetails(string office)
        {
            DateTime curDate = DateTime.Now;
            // Calculate the start and end of the previous day
            DateTime startOfPreviousDay = curDate.Date.AddDays(-1);
            DateTime endOfPreviousDay = curDate.Date;
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>("SP_POWiseDash").Where(s => s.Office == office && s.Status != null && s.EngAttendedDate >= startOfPreviousDay && s.EngAttendedDate < endOfPreviousDay).Distinct().Count();
            return Sdata;
        }
        public int? GetPrevPOAcceptedCallDetails(string office)
        {
            DateTime curDate = DateTime.Now;
            DateTime startOfPreviousDay = curDate.Date.AddDays(-1);
            DateTime endOfPreviousDay = curDate.Date;
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>("SP_POWiseDash").Where(s => s.Office == office && s.Status != null && s.Status.Trim() == "Accepted" && s.EngAttendedDate >= startOfPreviousDay && s.EngAttendedDate < endOfPreviousDay).Distinct().Count();
            return Sdata;
        }
        public int? GetPrevPOReworkCallDetails(string office)
        {
            DateTime curDate = DateTime.Now;
            DateTime startOfPreviousDay = curDate.Date.AddDays(-1);
            DateTime endOfPreviousDay = curDate.Date;
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>("SP_POWiseDash").Where(s => s.Office == office && s.Status != null && s.ReworkDate >= startOfPreviousDay && s.ReworkDate < endOfPreviousDay).Distinct().Count();
            return Sdata;
        }
        public int? GetPrevPORejectedCallDetails(string office)
        {
            DateTime curDate = DateTime.Now;
            DateTime startOfPreviousDay = curDate.Date.AddDays(-1);
            DateTime endOfPreviousDay = curDate.Date;
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>("SP_POWiseDash").Where(s => s.Office == office && s.Status != null && s.Status.Trim() == "Rejected" && s.EngAttendedDate >= startOfPreviousDay && s.EngAttendedDate < endOfPreviousDay).Distinct().Count();
            return Sdata;
        }
        public int? GetPORejectedList(string office)
        {
            //_db.Database.SqlQuery<InspSupDTO>($"SP_InspSuplier"), "UserID", "UserName"
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>($"SP_POWiseDash").Where(s => s.Office == office && s.Status == "Rejected").Distinct().Count();
            return Sdata;
        }


        public int? GetRejectedList(string SUserId)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Rejected" && s.CreatedBy == SUserId).Distinct().Count();
            return Sdata;
        }

        public int? GetAllocatedDetails()
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Assigned").Distinct().Count();
            return Sdata;
        }

        public int? GetPOAllocatedDetails(string office)
        {
            //_db.Database.SqlQuery<InspSupDTO>($"SP_InspSuplier"), "UserID", "UserName"
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>($"SP_POWiseDash").Where(s => s.Office == office && s.Status == "Assigned").Distinct().Count();
            return Sdata;
        }


        public int? GetIEAllocatedDetails(int? Id)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Assigned" && s.EngId == Id).Distinct().Count();
            return Sdata;
        }

        public int? GetAllocatedDetails(string SUserId)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Assigned" && s.CreatedBy == SUserId).Distinct().Count();
            return Sdata;
        }

        public int? GetReworkedDetails()
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Rework").Distinct().Count();
            return Sdata;
        }

        public int? GetPOReworkedDetails(string office)
        {
            //_db.Database.SqlQuery<InspSupDTO>($"SP_InspSuplier"), "UserID", "UserName"
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>($"SP_POWiseDash").Where(s => s.Office == office && s.Status == "Rework").Distinct().Count();
            return Sdata;
        }

        public int? GetReworkedDetails(string SUserId)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Rework" && s.CreatedBy == SUserId).Distinct().Count();
            return Sdata;
        }
        public int? GetIEReworkedDetails(int? Id)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Rework" && s.EngId == Id).Distinct().Count();
            return Sdata;
        }

        public int? GetApprovedDetails()
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && (s.Status == "Accepted" || s.Status == "Waiver")).Distinct().Count();
            return Sdata;
        }

        public int? GetPOApprovedDetails(string office)
        {
            //_db.Database.SqlQuery<InspSupDTO>($"SP_InspSuplier"), "UserID", "UserName"
            int? Sdata = _db.Database.SqlQuery<QLT_PODTO>($"SP_POWiseDash").Where(s => s.Office == office && (s.Status == "Accepted" || s.Status == "Waiver")).Distinct().Count();
            return Sdata;
        }

        public int? GetApprovedDetails(string SUserId)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && (s.Status == "Accepted" || s.Status == "Waiver") && s.CreatedBy == SUserId).Distinct().Count();
            return Sdata;
        }

        public int? GetIEApprovedDetails(int? Id)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && (s.Status == "Accepted" || s.Status == "Waiver") && s.EngId == Id).Distinct().Count();
            return Sdata;
        }

        public int? GetIERejectedDetails(int? Id)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Rejected" && s.EngId == Id).Distinct().Count();
            return Sdata;
        }

        public int? GetEPendingList(int? Id)
        {
            int? Sdata = _db.QLT_PODetailsTrs.Where(s => s.IsDelete == false && s.TrType == 2 && s.Status == "Submitted" && s.EngId == Id).Distinct().Count();
            return Sdata;
        }


        public int? GetDuePODetaills()
        {
            DateTime currentDateTime = DateTime.Now;
            int? Sdata = _db.PODetailsTr.Where(s => s.IsDelete == false && s.Planned_RC_DateLine <= currentDateTime).Distinct().Count();
            return Sdata;
        }
        public int? GetSDuePODetaills(string SUserId)
        {
            DateTime currentDateTime = DateTime.Now;
            int? Sdata = _db.PODetailsTr.Where(s => s.IsDelete == false && s.Planned_RC_DateLine <= currentDateTime && s.BP_Code == SUserId).Distinct().Count();
            return Sdata;
        }
        public int? GetUnduePODetaills()
        {
            DateTime currentDateTime = DateTime.Now;
            int? Sdata = _db.PODetailsTr.Where(s => s.IsDelete == false && s.Planned_RC_DateLine >= currentDateTime).Distinct().Count();
            return Sdata;
        }

        public int? GetSUnduePODetaills(string SUserId)
        {
            DateTime currentDateTime = DateTime.Now;
            int? Sdata = _db.PODetailsTr.Where(s => s.IsDelete == false && s.Planned_RC_DateLine >= currentDateTime && s.BP_Code == SUserId).Distinct().Count();
            return Sdata;
        }
        public int? GetPMSC()
        {
            int? Sdata = _db.PMSC.Where(s => s.IsDelete == false).Distinct().Count();
            return Sdata;
        }

        //Supplier Only
        public int? GetSupplier(int? SId)
        {
            int? Sdata = _db.UserMasters.Where(s => s.RoleId == 3 && s.Id == SId).Distinct().Count();
            return Sdata;
        }
        public int? GetINVDetaills(string SUserId)
        {
            int? Sdata = _db.InvoiceDetails.Where(s => s.IsDelete == false && s.BPCode == SUserId).Count();
            return Sdata;
        }
        public int? GetPODetaills(string SUserId)
        {
            int? Sdata = _db.PODetailsTr.Where(s => s.BP_Code == SUserId && s.IsDelete == false).Distinct().Count();
            return Sdata;
        }
        public int? GetPMSC(string SUserId)
        {
            int? Sdata = _db.PMSC.Where(s => s.IsDelete == false && s.BP_Code == SUserId).Distinct().Count();
            return Sdata;
        }
        //Bind Engineer List into Drp
        public SelectList EngineerList()
        {
            return new SelectList(_db.EngineerMasters.Where(s => s.IsDelete == false && s.Status == true).Distinct(), "Id", "Name");
        }
        public SelectList SupplierList()
        {
            //_db.Database.SqlQuery<FindLastSuppIDDTO>($"SP_Find_TrSuppCustId");
            return new SelectList(_db.Database.SqlQuery<InspSupDTO>($"SP_InspSuplier"), "UserID", "UserName");
            //return new SelectList(_db.UserMasters.Where(s => s.IsDelete == false && s.RoleId==3).Distinct(), "UserID", "UserName");
        }

        public SelectList RejectList()
        {
            return new SelectList(_db.RejectMasters.Where(s => s.IsDelete == false), "Id", "RReason");
        }
        public SelectList CodeTypeList()
        {
            var CTList = (from listdata in _db.BPTMasters
                          where listdata.IsDelete == false
                          select new SelectListItem
                          {
                              Text = listdata.Code + "(" + listdata.Type + ")",
                              Value = listdata.Id.ToString()
                          }).ToList();
            return new SelectList(CTList.OrderBy(x => x.Text).GroupBy(x => x.Text).Select(y => y.First()), "Value", "Text");
        }
        public string GenerateTrID()
        {
            string SlipTRId = "";
            string SlipDayNumbr = "";

            string day = DateTime.Now.ToString("dd");
            string Month = DateTime.Now.ToString("MM");
            string year = DateTime.Now.ToString("yy");


            //Get Slip Number
            var getSlipNumber = _db.Database.SqlQuery<FindLastSuppIDDTO>($"SP_Find_TrSuppCustId").LastOrDefault()?.CTNumbr;

            if (!string.IsNullOrEmpty(getSlipNumber))
            {
                string SplitDay = getSlipNumber.ToString().Substring(0, 2);
                string SplitMonth = getSlipNumber.ToString().Substring(2, 2);
                string SplitYear = getSlipNumber.ToString().Substring(4, 2);
                string SplitNumbr = getSlipNumber.ToString().Substring(6, 3);
                int ANumbr = Convert.ToInt32(SplitNumbr);
                int ACtualNumbr = ANumbr + 1;

                if (Month == SplitMonth && year == SplitYear && day == SplitDay)
                {
                    if (ACtualNumbr.ToString().Length == 1)
                    {
                        SlipDayNumbr = day + Month.ToString() + year + "00" + ACtualNumbr;
                    }
                    else if (ACtualNumbr.ToString().Length == 2)
                    {
                        SlipDayNumbr = day + Month.ToString() + year + "0" + ACtualNumbr;
                    }
                    else
                    {
                        SlipDayNumbr = day + Month.ToString() + year + ACtualNumbr;
                    }
                }
                else
                {
                    SlipDayNumbr = day + Month.ToString() + year + "001";
                }
                return SlipTRId = SlipDayNumbr;
            }
            else
            {
                return SlipTRId = day + Month.ToString() + year + "001";
            }
        }
        //By Month Year
        public int? GetTotalListByMonYear(int month, int year, int Action, string SUserId, string Office, int? id)
        {
            // Assuming QLT_PODTO is the type returned by your stored procedure
            var parameters = new SqlParameter[]
            {
            new SqlParameter("@month", month),
            new SqlParameter("@year", year),
            new SqlParameter("@Action", Action),
            new SqlParameter("@SUserId", SUserId),
            new SqlParameter("@Office", Office),
            new SqlParameter("@id", id)
            };

            int? Sdata = _db.Database.SqlQuery<int>("exec SP_GetDashByMonthYear @month, @year, @Action, @SUserId, @Office, @id", parameters).FirstOrDefault();
            return Sdata;
        }
    }
}