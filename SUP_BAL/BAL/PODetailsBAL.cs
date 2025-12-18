using SUP_BAL.IRepository;
using SUP_CORE.DTO;
using SUP_CORE.EFModel;
using SUP_DAL.EFContextProvider;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;

namespace SUP_BAL.BAL
{
    public class PODetailsBAL
    {
        private readonly SupplierDbContext _db;
        private readonly IGenericRepository<PODetailsTr> _genericPOTrRepository;
        private readonly IGenericRepository<QLT_PODetailsTrs> _genericQLTPOTrRepository; 
        public PODetailsBAL(SupplierDbContext SupplrContext, IGenericRepository<QLT_PODetailsTrs> genericQLTPOTrRepository, IGenericRepository<PODetailsTr> genericPOTrRepository )
        {
            this._db = SupplrContext;
            _genericPOTrRepository = genericPOTrRepository;
            _genericQLTPOTrRepository = genericQLTPOTrRepository; 
        }
        public IEnumerable<PODetailsTr> ListPOTrDTO()
        {
            return _db.Database.SqlQuery<PODetailsTr>($"SP_IndexPODetailsList");
        }
        public IEnumerable<PODetailsTr> FilterLikeListPOTrDTO(string search)
        {
            var parms = new[]
            {
                new SqlParameter("@search", search),
            };
            return _db.Database.SqlQuery<PODetailsTr>($"SP_FilterLikePOList @search", parms);
        }
        public IEnumerable<TrsDTO> ListPOTrsDTO()
        {
            return _db.Database.SqlQuery<TrsDTO>($"SP_InspCallLogs");
        }
        public IEnumerable<QLT_PODTO> FilterPONoListTRDTO(string search, string SUserId, string RoleID)
        {
            var parms = new[]
            {
                new SqlParameter("@search", search),
                new SqlParameter("@SUserId", SUserId),
                new SqlParameter("@RoleID", RoleID),
            };
            return _db.Database.SqlQuery<QLT_PODTO>($"SP_QLT_FilterLikePONoList @search, @SUserId, @RoleID", parms);
        }

        public IEnumerable<QLT_PODTO> FilterQLTPOList(string po)
        {
            var parms = new[]
            { 
                new SqlParameter("@PO", po),
            };
            return _db.Database.SqlQuery<QLT_PODTO>($"SP_QLT_FilterOfficeList @PO", parms);
        }
        public IEnumerable<QLT_PODTO> QLTiInspList()
        {
            return _db.Database.SqlQuery<QLT_PODTO>($"SP_QLTInspListData");
        }
        public IEnumerable<QLT_PODTO> QLTiInspList(string po)
        {
            //return _db.Database.SqlQuery<QLT_PODTO>($"SP_QLTInspListData").Where(s=>s.Office == po); 
            return _db.Database.SqlQuery<QLT_PODTO>($"SP_QLTInspListData");
        }
        public IEnumerable<QLT_PODTO> QLTiInspEngList(int? EngId)
        {
             var parms = new[]
            {
                new SqlParameter("@EngId", EngId)
            };
            return _db.Database.SqlQuery<QLT_PODTO>($"SP_QLTInspEngListData @EngId", parms);
        }
        public IEnumerable<QLT_PODTO> FilterDateWiseList(DateTime? min, DateTime? max, int? EngId)
        {
            var parms = new[]
            {
                new SqlParameter("@min", min),
                new SqlParameter("@max", max),
                new SqlParameter("@EngId", EngId)
            };
            return _db.Database.SqlQuery<QLT_PODTO>($"SP_QLT_FilterQLTList @min,@max,@EngId", parms);
        }
        public IEnumerable<QLT_PODTO> FilterPOTrList(DateTime? min, DateTime? max)
        {
            var parms = new[]
            {
                new SqlParameter("@min", min),
                new SqlParameter("@max", max),
            };
            return _db.Database.SqlQuery<QLT_PODTO>($"SP_FilterPODetailsList @min,@max", parms);
        }
        public IEnumerable<QLT_PODTO> FilterPOTrList1()
        {
            return _db.Database.SqlQuery<QLT_PODTO>($"SP_FilterPODetailsList1");
        }

        public IEnumerable<QLT_PODTO> FilterPOTrListPlanning(string Office)
        {
            return _db.Database.SqlQuery<QLT_PODTO>("SP_FilterPOTrListPlanning @Office", new SqlParameter("Office", Office));
        }
        public IEnumerable<QLT_PODTO> FilterPOTrListByMonYear(DateTime? min, DateTime? max, string office)
        {
            var parms = new[]
            {
                new SqlParameter("@min", min),
                new SqlParameter("@max", max),
                new SqlParameter("@office", office),
            };
            return _db.Database.SqlQuery<QLT_PODTO>("SP_FilterPOTrListByMonYear @min,@max,@office", parms);
        }

