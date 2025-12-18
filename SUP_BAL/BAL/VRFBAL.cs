using SUP_BAL.IRepository;
using SUP_CORE.DTO;
using SUP_CORE.EFModel;
using SUP_DAL.EFContextProvider;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;

namespace SUP_BAL.BAL
{
    public class VRFBAL
    {
        private readonly SupplierDbContext _db;
        private readonly IGenericRepository<VendorMaster> _genericVMRepository;
        private readonly IGenericRepository<SuppDocRel> _genericSDRepository;
        private readonly IGenericRepository<SupRelMDTrs> _genericMDRepository;
        public VRFBAL(SupplierDbContext SupplrContext, IGenericRepository<VendorMaster> genericVMRepository, IGenericRepository<SuppDocRel> genericSDRepository, IGenericRepository<SupRelMDTrs> genericMDRepository)
        {
            this._db = SupplrContext;
            _genericVMRepository = genericVMRepository;
            _genericSDRepository = genericSDRepository;
            _genericMDRepository = genericMDRepository;
        }
        public IEnumerable<VendDTO> ListVendorDTO()
        {
            return _db.Database.SqlQuery<VendDTO>($"SP_VendList");
        }
        public IEnumerable<LGH_DTO> ListLGHDTO()
        {
            return _db.Database.SqlQuery<LGH_DTO>($"SP_LoginHList");
        }
        public VendorMaster SaveData(VendorMaster VMTr, string UserName)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                try
                {
                    //Save into Main Table
                    var data = new VendorMaster();
                    data.Name = VMTr.Name;
                    data.ESTdate = VMTr.ESTdate;
                    data.NameContact = VMTr.NameContact;
                    data.Address = VMTr.Address;
                    data.City = VMTr.City;
                    data.StateMaster_Id = VMTr.StateMaster_Id; 
                    data.CountryMaster_Id = VMTr.CountryMaster_Id; 
                    data.PinCode = VMTr.PinCode;
                    data.MobileNo = VMTr.MobileNo;
                    data.MobileNo2 = VMTr.MobileNo2;
                    data.EmailId = VMTr.EmailId;
                    data.EmailId1 = VMTr.EmailId1;
                    data.PAN = VMTr.PAN;
                    data.GST = VMTr.GST;
                    data.TypeFirmCB1 = VMTr.TypeFirmCB1;
                    data.TypeFirmCB2 = VMTr.TypeFirmCB2;
                    data.TypeFirmCB3 = VMTr.TypeFirmCB3;
                    data.TypeFirmCB4 = VMTr.TypeFirmCB4;
                    data.TypeFirmCB5 = VMTr.TypeFirmCB5;
                    data.TypeBusCB1 = VMTr.TypeBusCB1;
                    data.TypeBusCB2 = VMTr.TypeBusCB2;
                    data.TypeBusCB3 = VMTr.TypeBusCB3;
                    data.TypeBusCB4 = VMTr.TypeBusCB4;
                    data.TypeBusCB5 = VMTr.TypeBusCB5;
                    data.TypeBusCB6 = VMTr.TypeBusCB6;
                    data.NameMD = VMTr.NameMD;
                    data.ContactNoMD = VMTr.ContactNoMD;
                    data.EMailIDMD = VMTr.EMailIDMD;
                    data.NameQT = VMTr.NameQT;
                    data.ContactNoQT = VMTr.ContactNoQT;
                    data.EMailIDQT = VMTr.EMailIDQT;
                    data.Year1 = VMTr.Year1;
                    data.Year2 = VMTr.Year2;
                    data.Year3 = VMTr.Year3;
                    data.CRMaster_Id = VMTr.CRMaster_Id;
                    data.MsMECBMI1 = VMTr.MsMECBMI1;
                    data.MsMECBMI2 = VMTr.MsMECBMI2;
                    data.CustName1 = VMTr.CustName1;
                    data.CustName2 = VMTr.CustName2;
                    data.CustName3 = VMTr.CustName3;
                    data.CustName4 = VMTr.CustName4;
                    data.CustName5 = VMTr.CustName5;
                    data.TypeOfInd1 = VMTr.TypeOfInd1;
                    data.TypeOfInd2 = VMTr.TypeOfInd2;
                    data.TypeOfInd3 = VMTr.TypeOfInd3;
                    data.TypeOfInd4 = VMTr.TypeOfInd4;
                    data.TypeOfInd5 = VMTr.TypeOfInd5;
                    data.BSinY1 = VMTr.BSinY1;
                    data.BSinY2 = VMTr.BSinY2;
                    data.BSinY3 = VMTr.BSinY3;
                    data.BSinY4 = VMTr.BSinY4;
                    data.BSinY5 = VMTr.BSinY5;
                    data.BFY1 = VMTr.BFY1;
                    data.BFY2 = VMTr.BFY2;
                    data.BFY3 = VMTr.BFY3;
                    data.BFY4 = VMTr.BFY4;
                    data.BFY5 = VMTr.BFY5;
                    data.CustDet1 = VMTr.CustDet1;
                    data.CustDet2 = VMTr.CustDet3;
                    data.CustDet3 = VMTr.CustDet3;
                    data.CustDet4 = VMTr.CustDet4;
                    data.CustDet5 = VMTr.CustDet5;
                    data.NoEmp = VMTr.NoEmp;
                    data.Othrs = VMTr.Othrs;
                    data.Sales = VMTr.Sales;
                    data.Engineering = VMTr.Engineering;
                    data.Production = VMTr.Production;
                    data.QAQC = VMTr.QAQC;
                    data.ERPAdd1 = VMTr.ERPAdd1;
                    data.ERPCity1 = VMTr.ERPCity1;
                    data.ERPState1 = VMTr.ERPState1;
                    data.ERPCountry1 = VMTr.ERPCountry1;
                    data.ERPPinCode1 = VMTr.ERPPinCode1;
                    data.ERPPhoneNo1 = VMTr.ERPPhoneNo1;
                    data.ERPFaxNo1 = VMTr.ERPFaxNo1;
                    data.ERPMobNo1 = VMTr.ERPMobNo1;
                    data.ERPEmailId1 = VMTr.ERPEmailId1;
                    data.ERPGST1 = VMTr.ERPGST1;
                    data.ERPAdd2 = VMTr.ERPAdd2;
                    data.ERPCity2 = VMTr.ERPCity2;
                    data.ERPState2 = VMTr.ERPState2;
                    data.ERPCountry2 = VMTr.ERPCountry2;
                    data.ERPPinCode2 = VMTr.ERPPinCode2;
                    data.ERPPhoneNo2 = VMTr.ERPPhoneNo2;
                    data.ERPFaxNo2 = VMTr.ERPFaxNo2;
                    data.ERPMobNo2 = VMTr.ERPMobNo2;
                    data.ERPEmailId2 = VMTr.ERPEmailId2;
                    data.ERPGST2 = VMTr.ERPGST2;
                    data.ERPAdd3 = VMTr.ERPAdd3;
                    data.ERPCity3 = VMTr.ERPCity3;
                    data.ERPState3 = VMTr.ERPState3;
                    data.ERPCountry3 = VMTr.ERPCountry3;
                    data.ERPPinCode3 = VMTr.ERPPinCode3;
                    data.ERPPhoneNo3 = VMTr.ERPPhoneNo3;
                    data.ERPFaxNo3 = VMTr.ERPFaxNo3;
                    data.ERPMobNo3 = VMTr.ERPMobNo3;
                    data.ERPEmailId3 = VMTr.ERPEmailId3;
                    data.ERPGST3 = VMTr.ERPGST3;
                    data.CreatedBy = UserName;
                    data.CreatedDate = DateTime.Now;
                    data.StateName = VMTr.StateName;
                    data.BEmail = VMTr.BEmail;
                    data.SID = 1;
                    data.Status = "Pending";
                    data.BEmail = VMTr.BEmail;
                    var getId = _genericVMRepository.Insert(data);
                    _genericVMRepository.Save();

                    var NewInsertId = new VendorMaster()
                    {
                        Id = getId.Id
                    };
                    if (VMTr.SuppDocRel.Count() > 0)
                    {
                        foreach (var datalist in VMTr.SuppDocRel.Where(t => t.IsDelete == false))
                        {
                            if (datalist.MSMEDoc != null)
                            {
                                string filename1 = datalist.MSMEDoc.FileName;
                                string targetpath1 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile1 = targetpath1 + filename1;
                                datalist.MSMEDoc.SaveAs(pathToFile1);
                                if (!string.IsNullOrEmpty(pathToFile1))
                                    datalist.DocPath14 = pathToFile1;

                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = "MSME File";
                                trDoc.DocPath = datalist.DocPath14;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if (datalist.FileUpload1 != null)
                            {
                                string filename1 = datalist.FileUpload1.FileName;
                                string targetpath1 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile1 = targetpath1 + filename1;
                                datalist.FileUpload1.SaveAs(pathToFile1);
                                if (!string.IsNullOrEmpty(pathToFile1))
                                    datalist.DocPath1 = pathToFile1;

                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc1;
                                trDoc.DocPath = datalist.DocPath1;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if (datalist.FileUpload2 != null)
                            {
                                string filename2 = datalist.FileUpload2.FileName;
                                string targetpath2 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile2 = targetpath2 + filename2;
                                datalist.FileUpload2.SaveAs(pathToFile2);
                                if (!string.IsNullOrEmpty(pathToFile2))
                                    datalist.DocPath2 = pathToFile2;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc2;
                                trDoc.DocPath = datalist.DocPath2;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if(datalist.FileUpload3 != null)
                            {
                                string filename3 = datalist.FileUpload3.FileName;
                                string targetpath3 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile3 = targetpath3 + filename3;
                                datalist.FileUpload3.SaveAs(pathToFile3);
                                if (!string.IsNullOrEmpty(pathToFile3))
                                    datalist.DocPath3 = pathToFile3;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc3;
                                trDoc.DocPath = datalist.DocPath3;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if(datalist.FileUpload4 != null)
                            {
                                string filename4 = datalist.FileUpload4.FileName;
                                string targetpath4 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile4 = targetpath4 + filename4;
                                datalist.FileUpload4.SaveAs(pathToFile4);
                                if (!string.IsNullOrEmpty(pathToFile4))
                                    datalist.DocPath4 = pathToFile4;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc4;
                                trDoc.DocPath = datalist.DocPath4;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if(datalist.FileUpload5 != null)
                            {
                                string filename5 = datalist.FileUpload5.FileName;
                                string targetpath5 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile5 = targetpath5 + filename5;
                                datalist.FileUpload5.SaveAs(pathToFile5);
                                if (!string.IsNullOrEmpty(pathToFile5))
                                    datalist.DocPath5 = pathToFile5;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc5;
                                trDoc.DocPath = datalist.DocPath5;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if(datalist.FileUpload6 != null)
                            {
                                string filename6 = datalist.FileUpload6.FileName;
                                string targetpath6 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile6 = targetpath6 + filename6;
                                datalist.FileUpload6.SaveAs(pathToFile6);
                                if (!string.IsNullOrEmpty(pathToFile6))
                                    datalist.DocPath6 = pathToFile6;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc6;
                                trDoc.DocPath = datalist.DocPath6;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if(datalist.FileUpload7 != null)
                            {
                                string filename7 = datalist.FileUpload7.FileName;
                                string targetpath7 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile7 = targetpath7 + filename7;
                                datalist.FileUpload7.SaveAs(pathToFile7);
                                if (!string.IsNullOrEmpty(pathToFile7))
                                    datalist.DocPath7 = pathToFile7;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc7;
                                trDoc.DocPath = datalist.DocPath7;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if (datalist.FileUpload8 != null)
                            {
                                string filename8 = datalist.FileUpload8.FileName;
                                string targetpath8 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile8 = targetpath8 + filename8;
                                datalist.FileUpload8.SaveAs(pathToFile8);
                                if (!string.IsNullOrEmpty(pathToFile8))
                                    datalist.DocPath8 = pathToFile8;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc8;
                                trDoc.DocPath = datalist.DocPath8;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if (datalist.FileUpload9 != null)
                            {
                                string filename9 = datalist.FileUpload9.FileName;
                                string targetpath9 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile9 = targetpath9 + filename9;
                                datalist.FileUpload9.SaveAs(pathToFile9);
                                if (!string.IsNullOrEmpty(pathToFile9))
                                    datalist.DocPath9 = pathToFile9;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc9;
                                trDoc.DocPath = datalist.DocPath9;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if (datalist.FileUpload10 != null)
                            {
                                string filename10 = datalist.FileUpload10.FileName;
                                string targetpath10 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile10 = targetpath10 + filename10;
                                datalist.FileUpload10.SaveAs(pathToFile10);
                                if (!string.IsNullOrEmpty(pathToFile10))
                                    datalist.DocPath10 = pathToFile10;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc10;
                                trDoc.DocPath = datalist.DocPath10;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                            if (datalist.FileUpload11 != null)
                            {
                                string filename11 = datalist.FileUpload11.FileName;
                                string targetpath11 = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                string pathToFile11 = targetpath11 + filename11;
                                datalist.FileUpload11.SaveAs(pathToFile11);
                                if (!string.IsNullOrEmpty(pathToFile11))
                                    datalist.DocPath11 = pathToFile11;
                                var trDoc = new SuppDocRel();
                                trDoc.VendorMaster_Id = NewInsertId.Id;
                                trDoc.Doc = datalist.Doc11;
                                trDoc.DocPath = datalist.DocPath11;
                                _genericSDRepository.Insert(trDoc);
                                _genericSDRepository.Save();
                            }
                        }
                    }
                    if (VMTr.SupRelMDTrs.Count() > 0)
                    {
                        foreach (var datalist in VMTr.SupRelMDTrs.Where(t => t.IsDelete == false))
                        {
                            var trMD = new SupRelMDTrs();
                            trMD.VendorMaster_Id = NewInsertId.Id;
                            trMD.CodeList = datalist.CodeList;
                            trMD.PDI = datalist.PDI;
                            trMD.Size = datalist.Size;
                            trMD.Grade = datalist.Grade;
                            _genericMDRepository.Insert(trMD);
                            _genericMDRepository.Save();
                        }
                    }
                    scope.Complete();
                    return VMTr;
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    return null;
                }
            }
        }
        public VendorMaster EditData(VendorMaster VMTr, int id, string UserName)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                try
                {
                    //Save into Main Table
                    var data = _genericVMRepository.Find(s => s.Id == id && s.IsDelete == false).FirstOrDefault();
                    data.Name = VMTr.Name;
                    data.ESTdate = VMTr.ESTdate;
                    data.NameContact = VMTr.NameContact;
                    data.Address = VMTr.Address;
                    data.City = VMTr.City;
                    data.StateMaster_Id = VMTr.StateMaster_Id;
                    data.StateName = VMTr.StateName;
                    data.BEmail = VMTr.BEmail;
                    data.CountryMaster_Id = VMTr.CountryMaster_Id;
                    data.PinCode = VMTr.PinCode;
                    data.OfficeNo = VMTr.OfficeNo;
                    data.MobileNo = VMTr.MobileNo;
                    data.MobileNo2 = VMTr.MobileNo2;
                    data.EmailId = VMTr.EmailId;
                    data.EmailId1 = VMTr.EmailId1;
                    data.PAN = VMTr.PAN;
                    data.GST = VMTr.GST;
                    data.TypeFirmCB1 = VMTr.TypeFirmCB1;
                    data.TypeFirmCB2 = VMTr.TypeFirmCB2;
                    data.TypeFirmCB3 = VMTr.TypeFirmCB3;
                    data.TypeFirmCB4 = VMTr.TypeFirmCB4;
                    data.TypeFirmCB5 = VMTr.TypeFirmCB5;
                    data.TypeBusCB1 = VMTr.TypeBusCB1;
                    data.TypeBusCB2 = VMTr.TypeBusCB2;
                    data.TypeBusCB3 = VMTr.TypeBusCB3;
                    data.TypeBusCB4 = VMTr.TypeBusCB4;
                    data.TypeBusCB5 = VMTr.TypeBusCB5;
                    data.TypeBusCB6 = VMTr.TypeBusCB6;
                    data.NameMD = VMTr.NameMD;
                    data.ContactNoMD = VMTr.ContactNoMD;
                    data.EMailIDMD = VMTr.EMailIDMD;
                    data.NameQT = VMTr.NameQT;
                    data.ContactNoQT = VMTr.ContactNoQT;
                    data.EMailIDQT = VMTr.EMailIDQT;
                    data.Year1 = VMTr.Year1;
                    data.Year2 = VMTr.Year2;
                    data.Year3 = VMTr.Year3;
                    data.CRMaster_Id = VMTr.CRMaster_Id;
                    data.MsMECBMI1 = VMTr.MsMECBMI1;
                    data.MsMECBMI2 = VMTr.MsMECBMI2;
                    data.CustName1 = VMTr.CustName1;
                    data.CustName2 = VMTr.CustName2;
                    data.CustName3 = VMTr.CustName3;
                    data.CustName4 = VMTr.CustName4;
                    data.CustName5 = VMTr.CustName5;

                    data.TypeOfInd1 = VMTr.TypeOfInd1;
                    data.TypeOfInd2 = VMTr.TypeOfInd2;
                    data.TypeOfInd3 = VMTr.TypeOfInd3;
                    data.TypeOfInd4 = VMTr.TypeOfInd4;
                    data.TypeOfInd5 = VMTr.TypeOfInd5;

                    data.BSinY1 = VMTr.BSinY1;
                    data.BSinY2 = VMTr.BSinY2;
                    data.BSinY3 = VMTr.BSinY3;
                    data.BSinY4 = VMTr.BSinY4;
                    data.BSinY5 = VMTr.BSinY5;

                    data.BFY1 = VMTr.BFY1;
                    data.BFY2 = VMTr.BFY2;
                    data.BFY3 = VMTr.BFY3;
                    data.BFY4 = VMTr.BFY4;
                    data.BFY5 = VMTr.BFY5;

                    data.CustDet1 = VMTr.CustDet1;
                    data.CustDet2 = VMTr.CustDet3;
                    data.CustDet3 = VMTr.CustDet3;
                    data.CustDet4 = VMTr.CustDet4;
                    data.CustDet5 = VMTr.CustDet5;

                    data.NoEmp = VMTr.NoEmp;
                    data.Othrs = VMTr.Othrs;
                    data.Sales = VMTr.Sales;
                    data.Engineering = VMTr.Engineering;
                    data.Production = VMTr.Production;
                    data.QAQC = VMTr.QAQC;
                    data.ERPAdd1 = VMTr.ERPAdd1;
                    data.ERPCity1 = VMTr.ERPCity1;
                    data.ERPState1 = VMTr.ERPState1;
                    data.ERPCountry1 = VMTr.ERPCountry1;
                    data.ERPPinCode1 = VMTr.ERPPinCode1;
                    data.ERPPhoneNo1 = VMTr.ERPPhoneNo1;
                    data.ERPFaxNo1 = VMTr.ERPFaxNo1;
                    data.ERPMobNo1 = VMTr.ERPMobNo1;
                    data.ERPEmailId1 = VMTr.ERPEmailId1;
                    data.ERPGST1 = VMTr.ERPGST1;
                    data.ERPAdd2 = VMTr.ERPAdd2;
                    data.ERPCity2 = VMTr.ERPCity2;
                    data.ERPState2 = VMTr.ERPState2;
                    data.ERPCountry2 = VMTr.ERPCountry2;
                    data.ERPPinCode2 = VMTr.ERPPinCode2;
                    data.ERPPhoneNo2 = VMTr.ERPPhoneNo2;
                    data.ERPFaxNo2 = VMTr.ERPFaxNo2;
                    data.ERPMobNo2 = VMTr.ERPMobNo2;
                    data.ERPEmailId2 = VMTr.ERPEmailId2;
                    data.ERPGST2 = VMTr.ERPGST2;
                    data.ERPAdd3 = VMTr.ERPAdd3;
                    data.ERPCity3 = VMTr.ERPCity3;
                    data.ERPState3 = VMTr.ERPState3;
                    data.ERPCountry3 = VMTr.ERPCountry3;
                    data.ERPPinCode3 = VMTr.ERPPinCode3;
                    data.ERPPhoneNo3 = VMTr.ERPPhoneNo3;
                    data.ERPFaxNo3 = VMTr.ERPFaxNo3;
                    data.ERPMobNo3 = VMTr.ERPMobNo3;
                    data.ERPEmailId3 = VMTr.ERPEmailId3;
                    data.ERPGST3 = VMTr.ERPGST3;
                    data.BEmail = VMTr.BEmail;
                    data.SID = 1;
                    data.Status = "Pending";

                    data.ModifiedBy = UserName;
                    data.ModifiedDate = DateTime.Now;
                    _genericVMRepository.Update(data);
                    _genericVMRepository.Save();
                    if (VMTr.SuppDocRel.Count() > 0)
                    {
                        foreach (var item in VMTr.SuppDocRel.Where(t => t.IsDelete == false))
                        {
                            if (item.Id != 0 && item.IsDelete == false)
                            {
                                var trDoc = _genericSDRepository.Find(s => s.Id == item.Id && s.IsDelete == false).FirstOrDefault();
                                trDoc.Doc1 = item.Doc1;
                                trDoc.DocPath1 = item.DocPath1;
                                _genericSDRepository.Update(trDoc);
                                _genericSDRepository.Save();
                            }
                            else if (item.Id != 0 && item.IsDelete == true)
                            {
                                var trDoc = _genericSDRepository.Find(s => s.Id == item.Id && s.IsDelete == false).FirstOrDefault();
                                trDoc.IsDelete = true;
                                _genericSDRepository.Update(trDoc);
                                _genericSDRepository.Save();
                            }
                            else if (item.Id == 0 && item.IsDelete == false)
                            {
                                bool? CheckDataVl = _db.SuppDocRels.Any(s => s.VendorMaster_Id == id && s.Doc == item.DrpDoc && s.IsDelete == false);
                                if (CheckDataVl == true)
                                {
                                    var trDoc = _genericSDRepository.Find(s => s.VendorMaster_Id == id && s.Doc == item.DrpDoc && s.IsDelete == false).FirstOrDefault();
                                    //File Upload
                                    string filename = item.FileUpload1.FileName;
                                    string targetpath = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                    string pathToFile = targetpath + filename;
                                    item.FileUpload1.SaveAs(pathToFile);
                                    if (!string.IsNullOrEmpty(pathToFile))
                                        item.DocPath = pathToFile;
                                    //Update Record
                                    trDoc.Doc = item.DrpDoc;
                                    trDoc.DocPath = item.DocPath;
                                    _genericSDRepository.Update(trDoc);
                                    _genericSDRepository.Save();
                                }
                                else
                                {
                                    if (item.DrpDoc != "0")
                                    {
                                        string filename = item.FileUpload1.FileName;
                                        string targetpath = HttpContext.Current.Server.MapPath(@"~/DocOfPO/");
                                        string pathToFile = targetpath + filename;
                                        item.FileUpload1.SaveAs(pathToFile);
                                        if (!string.IsNullOrEmpty(pathToFile))
                                            item.DocPath = pathToFile;
                                        var trDoc = new SuppDocRel();
                                        trDoc.VendorMaster_Id = id;
                                        trDoc.Doc = item.DrpDoc;
                                        trDoc.DocPath = item.DocPath;
                                        _genericSDRepository.Insert(trDoc);
                                        _genericSDRepository.Save();
                                    }
                                }
                            }

                        }
                    }
                    if (VMTr.SupRelMDTrs.Count() > 0)
                    {
                        foreach (var item in VMTr.SupRelMDTrs)
                        {
                            if (item.Id != 0 && item.IsDelete == false)
                            {
                                var trMD = _genericMDRepository.Find(s => s.Id == item.Id).FirstOrDefault();
                                trMD.CodeList = item.CodeList;
                                trMD.PDI = item.PDI;
                                trMD.Size = item.Size;
                                trMD.Grade = item.Grade;
                                _genericMDRepository.Update(trMD);
                                _genericMDRepository.Save();
                            }
                            else if (item.Id != 0 && item.IsDelete == true)
                            {
                                var trMD = _genericMDRepository.Find(s => s.Id == item.Id).FirstOrDefault();
                                trMD.IsDelete = true;
                                _genericMDRepository.Update(trMD);
                                _genericMDRepository.Save();
                            }
                            else if (item.Id == 0 && item.IsDelete == false)
                            {
                              
                                var trMD = new SupRelMDTrs();
                                trMD.VendorMaster_Id = VMTr.Id;
                                trMD.CodeList = item.CodeList;
                                trMD.PDI = item.PDI;
                                trMD.Size = item.Size;
                                trMD.Grade = item.Grade;
                                _genericMDRepository.Insert(trMD);
                                _genericMDRepository.Save();
                            }
                        }
                    }
                    scope.Complete();
                    return VMTr;
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    return null;
                }
            }
        }
    }
}
