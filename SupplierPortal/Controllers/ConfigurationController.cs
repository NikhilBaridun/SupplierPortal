using Castle.Core.Logging;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SUP_CORE.EFModelViews;
using SupplierPortal.CustomeAttribute;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    public class ConfigurationController : Controller
    {
        // GET: Configuration
        private readonly ILogger _logger;
        private readonly IGenericRepository<MainMenuMaster> _genericRepository;
        private readonly IGenericRepository<UserAccessMaster> _userAccessMasterRepository;
        private readonly IGenericRepository<UserMasters> _genericUsesrMasterRepository;
        private readonly IGenericRepository<RoleMasters> _genericRoleMasterRepository;
        public ConfigurationController(ILogger logger, IGenericRepository<RoleMasters> genericRoleMasterRepository,IGenericRepository<MainMenuMaster> mainMeueRepository, IGenericRepository<UserAccessMaster> userAccessMasterRepository, IGenericRepository<UserMasters> genericUsesrMasterRepository)
        {
            _logger = logger;
            _genericRepository = mainMeueRepository;
            _userAccessMasterRepository = userAccessMasterRepository;
            _genericUsesrMasterRepository = genericUsesrMasterRepository;
            _genericRoleMasterRepository = genericRoleMasterRepository;
        }
        [NoDirectAccess]
        public PartialViewResult NavBarInit()
        {
            var pUsrName = Session["UserID"].ToString();
            var datadb = _genericUsesrMasterRepository.Find(s => s.UserID == pUsrName).FirstOrDefault();
            if (pUsrName != "SLP")
            {
                ViewBag.userAccessDetails = _userAccessMasterRepository.GetAll(t => t.UserMaster_Id == datadb.Id)
                .ToList();
            }
            else
            {
                ViewBag.userAccessDetails = _userAccessMasterRepository.GetAll(s => s.UserMaster_Id == 1).ToList();
            }
            return PartialView("~/Views/Shared/_SidebarNav.cshtml", _genericRepository.GetAll());
        }
        [HttpGet]
        [NoDirectAccess]
        public ActionResult EditUserAccess()
        {
            var dropDownList = _genericRoleMasterRepository.Find(t => t.IsDelete == false && t.Id != 1).Select(x => new
            {
                CombineDrpId = x.Id,
                CombineDrp = x.Role.ToString()
            }).Distinct().ToList();
            ViewBag.UserList = new SelectList(dropDownList, "CombineDrpId", "CombineDrp");
            return View();
        }

        [HttpPost]
        public ActionResult EditUserAccess(UserAccessMaster userAccessMaster)
        {
            var userAccessDetails = new List<UserAccessMaster>();
            foreach (var mainMenuDetails in userAccessMaster?.MainMenuMaster)
            {
                if (mainMenuDetails?.Id != 0)
                {
                    if (mainMenuDetails?.SubMenuMaster != null)
                    {
                        foreach (var subMenuDetails in mainMenuDetails?.SubMenuMaster)
                        {
                            if (subMenuDetails?.Id != 0)
                            {
                                userAccessDetails.Add(new UserAccessMaster
                                {
                                    MainMenuMaster_Id = mainMenuDetails.Id,
                                    UserMaster_Id = userAccessMaster.UserMaster_Id,
                                    SubMenuMaster_Id = subMenuDetails.Id,
                                    IsDelete = false,
                                    CreatedBy = Session["UserID"].ToString()
                                });
                            };
                        }
                    }
                }
            }
            var getRoleID = _genericUsesrMasterRepository.Find(s => s.Id == userAccessMaster.UserMaster_Id).FirstOrDefault();
            _userAccessMasterRepository.DeleteAll(s => s.RoleId == getRoleID.RoleId);
            _userAccessMasterRepository.Save();

            var listRlUser = _genericUsesrMasterRepository.Find(s => s.RoleId == getRoleID.RoleId).ToList();
            var userAccesses = new List<UserAccessMaster>();

            foreach (var item in userAccessDetails.ToList())
            {
                foreach (var itemlist in listRlUser)
                {
                    userAccesses.Add(new UserAccessMaster
                    {
                        RoleId = itemlist.RoleId,
                        UserMaster_Id = itemlist.Id,
                        MainMenuMaster_Id = item.MainMenuMaster_Id,
                        SubMenuMaster_Id = item.SubMenuMaster_Id,
                        IsDelete = false,
                        CreatedBy = Session["UserID"].ToString()
                    });
                }
            }
            _userAccessMasterRepository.InsertRange(userAccesses);
            _userAccessMasterRepository.Save();
            ViewBag.mainMenuList = _genericRepository.GetAll();
            var plantList = _userAccessMasterRepository.GetAll(t => t.Id == userAccessMaster.UserMaster_Id).ToList().Count != 0 ? _userAccessMasterRepository.GetAll(t => t.UserMaster_Id == userAccessMaster.UserMaster_Id).ToList() : new List<UserAccessMaster>();
            plantList = plantList.Count() == 0 ? new List<UserAccessMaster>() { new UserAccessMaster { UserMaster_Id = userAccessMaster.UserMaster_Id } } : plantList;
            return PartialView("~/Views/configuration/_UserAccessForm.cshtml", plantList);
        }

        [HttpPost]
        public ActionResult GetUserAccessDetails(int? RoleID)
        {
            ViewBag.mainMenuList = _genericRepository.GetAll();
            var getUserId = _genericUsesrMasterRepository.Find(s => s.RoleId == RoleID).FirstOrDefault();
            var pList = _userAccessMasterRepository.GetAll(t => t.UserMaster_Id == getUserId.Id).ToList().Count != 0 ? _userAccessMasterRepository.GetAll(t => t.UserMaster_Id == getUserId.Id).ToList() : new List<UserAccessMaster>();
            pList = pList.Count() == 0 ? new List<UserAccessMaster>()
            {
                new UserAccessMaster { UserMaster_Id = getUserId.Id }
            } : pList;
            return PartialView("~/Views/configuration/_UserAccessForm.cshtml", pList);
        }
    }
}