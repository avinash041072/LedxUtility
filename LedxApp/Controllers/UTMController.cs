using Bitrix.Lib;
using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace LedxApp.Controllers
{
    public class UTMController : Controller
    {
        // GET: UTM
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AddUTM()
        {
            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }

            UTMAction objUTMAction = new UTMAction();
            ViewBag.Totalcount = objUTMAction.CurrentDayAddUTMMaster();

           

            UTMModel objUTMModel = new UTMModel();

            //string currentdatetime = DateTime.Now.ToString("dd'/'MM'/'yyyy");

            // string currentdatetime = DateTime.Now.ToString("MM/dd/yyyy hh:mm tt");


            //objUTMModel.UTMDate = Convert.ToDateTime(currentdatetime);

            objUTMModel.UTMDate = DateTime.Now;


            //objUTMModel.UTMDate  = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy"));
            //objUTMModel.UTMDate = Convert.ToDateTime(DateTime.ParseExact("dd/MM/yyyy", "dd-MM-yyyy", CultureInfo.InvariantCulture));




            return View(objUTMModel);


        }

        [HttpPost]
        public ActionResult AddUTM(UTMModel objUTMModel)
        {
            try
            {

                if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
                {
                    return RedirectToAction("UserLogin", "Home");
                }
                else
                {

                    UTMAction objUTMAction = new UTMAction();

                    // create unique bitli random No. 
                    CommonAction objCommonAction = new CommonAction();

                    int recCount = 1;
                    string bitlirandomNo = String.Empty;

                    do
                    {
                        bitlirandomNo = objCommonAction.GetUniqueKeyOriginal_BIASED(7);
                        recCount = objUTMAction.CheckBitlyRandomnoExitsOrNot(bitlirandomNo);
                    } while (recCount > 0);


                    if (recCount == 0)
                    {


                        UTMMaster objUTMMaster = new UTMMaster();

                        objUTMMaster.UTMId = objUTMModel.UTMId;
                        objUTMMaster.Owner = objUTMModel.Owner;
                        objUTMMaster.Campaign = objUTMModel.Campaign;
                        objUTMMaster.UTMCategory = objUTMModel.UTMCategory;
                        objUTMMaster.UTMSource = objUTMModel.UTMSource;
                        objUTMMaster.UTMMedium = objUTMModel.UTMMedium;
                        objUTMMaster.Status = objUTMModel.Status;
                        objUTMMaster.UTMDate = objUTMModel.UTMDate;
                        objUTMMaster.UTMLink = objUTMModel.UTMLink;
                        objUTMMaster.UTMDepartment = objUTMModel.UTMDepartment;
                        objUTMMaster.WebPage = objUTMModel.WebPage;
                        objUTMMaster.CreatedDate = DateTime.Now;
                        objUTMMaster.BitlyRandomNo = bitlirandomNo;

                      objUTMAction.AddUTMMaster(objUTMMaster);

                    }
                }
            }

            catch
            {


            }

            return RedirectToAction("UTMList", "UTM");
        }

        public ActionResult EditUTM(int Id)
        {

            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }


            UTMModel objUTMModel = new UTMModel();

            UTMMaster objUTMMaster = null;
            UTMAction objUTMAction = new UTMAction();
            objUTMMaster = objUTMAction.GetUTMMasterById(Id);

            if (objUTMMaster == null)
            {
                return RedirectToAction("UserLogin", "Home");
            }


            else if (objUTMMaster != null)
            {
                objUTMModel.Id = objUTMMaster.Id;
                objUTMModel.UTMId = objUTMMaster.UTMId;
                objUTMModel.Owner = objUTMMaster.Owner;
                objUTMModel.Campaign = objUTMMaster.Campaign;
                objUTMModel.UTMCategory = objUTMMaster.UTMCategory;
                objUTMModel.UTMSource = objUTMMaster.UTMSource;
                objUTMModel.UTMMedium = objUTMMaster.UTMMedium;
                objUTMModel.Status = objUTMMaster.Status;
                objUTMModel.UTMDate = objUTMMaster.UTMDate;
                objUTMModel.UTMLink = objUTMMaster.UTMLink;
                objUTMModel.UTMDepartment = objUTMMaster.UTMDepartment;
                objUTMModel.WebPage = objUTMMaster.WebPage;
                objUTMModel.CreatedDate = objUTMMaster.CreatedDate;
               
                TempData["UtmID"] = Id;
                TempData.Keep();

            }
            return View(objUTMModel);
            //return View();
        }

        [HttpPost]
        public ActionResult EditUTM(UTMModel objUTMModel)
        {


            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }

            Int32 Id = (int)TempData["UtmID"];

            UTMAction objUTMAction = new UTMAction();

            UTMMaster objUTMMaster = new UTMMaster();
            objUTMMaster = objUTMAction.GetUTMMasterById(Id);

            //objUTMModel.Id = objUTMMaster.Id;
            objUTMMaster.UTMId = objUTMModel.UTMId;
            objUTMMaster.Owner = objUTMModel.Owner;
            objUTMMaster.Campaign = objUTMModel.Campaign;
            objUTMMaster.UTMCategory = objUTMModel.UTMCategory;
            objUTMMaster.UTMSource = objUTMModel.UTMSource;
            objUTMMaster.UTMMedium = objUTMModel.UTMMedium;
            objUTMMaster.Status = objUTMModel.Status;
            objUTMMaster.UTMDate = DateTime.Now;    //objUTMModel.UTMDate;
            objUTMMaster.UTMLink = objUTMModel.UTMLink;
            objUTMMaster.UTMDepartment = objUTMModel.UTMDepartment;
            objUTMMaster.WebPage = objUTMModel.WebPage;
             objUTMMaster.CreatedDate = DateTime.Now; //objUTMModel.CreatedDate;

            objUTMAction.UpdateUTMMaster(objUTMMaster);
            // return View(objUTMModel);
            return RedirectToAction("UTMList", "UTM");
        }
            
        public ActionResult ViewUTM(int UnitId)
        {
            
            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }
            UTMModel objUTMModel = new UTMModel();

            UTMMaster objUTMMaster = null;
            UTMAction objUTMAction = new UTMAction();
            objUTMMaster = objUTMAction.GetUTMMasterById(UnitId);

            if (objUTMMaster == null)
            {
                return RedirectToAction("UserLogin", "Home");
            }
            else if (objUTMMaster != null)

            {
                objUTMModel.Id = objUTMMaster.Id;
                objUTMModel.UTMId = objUTMMaster.UTMId;
                objUTMModel.Owner = objUTMMaster.Owner;
                objUTMModel.Campaign = objUTMMaster.Campaign;
                objUTMModel.UTMCategory = objUTMMaster.UTMCategory;
                objUTMModel.UTMSource = objUTMMaster.UTMSource;
                objUTMModel.UTMMedium = objUTMMaster.UTMMedium;
                objUTMModel.Status = objUTMMaster.Status;
                objUTMModel.UTMDate = objUTMMaster.UTMDate;
                objUTMModel.UTMLink = objUTMMaster.UTMLink;
                objUTMModel.UTMDepartment = objUTMMaster.UTMDepartment;
                objUTMModel.WebPage = objUTMMaster.WebPage;
                objUTMModel.CreatedDate = objUTMMaster.CreatedDate;
                if (!string.IsNullOrEmpty(objUTMMaster.BitlyRandomNo))
                { 
                objUTMModel.BitlyRandomNo = SessionStore.LedxCampaignURL.CampaignURL + objUTMMaster.BitlyRandomNo;
                }
                else { objUTMModel.BitlyRandomNo = String.Empty; }


            }
            return View(objUTMModel);
        }
        
        #region Get UTM List
        public ActionResult UTMList()
        {
            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }

            return View();
        }
        #endregion

        #region Get UTM List
        [HttpPost]
        //[Authorize(Roles = ApplicationRoles.Admin)]
        public JsonResult GetUTMList(DatatableGridRequestQueryStringModel parameters, string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    search = string.Empty;


                int page = 1, pageSize = 20;
                string sortField = string.Empty, sortDirection = string.Empty;
                if (string.IsNullOrEmpty(search))
                    search = string.Empty;

                if (parameters.start != 0)
                    page = (parameters.start / parameters.length) + 1;
                if (parameters.length != 0)
                    pageSize = Convert.ToInt32(parameters.length);

                UTMAction objUTMAction = new UTMAction();

                List<sp_GetUTMList_Result> lstControllerData = objUTMAction.GetUTMList(page, pageSize, search);

                if (lstControllerData != null && lstControllerData.Count > 0)
                {
                    var total = Convert.ToInt32(lstControllerData.FirstOrDefault().TotalCount);
                    return Json(new DatatableGridModel
                    {
                        recordsTotal = total,
                        recordsFiltered = total,
                        data = lstControllerData
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new DatatableGridModel
                    {
                        recordsTotal = 0,
                        recordsFiltered = 0,
                        data = 0
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                // WebUtil.WriteExceptionLogs("Get Controller List: " + ex.Message);
            }

            return Json(new DatatableGridModel
            {
                recordsTotal = 0,
                recordsFiltered = 0,
                data = 0
            }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        [HttpPost]
        public JsonResult AutoCompleteCategory(string prefix)
        {
            UTMAction objUTMAction = new UTMAction();

            IList<string> lstUTMMaster =  objUTMAction.GetContaincategories(prefix);



            //ReportDataEntities context1 = new ReportDataEntities();
            //var categoryList = (from categoryName in context1.UTMMasters
            //                where categoryName.UTMCategory.StartsWith(prefix)
            //                select new
            //                {
            //                    label = categoryName.UTMCategory
            //                    //, val = categoryName.Id
            //                }).Distinct().ToList();



            //return Json(category, JsonRequestBehavior.AllowGet);
            return Json(lstUTMMaster);
        }

        ////[HttpPost]
        //[HttpGet]
        //public JsonResult TotalAddUtmByCurrentDate(string id)
        //{

        //    UTMAction objUTMAction = new UTMAction();
        //    int totalcount = objUTMAction.CurrentDayAddUTMMaster();

        //    //return Json(totalcount);

        //  return Json((totalcount+1), JsonRequestBehavior.AllowGet);

        //}
    }
}