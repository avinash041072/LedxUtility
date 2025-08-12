using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static LedxApp.Model.FeedbackCSV;

namespace LedxApp.Controllers
{
    public class MailModoController : Controller
    {
        public object WebUtil { get; private set; }

        public ActionResult CampaignEmail(int Id)
        {

            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }

            TempData["data"] = "";
            MailModoAction objMailModoAction = new MailModoAction();

            MailModoCampaignEmailModel objMailModoMasterModel = new MailModoCampaignEmailModel();

            MailModoCampaignMaster objMailModoCampaignMaster = null;

            objMailModoCampaignMaster = objMailModoAction.GetMailModoCampaignMasterById(Id);

            if (objMailModoCampaignMaster == null)
            {
                return RedirectToAction("UserLogin", "Home");
            }


            else if (objMailModoCampaignMaster != null)
            {
                objMailModoMasterModel.Id = objMailModoCampaignMaster.Id;
                objMailModoMasterModel.CampaignId = objMailModoCampaignMaster.CampaignId;
                objMailModoMasterModel.CampaignName = objMailModoCampaignMaster.CampaignName;
                objMailModoMasterModel.Status = objMailModoCampaignMaster.Status;
               
               

            }
            return View(objMailModoMasterModel);


            //return View();
        }

        [HttpPost]

