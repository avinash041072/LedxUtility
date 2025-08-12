using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class AutoCompleteController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult AutoComplete(string prefix)
        {
            ReportDataEntities context1 = new ReportDataEntities();
            var category = (from categoryName in context1.UTMMasters
                            where categoryName.UTMCategory.StartsWith(prefix)
                            select new
                            {
                                label = categoryName.UTMCategory,
                                val = categoryName.Id
                            }).ToList();


            return Json(category);
        }

        [HttpPost]
        public ActionResult Index(string categoryName, string Id)
        {
            ViewBag.Message = "Category Name: " + categoryName + " Id: " + Id;
            return View();
        }
    }
}