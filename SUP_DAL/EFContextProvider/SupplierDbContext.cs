using SUP_CORE.EFModel;
using SUP_CORE.EFModelViews;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUP_DAL.EFContextProvider
{
    public class SupplierDbContext : DbContext
    {
        public SupplierDbContext() : base("DefaultConnection")
        {

        }
        //Master Table
        public DbSet<SupplierAuditMasters> SupplierAuditMasters { get; set; }
        public DbSet<SupAuditClauseMaster> SupAuditClauseMasters { get; set; }
        public DbSet<SupAuditClauseDetail> SupAuditClauseDetails { get; set; }
        public DbSet<SupAuditDetail> SupAuditDetails { get; set; }
        public DbSet<SupSubTotal> SupSubTotals { get; set; }
        public DbSet<SupAuditTransition> SupAuditTransitions { get; set; }
        public DbSet<MainMenuMaster> MainMenuMasters { get; set; }
        public DbSet<QLT_IMailMaster> QLT_IMailMasters { get; set; }
        public DbSet<SubMenuMaster> SubMenuMasters { get; set; }
        public DbSet<UserMasters> UserMasters { get; set; }
        public DbSet<RoleMasters> RoleMasters { get; set; }
        public DbSet<UserAccessMaster> UserAccessMasters { get; set; }
        public DbSet<QLT_PODetailsTrs> QLT_PODetailsTrs { get; set; }
        public DbSet<LoginHistory> LoginHistories { get; set; }
        public DbSet<MaterialSubC_Log> MaterialSubC_Log { get; set; }
        public DbSet<Supplier_Log> Supplier_Log { get; set; }
        public DbSet<Invoice_Log> Invoice_Log { get; set; }
        public DbSet<POUpload> POUpload { get; set; }
        public DbSet<PODetailsTr> PODetailsTr { get; set; }
        public DbSet<PMSC> PMSC { get; set; }
        public DbSet<EngineerMaster> EngineerMasters { get; set; }
        public DbSet<RejectMaster> RejectMasters { get; set; }
        public DbSet<InvoiceDetails> InvoiceDetails { get; set; }
        public DbSet<OpenPO_Log> OpenPO_Log { get; set; }
        public DbSet<BPTMaster> BPTMasters { get; set; }
        public DbSet<V_POMonthYearWiseOrder> V_POMonthYearWiseOrder { get; set; }
        public DbSet<V_PMSCChart> V_PMSCChart { get; set; }
        public DbSet<V_DueChart> V_DashDueChart { get; set; }
        public DbSet<VendorMaster> VendorMasters { get; set; }
        public DbSet<SuppDocRel> SuppDocRels { get; set; }
        public DbSet<SupRelMDTrs> SupRelMDTrs { get; set; }
        public DbSet<CountryMaster> CountryMasters { get; set; }
        public DbSet<StatusMaster> StatusMasters { get; set; }
        public DbSet<StateMaster> StateMasters { get; set; } 
        public DbSet<CurrencyMaster> CurrencyMasters { get; set; }
        [NotMapped]
        public DbSet<LoginUserMasters> LoginUserMasters { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            Database.SetInitializer<SupplierDbContext>(null);
        }
    }
}
