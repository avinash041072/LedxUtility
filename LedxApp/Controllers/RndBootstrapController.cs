using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class RndBootstrapController : Controller
    {
        // GET: RndBootstrap
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(string selectedDate)
        {
            ViewBag.Message = "Selected Date: " + selectedDate;
            return View();
        }
    }
}