        public IEnumerable<QLT_POTxnDTO> TransactionList(int? id)
        {
            var parms = new[]
           {
                new SqlParameter("@CTNumber", id), 
            };
            return _db.Database.SqlQuery<QLT_POTxnDTO>($"SP_TransactionLogs @CTNumber", parms);
        }
        public IQueryable<PODTO> AllUserFilterApplyPO 
        (dynamic searchByOrderdate,
         dynamic dlvryValue,
         string search_ONumbrValue = "",
         int pageNo = 1,
         int pageSize = 10,
         string sortColumn = "Id",
         string sortOrder = "DESC",
         string searchByItem = "",
         string searchByDesc = "",
         string salordrValue = "",
         string search_warehouse = "",
         string search_buyercode = "",
         string search_buyername = "",
         string search_bpcode = "",
         string search_bpname = "",
         string search_office = "",
         string SUserId = ""  
         )
         {
           
            var parms = new[]
            {
                new SqlParameter("@OrderDate", searchByOrderdate),
                new SqlParameter("@SearchOrdrNo", search_ONumbrValue),
                new SqlParameter("@PageNo", pageNo),
                new SqlParameter("@PageSize", pageSize),
                new SqlParameter("@SortColumn", sortColumn),
                new SqlParameter("@SortOrder", sortOrder),
                new SqlParameter("@Item", searchByItem),
                new SqlParameter("@Desc", searchByDesc),
                new SqlParameter("@dlrdate", dlvryValue),
                new SqlParameter("@sodr", salordrValue),
                new SqlParameter("@warehouse",search_warehouse ),
                new SqlParameter("@buyercode",search_buyercode ),
                new SqlParameter("@buyername",search_buyername ),
                new SqlParameter("@bpcode",search_bpcode ),
                new SqlParameter("@bpname",search_bpname ),
                new SqlParameter("@office",search_office ),
                new SqlParameter("@UserId", SUserId),
            };
            return _db.Database.SqlQuery<PODTO>($"SP_FilterAllPOSummary @OrderDate,@dlrdate, @SearchOrdrNo,@PageNo,@PageSize,@SortColumn,@SortOrder,@Item,@Desc,@sodr,@warehouse, @buyercode, @buyername, @bpcode, @bpname, @office,@UserId", parms).AsQueryable();
        }

        public QLT_PODetailsTrs SaveData(QLT_PODetailsTrs qltrs, string UserName)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                try
                {
                    _genericQLTPOTrRepository.Insert(qltrs);
                    _genericQLTPOTrRepository.Save();
                    scope.Complete();
                    return qltrs;
                }
                catch (Exception ex)
                {
                    File.AppendAllText(HttpContext.Current.Server.MapPath("~/Log/Log.txt"), ex.ToString());
                    scope.Dispose();
                    return null;
                }
            }
        }

        

        public IQueryable<PODTO> AllAdminFilterApplyPO
        (dynamic searchByOrderdate, 
         dynamic dlvryValue, 
         string search_ONumbrValue = "",
         int pageNo = 1,
         int pageSize = 10,
         string sortColumn = "Id",
         string sortOrder = "DESC",
         string searchByItem = "",
         string searchByDesc = "",
         string salordrValue = "",
         string search_warehouse = "",
         string search_buyercode = "",
         string search_buyername = "",
         string search_bpcode = "",
         string search_bpname = "",
         string search_office=""
         )

        {
           
            var parms = new[]
            {
                new SqlParameter("@OrderDate", searchByOrderdate),
                new SqlParameter("@SearchOrdrNo", search_ONumbrValue),
                new SqlParameter("@PageNo", pageNo),
                new SqlParameter("@PageSize", pageSize),
                new SqlParameter("@SortColumn", sortColumn),
                new SqlParameter("@SortOrder", sortOrder),
                new SqlParameter("@Item", searchByItem),
                new SqlParameter("@Desc", searchByDesc),
                new SqlParameter("@dlrdate", dlvryValue),
                new SqlParameter("@sodr", salordrValue),
                new SqlParameter("@warehouse",search_warehouse ),
                new SqlParameter("@buyercode",search_buyercode ),
                new SqlParameter("@buyername",search_buyername ),
                new SqlParameter("@bpcode",search_bpcode ),
                new SqlParameter("@bpname",search_bpname ),
                new SqlParameter("@office",search_office ),


            };
            return _db.Database.SqlQuery<PODTO>($"SP_FilterAllAdminPOSummary @OrderDate,@dlrdate, @SearchOrdrNo,@PageNo,@PageSize,@SortColumn,@SortOrder,@Item,@Desc,@sodr,@warehouse, @buyercode, @buyername, @bpcode, @bpname, @office", parms).AsQueryable();
        }
    }
}
