using SUP_BAL.IRepository;
using SUP_CORE.DTO;
using SUP_CORE.EFModel;
using SUP_DAL.EFContextProvider;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_BAL.BAL
{
    public class PMSCBAL
    {
        private readonly SupplierDbContext _db;
        private readonly IGenericRepository<PMSC> _genericPMSCTrRepository;
        public PMSCBAL(SupplierDbContext SupplrContext, IGenericRepository<PMSC> genericPMSCTrRepository)
        {
            this._db = SupplrContext;
            _genericPMSCTrRepository = genericPMSCTrRepository;
        }
        public IEnumerable<PMSC> ListPMSCTrDTO()
        {
            return _db.Database.SqlQuery<PMSC>($"SP_IndexPMSCList");
        }
        public IEnumerable<PMSCDTO> DashSumDTO()
        {
            return _db.Database.SqlQuery<PMSCDTO>($"SP_DASHPMSCCount");
        }
        public IQueryable<PMSCDTO> FilterBALApplyPMSC
        (dynamic searchpodate, dynamic searchdlvrydate,
          string search_warehouse = "",
          string search_po = "",
          string search_poline = "",
          string search_pitmcode = "",
          string search_pitmtxt = "",
          string search_citmcode = "",
          string search_citmtxt = "",
          int pageNo = 1,
          int pageSize = 10,
          string sortColumn = "Id",
          string sortOrder = "DESC",
          string SUserId = "",
          string SRoleId = "",
          string trfno = "",
          string dcno = "",
          string shipno = "", 
          string search_bpcode = "", 
          string search_bpname = "", 
          string search_buyer = "", 
          string search_drawing = "", 
          string search_office = ""
        )
         {
            var parms = new[]
            {
                new SqlParameter("@podate", searchpodate),
                new SqlParameter("@dlvrydate", searchdlvrydate),
                new SqlParameter("@wh", search_warehouse),
                new SqlParameter("@po", search_po),
                new SqlParameter("@poln", search_poline),
                new SqlParameter("@pitemcode", search_pitmcode),
                new SqlParameter("@pitemtext", search_pitmtxt),
                new SqlParameter("@citemcode", search_citmcode),
                new SqlParameter("@citemtext", search_citmtxt),
                new SqlParameter("@PageNo", pageNo),
                new SqlParameter("@PageSize", pageSize),
                new SqlParameter("@SortColumn", sortColumn),
                new SqlParameter("@SortOrder", sortOrder),
                new SqlParameter("@UserId", SUserId),
                new SqlParameter("@RoleId", SRoleId),
                new SqlParameter("@trfno", trfno),
                new SqlParameter("@dcno", dcno),
                new SqlParameter("@shipno", shipno),
                new SqlParameter("@bpcode", search_bpcode),
                new SqlParameter("@bpname", search_bpname),
                new SqlParameter("@buyer", search_buyer),
                new SqlParameter("@drawing", search_drawing),
                new SqlParameter("@office", search_office),
            };
            return _db.Database.SqlQuery<PMSCDTO>($"SP_FilterPMSCSummary @podate,@dlvrydate,@wh,@po,@poln,@pitemcode,@pitemtext,@citemcode,@citemtext,@PageNo,@PageSize,@SortColumn,@SortOrder,@UserId,@RoleId,@trfno,@dcno,@shipno,@bpcode, @bpname, @buyer, @drawing, @office", parms).AsQueryable();
        }

    }
}
