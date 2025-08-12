using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class RegisteredUsersController : Controller
    {
        // GET: RegisteredUsers
        public ActionResult AddData()
        {
            SessionStore.SetSessionValue(SessionStore.CSVData.REGUSER, null);
            SessionStore.SetSessionValue(SessionStore.CSVData.PARTNER, null);
            SessionStore.SetSessionValue(SessionStore.CSVData.FEEDBACK, null);
            //OTHERDETAILS

            return View();
        }

        [HttpPost]
        public ActionResult AddData(CSVRegModel objCSVRegModel, string selectfiletype, HttpPostedFileBase postedSourceFile)
        {
            string filePath = string.Empty;

            if (postedSourceFile != null)
            {
                string path = Server.MapPath("~/CSVAdd/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filePath = path + Path.GetFileName(postedSourceFile.FileName.Substring(0, postedSourceFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                string extension = Path.GetExtension(postedSourceFile.FileName);
                postedSourceFile.SaveAs(filePath + extension);

                //Read the contents of CSV file.
                //string csvData = System.IO.File.ReadAllText(filePath + extension);

                //List<CSVRegModel> Data = System.IO.File.ReadAllLines(filePath + extension)
                //                               .Skip(1)
                //                               .Select(v => RegUserCSV.FromFacebookCSV(v))
                //                               .ToList();

                List<CSVRegModel> PartnerData = System.IO.File.ReadAllLines(filePath + extension)
                                               .Skip(1)
                                               .Select(v => RegUserCSV.FromPartnerCsv(v))
                                               .ToList();

                SessionStore.SetSessionValue(SessionStore.CSVData.PARTNER, PartnerData);
                SessionStore.SetSessionValue(SessionStore.CSVData.FILETYPE, selectfiletype + "," + objCSVRegModel.remark + "," + objCSVRegModel.notes);

                return RedirectToAction("Preview", "RegisteredUsers");

            }

            return View();
        }

        public ActionResult Preview()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Preview(string Submit)
        {
            IList<ProcessPartner> lstPartnersToProcess = new List<ProcessPartner>();
            ProcessPartner objProcessPartner = null;
            CSVFilesAction objCSVFilesAction = new CSVFilesAction();

            string[] spdata = ((string)SessionStore.GetSessionValue(SessionStore.CSVData.FILETYPE)).Split(',');

            string Selectfiletype = spdata[0];
            string Remark = spdata[1];
            string Notes = spdata[2];

            if (Selectfiletype.Equals("rdoRegUsers"))
            {
                foreach (CSVRegModel objCSVRegModel in (List<CSVRegModel>)SessionStore.GetSessionValue(SessionStore.CSVData.PARTNER))
                {
                    objProcessPartner = new ProcessPartner();

                    objProcessPartner.College = objCSVRegModel.college;
                    objProcessPartner.Committe = objCSVRegModel.committee;
                    objProcessPartner.Email = objCSVRegModel.email;
                    objProcessPartner.ContactPerson = objCSVRegModel.userName;
                    objProcessPartner.Designation = objCSVRegModel.designation;
                    objProcessPartner.Phone = objCSVRegModel.phone;
                    objProcessPartner.EventLink = objCSVRegModel.eventLink;
                    objProcessPartner.Remark = Remark;
                    objProcessPartner.Notes = Notes;

                    lstPartnersToProcess.Add(objProcessPartner);
                }
            }
            objCSVFilesAction.AddPartnersLst(lstPartnersToProcess);

            return View();
        }

        #region Get Registered User List
        public ActionResult RegisteredUserList()
        {
            //if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            //{
            //    return RedirectToAction("UserLogin", "Home");
            //}

            //MailModoAction objMailModoAction = new MailModoAction();
            //List<MailModoCampaignMaster> lstMailModoCampaignMaster = objMailModoAction.GetAlllMailModoCampaignMaster();

            //ViewBag.Data = lstMailModoCampaignMaster;
            return View();
        }
        #endregion

        #region View Registered User List
        [HttpPost]
        //[Authorize(Roles = ApplicationRoles.Admin)]
        public JsonResult RegisteredUserList(DatatableGridRequestQueryStringModel parameters, string search, string status)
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

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();

                List<sp_GetRegisteredUsersList_Result> lstControllerData = objRegisteredUserAction.GetRegisteredUsersList(page, pageSize, search);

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





        public ActionResult SummaryRpt()
        {
            try
            {
                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();

                // call the store procedure to perform Action

                objRegisteredUserAction.SPProcessSummaryReport();


                List<rep_count> lstrep_count = objRegisteredUserAction.GetAllSummaryReport();

                ViewBag.reportData = lstrep_count;
            }
            catch { }
            return View();
        }

        public ActionResult SummaryReport()
        {
            try
            {
                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();

                // call the store procedure to perform Action

                objRegisteredUserAction.SPProcessSummaryReport();


                List<rep_count> lstrep_count = objRegisteredUserAction.GetAllSummaryReport();

                ViewBag.reportData = lstrep_count;
            }
            catch { }
            return View();
        }

        public ActionResult LastsevenDaysyReport()
        {

            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }


            return View();
        }



        #region Get reg users Master List
        public ActionResult GetRegUsersMasterList()
        {

            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }


            return View();
        }
        #endregion

        #region View  reg users List
        [HttpPost]
        //[Authorize(Roles = ApplicationRoles.Admin)]
        public JsonResult GetRegUsersMasterList(DatatableGridRequestQueryStringModel parameters, string search)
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

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();

                List<sp_GetRegUsersDetailReport_Result> lstRegUsersDetailReport = objRegisteredUserAction._GetRegUsersDetailReportList(page, pageSize, search);


                if (lstRegUsersDetailReport != null && lstRegUsersDetailReport.Count > 0)
                {
                    var total = Convert.ToInt32(lstRegUsersDetailReport.FirstOrDefault().TotalCount);
                    return Json(new DatatableGridModel
                    {
                        recordsTotal = total,
                        recordsFiltered = total,
                        data = lstRegUsersDetailReport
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

        public ActionResult GetTataOutboundListbyUserid(int userid)
        {
            if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            {
                return RedirectToAction("UserLogin", "Home");
            }


            TempData["UserId"] = userid;

            return View();
        }
        [HttpPost]
        public JsonResult GetTataOutboundListbyUserid1(DatatableGridRequestQueryStringModel parameters, string search, int userid)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    search = string.Empty;

                //int userid = 0;
               // string status = "Pending";

                int page = 1, pageSize = 20;
                string sortField = string.Empty, sortDirection = string.Empty;
                if (string.IsNullOrEmpty(search))
                    search = string.Empty;

                if (parameters.start != 0)
                    page = (parameters.start / parameters.length) + 1;
                if (parameters.length != 0)
                    pageSize = Convert.ToInt32(parameters.length);

                TataOutbondAction objTataOutbondAction = new TataOutbondAction();

                List<sp_GetTataOutboundTranslListByUserid_Result> lstTataOutbondReport = objTataOutbondAction.GetTataOutboundListByUserid(page, pageSize, search, userid);



                if (lstTataOutbondReport != null && lstTataOutbondReport.Count > 0)
                {
                    //var total = Convert.ToInt32(lstControllerData.FirstOrDefault().TotalCount);
                    return Json(new DatatableGridModel
                    {
                        recordsTotal = 0,
                        recordsFiltered = 0,
                        data = lstTataOutbondReport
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

        [HttpGet]
        public JsonResult GetBarchart()
        {

            List<LastSevenDaysRecord> lstLastSevenDaysRecord = null;
            LastSevenDayAction objLastSevenDayAction = new LastSevenDayAction();

            try

            {
                    //List < LastSevenDaysRecord > lstLastSevenDaysRecord = null;
                    //LastSevenDayAction objLastSevenDayAction = new LastSevenDayAction();


                    // call the store procedure to perform Action

                    objLastSevenDayAction.SPLastSevenDaysData();




                    lstLastSevenDaysRecord = objLastSevenDayAction.GetAlldata();
                     var selDate = string.Empty;
                    var RegisteredUser1 = string.Empty;
                    var RegUserVisits1 = string.Empty;

                    var PAIDUser1 = string.Empty;
                    var UVFromIP1 = string.Empty;
                    var UVFromSession1 = string.Empty;
                    var MostvisitedPage1 = string.Empty;

                    foreach (LastSevenDaysRecord item in lstLastSevenDaysRecord.ToList())
                    {

                        if (item.Type.Trim() == "Registered User")
                        {

                            RegisteredUser1 += item.RecordCount + ",";

                        // selDate += Convert.ToDateTime(item.DataDate).ToShortDateString() + ","; 

                        selDate += Convert.ToDateTime(item.DataDate).ToString("dd/MMM/yyyy") + ",";

                    }
                        if (item.Type.Trim() == "RegUserVisit")
                        {

                            RegUserVisits1 += item.RecordCount + ",";
                        }

                        if (item.Type.Trim() == "MostvisitedPage")
                        {

                            MostvisitedPage1 += item.RecordCount + ",";
                        }
                        if (item.Type.Trim() == "PAID User")
                        {

                            PAIDUser1 += item.RecordCount + ",";
                        }
                        if (item.Type.Trim() == "UVFromIP")
                        {

                            UVFromIP1 += item.RecordCount + ",";
                        }
                        if (item.Type.Trim() == "UVFromSession")
                        {

                            UVFromSession1 += item.RecordCount + ",";
                        }

                    }

                    var RegisteredUsers = RegisteredUser1.Substring(0, RegisteredUser1.LastIndexOf(','));
                    var RegUserVisits = RegUserVisits1.Substring(0, RegUserVisits1.LastIndexOf(','));

                    var MostvisitedPage = MostvisitedPage1.Substring(0, MostvisitedPage1.LastIndexOf(','));
                    var PAIDUser = PAIDUser1.Substring(0, PAIDUser1.LastIndexOf(','));

                    var UVFromIP = UVFromIP1.Substring(0, UVFromIP1.LastIndexOf(','));
                    var UVFromSession = UVFromSession1.Substring(0, UVFromSession1.LastIndexOf(','));

                    //var days = "Day 1" + "," + "Day 2" + "," + "Day 3" + "," + "Day 4" + "," + "Day 5" + "," + "Day 6" + "," + "Day 7";

                    var days = selDate.Substring(0, selDate.LastIndexOf(','));  

                    return Json(new
                    {
                        day = days,
                        Registered = RegisteredUsers,
                        RegUserVisit = RegUserVisits,
                        MostvisitedPages = MostvisitedPage,
                        PAIDUsers = PAIDUser,
                        UVFromIPs = UVFromIP,
                        UVFromSessions = UVFromSession
                    }, JsonRequestBehavior.AllowGet);

            }
            catch
            {

               
            }


            return Json(new
            {
                day = string.Empty,
                Registered = string.Empty,
                RegUserVisit = string.Empty,
                MostvisitedPages = string.Empty,
                PAIDUsers = string.Empty,
                UVFromIPs = string.Empty,
                UVFromSessions = string.Empty
            }, JsonRequestBehavior.AllowGet);


        }

        public ActionResult SevenDaysyReportRND()
        {

            return View();
        }



    }
}