        public ActionResult CampaignEmail(MailModoCampaignEmailModel objMailModoCampaignEmailModel, HttpPostedFileBase postedFeedbackFile)
        {
            try
            {
                string filePath = string.Empty;

                if (postedFeedbackFile != null)
                {
                    // check if campaing id is pending in master table then process the records 

                    MailModoAction objMailModoAction = new MailModoAction();

                    string CampaignId = objMailModoCampaignEmailModel.CampaignId.ToString();
                    string Category = objMailModoCampaignEmailModel.Category.ToString();

                    MailModoCampaignMaster objMailModoCampaignMaster = objMailModoAction.GetMailModoCampaignMasterByCampaignId(CampaignId);

                    if (objMailModoCampaignMaster == null)
                    {
                        //TempData["data"] = "Campaign id not exits in Master table";

                        objMailModoCampaignMaster = new MailModoCampaignMaster();

                        objMailModoCampaignMaster.CampaignId = objMailModoCampaignEmailModel.CampaignId;
                        objMailModoCampaignMaster.CampaignName = objMailModoCampaignEmailModel.CampaignName;
                        objMailModoCampaignMaster.Status = "Pending";

                        objMailModoAction.AddMailModoCampaignMaster(objMailModoCampaignMaster);

                        string path = Server.MapPath("~/CSVMailmodoCampaignEmail/");
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }

                        filePath = path + Path.GetFileName(postedFeedbackFile.FileName.Substring(0, postedFeedbackFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                        string extension = Path.GetExtension(postedFeedbackFile.FileName);
                        postedFeedbackFile.SaveAs(filePath + extension);

                        //Read the contents of CSV file.

                        List<CSVMailmodoCampaignEmailModel> MailmodoCampaignEmailData = System.IO.File.ReadAllLines(filePath + extension)
                                                       .Skip(1)
                                                       .Select(v => MailmodoCampaignEmailCSV.FromMailmodoCampaignEmailCSV(v))
                                                       .ToList();

                        IList<MailmodoCampaignEmail> lstMailmodoCampaignEmail = new List<MailmodoCampaignEmail>();

                        MailmodoCampaignEmail objMailmodoCampaignEmail = null;


                        foreach (CSVMailmodoCampaignEmailModel objCSVMailmodoCampaignEmailModel in MailmodoCampaignEmailData)
                        {
                            objMailmodoCampaignEmail = new MailmodoCampaignEmail();

                            objMailmodoCampaignEmail.LeadEmail = objCSVMailmodoCampaignEmailModel.LeadEmail;
                            objMailmodoCampaignEmail.CampaignId = CampaignId;
                            objMailmodoCampaignEmail.CampaignName = objMailModoCampaignMaster.CampaignName;
                            objMailmodoCampaignEmail.Status = objCSVMailmodoCampaignEmailModel.Status;
                            objMailmodoCampaignEmail.Status = Category;
                            lstMailmodoCampaignEmail.Add(objMailmodoCampaignEmail);
                        }


                        objMailModoAction.AddMailmodoCampaignEmailLst(lstMailmodoCampaignEmail);
                        // update status in master table 

                        //MailModoCampaignMaster objMailModoCampaignMaster = new MailModoCampaignMaster();
                        //objMailModoCampaignMaster = objMailModoAction.GetMailModoCampaignMasterByCampaignId(CampaignId);

                        objMailModoCampaignMaster.Status = "Completed";
                        objMailModoAction.UpdateMailmodoMasterData(objMailModoCampaignMaster);

                        TempData["data"] = "Record(s) Added successfully";
                        return RedirectToAction("GetMailModoMasterList", "MailModo");
                    }

                    else
                    {
                        //string CampaignName = objMailModoMasterModel.CampaignName.Trim();

                        //string CampaignStatus = objMailModoAction.MailModoCampaignStatus(objMailModoMasterModel.CampaignId);

                        if (objMailModoCampaignMaster.Status == "Pending")
                        {
                            string path = Server.MapPath("~/CSVMailmodoCampaignEmail/");
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            filePath = path + Path.GetFileName(postedFeedbackFile.FileName.Substring(0, postedFeedbackFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                            string extension = Path.GetExtension(postedFeedbackFile.FileName);
                            postedFeedbackFile.SaveAs(filePath + extension);

                            //Read the contents of CSV file.

                            List<CSVMailmodoCampaignEmailModel> MailmodoCampaignEmailData = System.IO.File.ReadAllLines(filePath + extension)
                                                           .Skip(1)
                                                           .Select(v => MailmodoCampaignEmailCSV.FromMailmodoCampaignEmailCSV(v))
                                                           .ToList();

                            IList<MailmodoCampaignEmail> lstMailmodoCampaignEmail = new List<MailmodoCampaignEmail>();

                            MailmodoCampaignEmail objMailmodoCampaignEmail = null;


                            foreach (CSVMailmodoCampaignEmailModel objCSVMailmodoCampaignEmailModel in MailmodoCampaignEmailData)
                            {
                                objMailmodoCampaignEmail = new MailmodoCampaignEmail();

                                objMailmodoCampaignEmail.LeadEmail = objCSVMailmodoCampaignEmailModel.LeadEmail;
                                objMailmodoCampaignEmail.CampaignId = CampaignId;
                                objMailmodoCampaignEmail.CampaignName = objMailModoCampaignMaster.CampaignName;
                                objMailmodoCampaignEmail.Status = objCSVMailmodoCampaignEmailModel.Status;
                                objMailmodoCampaignEmail.Category = Category;
                                lstMailmodoCampaignEmail.Add(objMailmodoCampaignEmail);
                            }

                            objMailModoAction.AddMailmodoCampaignEmailLst(lstMailmodoCampaignEmail);
                            // update status in master table 

                            //MailModoCampaignMaster objMailModoCampaignMaster = new MailModoCampaignMaster();
                            //objMailModoCampaignMaster = objMailModoAction.GetMailModoCampaignMasterByCampaignId(CampaignId);

                            objMailModoCampaignMaster.Status = "Completed";
                            objMailModoAction.UpdateMailmodoMasterData(objMailModoCampaignMaster);

                            TempData["data"] = "Record(s) Added successfully";
                            return RedirectToAction("GetMailModoMasterList", "MailModo");
                        }
                        else
                        {
                            TempData["data"] = "Email already inserted in MailmodoCampaignEmail";
                            return View();
                        }
                    }

                }
                else
                {
                    TempData["data"] = "Please select file for insert email";
                    return View();

                }
            }
           catch(Exception ex)
            {
                UtilMethods.WriteLogs("Error occurred during Add CampaignEmail " + ex.Message.ToString());
                TempData["data"] = "Error occurred during insert data";
                return View();
            }


        }

        [HttpPost]
        public JsonResult MailModoAutoCompleteCategory(string prefix)
        {
            MailModoAction objMailModoAction  = new MailModoAction();

            IList<string> lsMailModoEmailCategory = objMailModoAction.GetMailModoEmailcategories(prefix);

            return Json(lsMailModoEmailCategory);
        }
        

        #region Get MailModo Master List
        public ActionResult GetMailModoMasterList()
        {
            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }

            MailModoAction objMailModoAction = new MailModoAction();
            List<MailModoCampaignMaster> lstMailModoCampaignMaster = objMailModoAction.GetAlllMailModoCampaignMaster();

            ViewBag.Data = lstMailModoCampaignMaster;
            return View();
        }
        #endregion

        #region View MailModo Master List
        [HttpPost]
        //[Authorize(Roles = ApplicationRoles.Admin)]
        public JsonResult GetMailModoMasterList(DatatableGridRequestQueryStringModel parameters, string search, string status)
        {
            try
            {

                if (string.IsNullOrEmpty(search))
                    search = string.Empty;

                status = "Pending";
                int page = 1, pageSize = 20;
                string sortField = string.Empty, sortDirection = string.Empty;
                if (string.IsNullOrEmpty(search))
                    search = string.Empty;

                if (parameters.start != 0)
                    page = (parameters.start / parameters.length) + 1;
                if (parameters.length != 0)
                    pageSize = Convert.ToInt32(parameters.length);

                MailModoAction objMailModoAction = new MailModoAction();

                List<sp_GetMailModoCampaignMasterList_Result> lstControllerData = objMailModoAction.GetMailModoCampaignMasterList(page, pageSize, search, status);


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

        public ActionResult AddCampaign()
        {
            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }
            return View();
        }

        [HttpPost]

        public ActionResult AddCampaign(MailModoCampaignEmailModel objMailModoCampaignEmailModel, HttpPostedFileBase postedFeedbackFile)
        {
            string filePath = string.Empty;
            try
            {
                if (postedFeedbackFile != null)
                {
                    // check if campaing id is pending in master table then process the records 

                    MailModoAction objMailModoAction = new MailModoAction();

                    string CampaignId = objMailModoCampaignEmailModel.CampaignId.ToString();
                    string Category = objMailModoCampaignEmailModel.Category.ToString();

                    MailModoCampaignMaster objMailModoCampaignMaster = objMailModoAction.GetMailModoCampaignMasterByCampaignId(CampaignId);

                    if (objMailModoCampaignMaster == null)
                    {
                        //TempData["data"] = "Campaign id not exits in Master table";

                        objMailModoCampaignMaster = new MailModoCampaignMaster();

                        objMailModoCampaignMaster.CampaignId = objMailModoCampaignEmailModel.CampaignId;
                        objMailModoCampaignMaster.CampaignName = objMailModoCampaignEmailModel.CampaignName;
                        objMailModoCampaignMaster.Status = "Pending";

                        objMailModoAction.AddMailModoCampaignMaster(objMailModoCampaignMaster);

                        string path = Server.MapPath("~/CSVMailmodoCampaignEmail/");
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }

                        filePath = path + Path.GetFileName(postedFeedbackFile.FileName.Substring(0, postedFeedbackFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                        string extension = Path.GetExtension(postedFeedbackFile.FileName);
                        postedFeedbackFile.SaveAs(filePath + extension);

                        //Read the contents of CSV file.

                        List<CSVMailmodoCampaignEmailModel> MailmodoCampaignEmailData = System.IO.File.ReadAllLines(filePath + extension)
                                                       .Skip(1)
                                                       .Select(v => MailmodoCampaignEmailCSV.FromMailmodoCampaignEmailCSV(v))
                                                       .ToList();

                        IList<MailmodoCampaignEmail> lstMailmodoCampaignEmail = new List<MailmodoCampaignEmail>();

                        MailmodoCampaignEmail objMailmodoCampaignEmail = null;


                        foreach (CSVMailmodoCampaignEmailModel objCSVMailmodoCampaignEmailModel in MailmodoCampaignEmailData)
                        {
                            objMailmodoCampaignEmail = new MailmodoCampaignEmail();

                            objMailmodoCampaignEmail.LeadEmail = objCSVMailmodoCampaignEmailModel.LeadEmail;
                            objMailmodoCampaignEmail.CampaignId = CampaignId;
                            objMailmodoCampaignEmail.CampaignName = objMailModoCampaignMaster.CampaignName;
                            objMailmodoCampaignEmail.Status = objCSVMailmodoCampaignEmailModel.Status;
                            objMailmodoCampaignEmail.Status = Category;
                            lstMailmodoCampaignEmail.Add(objMailmodoCampaignEmail);
                        }

                        objMailModoAction.AddMailmodoCampaignEmailLst(lstMailmodoCampaignEmail);
                        // update status in master table 

                        //MailModoCampaignMaster objMailModoCampaignMaster = new MailModoCampaignMaster();
                        //objMailModoCampaignMaster = objMailModoAction.GetMailModoCampaignMasterByCampaignId(CampaignId);

                        objMailModoCampaignMaster.Status = "Completed";
                        objMailModoAction.UpdateMailmodoMasterData(objMailModoCampaignMaster);

                        TempData["data"] = "Record(s) Added successfully";
                        return RedirectToAction("GetMailModoMasterList", "MailModo");
                    }

                    else
                    {
                        //string CampaignName = objMailModoMasterModel.CampaignName.Trim();

                        //string CampaignStatus = objMailModoAction.MailModoCampaignStatus(objMailModoMasterModel.CampaignId);

                        if (objMailModoCampaignMaster.Status == "Pending")
                        {
                            string path = Server.MapPath("~/CSVMailmodoCampaignEmail/");
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            filePath = path + Path.GetFileName(postedFeedbackFile.FileName.Substring(0, postedFeedbackFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                            string extension = Path.GetExtension(postedFeedbackFile.FileName);
                            postedFeedbackFile.SaveAs(filePath + extension);

                            //Read the contents of CSV file.

                            List<CSVMailmodoCampaignEmailModel> MailmodoCampaignEmailData = System.IO.File.ReadAllLines(filePath + extension)
                                                           .Skip(1)
                                                           .Select(v => MailmodoCampaignEmailCSV.FromMailmodoCampaignEmailCSV(v))
                                                           .ToList();

                            IList<MailmodoCampaignEmail> lstMailmodoCampaignEmail = new List<MailmodoCampaignEmail>();

                            MailmodoCampaignEmail objMailmodoCampaignEmail = null;


                            foreach (CSVMailmodoCampaignEmailModel objCSVMailmodoCampaignEmailModel in MailmodoCampaignEmailData)
                            {
                                objMailmodoCampaignEmail = new MailmodoCampaignEmail();

                                objMailmodoCampaignEmail.LeadEmail = objCSVMailmodoCampaignEmailModel.LeadEmail;
                                objMailmodoCampaignEmail.CampaignId = CampaignId;
                                objMailmodoCampaignEmail.CampaignName = objMailModoCampaignMaster.CampaignName;
                                objMailmodoCampaignEmail.Status = objCSVMailmodoCampaignEmailModel.Status;
                                objMailmodoCampaignEmail.Category = Category;
                                lstMailmodoCampaignEmail.Add(objMailmodoCampaignEmail);
                            }

                            objMailModoAction.AddMailmodoCampaignEmailLst(lstMailmodoCampaignEmail);
                            // update status in master table 

                            //MailModoCampaignMaster objMailModoCampaignMaster = new MailModoCampaignMaster();
                            //objMailModoCampaignMaster = objMailModoAction.GetMailModoCampaignMasterByCampaignId(CampaignId);

                            objMailModoCampaignMaster.Status = "Completed";
                            objMailModoAction.UpdateMailmodoMasterData(objMailModoCampaignMaster);

                            TempData["data"] = "Record(s) Added successfully";
                            return RedirectToAction("GetMailModoMasterList", "MailModo");
                        }
                        else
                        {
                            TempData["data"] = "Email already inserted in MailmodoCampaignEmail";
                            //return RedirectToAction("GetMailModoMasterList", "MailModo");
                            return View();
                        }
                    }

                }
                else
                {
                    TempData["data"] = "Please select file for insert email";
                    return View();
                }
            }
            catch(Exception ex)
            {
                UtilMethods.WriteLogs("Error occurred during insert data in AddCampaign " + ex.Message.ToString());
                TempData["data"] = "Error occurred during insert data";
                return View();

            }
            
        }


        public JsonResult GetMailModoTransactionalList(DatatableGridRequestQueryStringModel parameters, string search, string status,int userid)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    search = string.Empty;

                status = "Pending";
                int page = 1, pageSize = 20;
                string sortField = string.Empty, sortDirection = string.Empty;
                if (string.IsNullOrEmpty(search))
                    search = string.Empty;

                if (parameters.start != 0)
                    page = (parameters.start / parameters.length) + 1;
                if (parameters.length != 0)
                    pageSize = Convert.ToInt32(parameters.length);

                MailModoAction objMailModoAction = new MailModoAction();

                List<sp_GetMailmodoTransactionalList_Result> lstControllerData = objMailModoAction.GetMailmodoTransactionalList(page, pageSize, search, userid);

               

                if (lstControllerData != null && lstControllerData.Count > 0)
                {
                    //var total = Convert.ToInt32(lstControllerData.FirstOrDefault().TotalCount);
                    return Json(new DatatableGridModel
                    {
                        recordsTotal = 0,
                        recordsFiltered = 0,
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


        //public ActionResult GetMailModoTransactionalListByuserid(int userid)
        //{
        //    List<MailmodoTransactional> lstControllerData = new List<MailmodoTransactional>();
        //    try
        //    {

        //        MailModoAction objMailModoAction = new MailModoAction();
        //        lstControllerData = objMailModoAction.GetAlllstlstMailmodoTransactionalByUserId(userid);

        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //    return View(lstControllerData);
        //}


    }
}