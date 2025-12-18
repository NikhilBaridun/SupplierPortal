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
    public class SuppBAL
    {
        private readonly SupplierDbContext _db;
        private readonly IGenericRepository<UserMasters> _genericSuppTrRepository;
        public SuppBAL(SupplierDbContext SupplrContext, IGenericRepository<UserMasters> genericSuppTrRepository)
        {
            this._db = SupplrContext;
            _genericSuppTrRepository = genericSuppTrRepository;
        }
        public IEnumerable<UserMasters> ListSuppTrDTO()
        {
            return _db.Database.SqlQuery<UserMasters>($"SP_IndexSuppList");
        }
        public IEnumerable<SuppDTO> SuppSumTrDTO()
        {
            return _db.Database.SqlQuery<SuppDTO>($"SP_DashSumSuppD");
        }
        public IEnumerable<UserMasters> FilterLikeSuppTrDTO(string search_UID, string search_UName)
        {
            var parms = new[]
            {
                new SqlParameter("@search_uid", search_UID),
                new SqlParameter("@search_uname", search_UName),
            };
            return _db.Database.SqlQuery<UserMasters>($"SP_FilterLikeSuppList @search_uid,@search_uname", parms);
        }
    }
}
