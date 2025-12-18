using Castle.Core.Logging;
using SUP_BAL.IRepository;
using SUP_CORE.EFModel;
using SupplierPortal.CustomeAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace SupplierPortal.Controllers
{
    public class CountryMastersController : Controller
    {
        private readonly ILogger _logger;
        private IGenericRepository<CountryMaster> _genericCountryRepository;
        private DropDownCollection _dropDownCollection;
        public CountryMastersController(ILogger logger, DropDownCollection dropDownCollection, IGenericRepository<CountryMaster> genericCountryRepository)
        {
            _logger = logger;
            _genericCountryRepository = genericCountryRepository;
            _dropDownCollection = dropDownCollection;
        }
        [NoDirectAccess]
        // GET: CountryMasters
        public ActionResult Index()
        {
            return View(_genericCountryRepository.Find(e => e.IsDelete == false));
        }

        // GET: CountryMasters/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CountryMaster countryMaster = _genericCountryRepository.GetById(id);
            if (countryMaster == null)
            {
                return HttpNotFound();
            }
            return View(countryMaster);
        }
        [NoDirectAccess]
        // GET: CountryMasters/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CountryMasters/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        [NoDirectAccess]
        public ActionResult Create(CountryMaster countryMaster)
        {
            if (ModelState.IsValid)
            {
                bool? Exist = _dropDownCollection.CheckCountry(countryMaster.CountryName);
                if (Exist == false)
                {
                    countryMaster.CreatedBy = User.Identity.Name;
                    _genericCountryRepository.Insert(countryMaster);
                    _genericCountryRepository.Save();
                    this.AddNotification("Country Save Successfully !", "Success");
                    //return View(countryMaster);
                    return RedirectToAction("Index");
                }
                else
                {
                    this.AddNotification("Already Exist", "Warning");
                }

            }
            else
            {
                this.AddNotification("Invalid Input", "Error");
            }

            return View(countryMaster);
        }

        // GET: CountryMasters/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CountryMaster countryMaster = _genericCountryRepository.GetById(id);
            if (countryMaster == null)
            {
                return HttpNotFound();
            }
            return View(countryMaster);
        }

        // POST: CountryMasters/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CountryMaster countryMaster, int id)
        {
            if (ModelState.IsValid)
            {
                //db.Entry(countryMaster).State = EntityState.Modified;
                var countrydata = _genericCountryRepository.Find(s => s.Id == id).FirstOrDefault();
                countrydata.CountryName = countryMaster.CountryName;
                countrydata.ModifiedBy = User.Identity.Name;
                countrydata.ModifiedDate = DateTime.Now;
                _genericCountryRepository.Update(countrydata);
                _genericCountryRepository.Save();
                this.AddNotification("Country updated Successfully !", "Info");
                return RedirectToAction("Index");
            }
            else
            {
                this.AddNotification("Something is wrong", "Error");
            }
            return View(countryMaster);
        }
        [HttpGet]
        // GET: CountryMasters/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var countryMaster = _genericCountryRepository.GetById(id);
            if (countryMaster == null)
            {
                return HttpNotFound();
            }
            return View(countryMaster);
        }

        // POST: CountryMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var countryMaster = _genericCountryRepository.GetById(id);
            countryMaster.IsDelete = true;
            countryMaster.ModifiedBy = User.Identity.Name;
            countryMaster.ModifiedDate = DateTime.Now;
            _genericCountryRepository.Update(countryMaster);
            _genericCountryRepository.Save();
            this.AddNotification("Country deleted Successfully !", "Warning");
            return RedirectToAction("Index");
        }
    }
}