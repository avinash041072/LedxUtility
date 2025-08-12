using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class EventsController : Controller
    {
        // GET: Events
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Feedback()
        {
            TempData["data"] = "";
            EventMasterAction objEventMasterAction = new EventMasterAction();
            List<EventMaster> lstEventMaster = objEventMasterAction.GetAllEvents();

            ViewBag.Data = lstEventMaster;


            return View();
        }

        [HttpPost]
        
        public ActionResult Feedback(EventQuizModel objEventQuizModel, HttpPostedFileBase postedFeedbackFile)
        {
            string filePath = string.Empty;

            if (postedFeedbackFile != null)
            {
                string path = Server.MapPath("~/CSVFeedbackAdd/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filePath = path + Path.GetFileName(postedFeedbackFile.FileName.Substring(0, postedFeedbackFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                string extension = Path.GetExtension(postedFeedbackFile.FileName);
                postedFeedbackFile.SaveAs(filePath + extension);

                //Read the contents of CSV file.

                List<CSVFeedbackModel> FeedbackData = System.IO.File.ReadAllLines(filePath + extension)
                                               .Skip(1)
                                               .Select(v => FeedbackCSV.FromFeedbackCSV(v))
                                               .ToList();

                IList<Feedback> lstFeedback = new List<Feedback>();

                Feedback objFeedback = null;
                CSVFilesAction objCSVFilesAction = new CSVFilesAction();
                EventMasterAction objEvent1MasterAction = new EventMasterAction();

                int EventId = Convert.ToInt32(objEventQuizModel.EventId);
                string EventName = objEvent1MasterAction.GetEventNameById(Convert.ToInt32(objEventQuizModel.EventId));
                int FBITP = 0;
                int FBITE = 0;
                int FBBC = 0;
                int AvgFBITP = 1;
                int AvgFBITE = 1;
                int AvgFBBC = 1;
                int FinalStatus = 0;

                foreach (CSVFeedbackModel objCSVFeedbackModel in FeedbackData)
                {
                    objFeedback = new Feedback();
                    objFeedback.EventId = EventId;
                    objFeedback.EventName = EventName;

                    objFeedback.LoginEmail = objCSVFeedbackModel.LoginEmail;
                    objFeedback.FullName = objCSVFeedbackModel.FullName;
                    objFeedback.Email = objCSVFeedbackModel.Email;
                    objFeedback.College = objCSVFeedbackModel.College;

                    objFeedback.Stream = objCSVFeedbackModel.Stream;
                    objFeedback.PursuingYear = objCSVFeedbackModel.PursuingYear;
                    objFeedback.City = objCSVFeedbackModel.City;
                    objFeedback.Phone = objCSVFeedbackModel.Phone;
                    objFeedback.LogisticsPlateform = objCSVFeedbackModel.LogisticsPlateform;

                    if (objFeedback.LogisticsPlateform == "Not satisfied")
                    {
                        FBITP = 0;
                        AvgFBITP = 1;
                    }
                    else if (objFeedback.LogisticsPlateform == "Somewhat Satisfied")
                    {
                        FBITP = 6;
                        AvgFBITP = 1;
                    }
                    else if (objFeedback.LogisticsPlateform == "Satisfied")
                    {
                        FBITP = 8;
                        AvgFBITP = 1;
                    }
                    else if (objFeedback.LogisticsPlateform == "Very Satisfied")
                    {
                        FBITP = 10;
                        AvgFBITP = 1;
                    }

                    objFeedback.LogisticsCoordination = objCSVFeedbackModel.LogisticsCoordination;

                    if (objFeedback.LogisticsCoordination == "Not satisfied")
                    {
                        //FBITP = FBITP + 0;
                        AvgFBITP++;
                    }
                    else if (objFeedback.LogisticsCoordination == "Somewhat Satisfied")
                    {
                        FBITP = FBITP + 6;
                        AvgFBITP++;
                    }
                    else if (objFeedback.LogisticsCoordination == "Satisfied")
                    {
                        FBITP = FBITP + 8;
                        AvgFBITP++;
                    }
                    else if (objFeedback.LogisticsCoordination == "Very Satisfied")
                    {
                        FBITP = FBITP + 10;
                        AvgFBITP++;
                    }

                    objFeedback.LogisticsLearning = objCSVFeedbackModel.LogisticsLearning;

                    if (objFeedback.LogisticsLearning == "Not satisfied")
                    {
                       // FBITP = FBITP + 0;
                        AvgFBITP++;
                    }
                    else if (objFeedback.LogisticsLearning == "Somewhat Satisfied")
                    {
                        FBITP = FBITP + 6;
                        AvgFBITP++;
                    }
                    else if (objFeedback.LogisticsLearning == "Satisfied")
                    {
                        FBITP = FBITP + 8;
                        AvgFBITP++;
                    }
                    else if (objFeedback.LogisticsLearning == "Very Satisfied")
                    {
                        FBITP = FBITP + 10;
                        AvgFBITP++;
                    }
                    objFeedback.LogisticsService = objCSVFeedbackModel.LogisticsService;

                    if (objFeedback.LogisticsService == "Not satisfied")
                    {
                       // FBITP = FBITP + 0;
                        AvgFBITP++;
                    }
                    else if (objFeedback.LogisticsService == "Somewhat Satisfied")
                    {
                        FBITP = FBITP + 6;
                        AvgFBITP++;
                    }
                    else if (objFeedback.LogisticsService == "Satisfied")
                    {
                        FBITP = FBITP + 8;
                        AvgFBITP++;
                    }
                    else if (objFeedback.LogisticsService == "Very Satisfied")
                    {
                        FBITP = FBITP + 10;
                        AvgFBITP++;
                    }

                    objFeedback.Recommend = objCSVFeedbackModel.Recommend;
                    objFeedback.HearAboutUs = objCSVFeedbackModel.HearAboutUs;
                    objFeedback.Experience = objCSVFeedbackModel.Experience;
                    objFeedback.LedXNewsletter = objCSVFeedbackModel.LedXNewsletter;
                    //if (objFeedback.LedXNewsletter == "Yes")
                    //{
                    //    FBITE = 10;
                    //    AvgFBITE = 1;
                    //}
                    //else if (objFeedback.LedXNewsletter == "Maybe")
                    //{
                    //    FBITE = 7;
                    //    AvgFBITE = 1;
                    //}
                    //else
                    //{
                    //    FBITE = 3;
                    //    AvgFBITE = 1;
                    //}

                    objFeedback.TopicDefinitely = objCSVFeedbackModel.TopicDefinitely;
                    if (objFeedback.TopicDefinitely != null)
                    {
                        FBITP = FBITP + 10;
                        AvgFBITP++;
                    }

                    objFeedback.TopicProbably = objCSVFeedbackModel.TopicProbably;
                    if (objFeedback.TopicProbably != null)
                    {
                        FBITP = FBITP + 8;
                        AvgFBITP++;
                    }
                    objFeedback.TopicMay = objCSVFeedbackModel.TopicMay;
                    if (objFeedback.TopicMay != null)
                    {
                        FBITP = FBITP + 6;
                        AvgFBITP++;
                    }
                    objFeedback.TopicProbablyNot = objCSVFeedbackModel.TopicProbablyNot;
                    if (objFeedback.TopicProbablyNot != null)
                    {
                        FBITP = FBITP + 2;
                        AvgFBITP++;
                    }
                    objFeedback.TopicDefinitelyNot = objCSVFeedbackModel.TopicDefinitelyNot;
                    if (objFeedback.TopicDefinitelyNot != null)
                    {
                        //FBITP = FBITP + 0;
                        AvgFBITP++;
                    }
                     
                    objFeedback.InterestedDemo = objCSVFeedbackModel.InterestedDemo;
                    objFeedback.InterestedCertified = objCSVFeedbackModel.InterestedCertified;
                    objFeedback.InterestedMentorship = objCSVFeedbackModel.InterestedMentorship;
                    objFeedback.InterestedConsultation = objCSVFeedbackModel.InterestedConsultation;

                    if (objFeedback.InterestedDemo != null || objFeedback.InterestedCertified != null)
                    {
                        FBITP = FBITP + 8;
                        AvgFBITP++;
                    }
                    if (objFeedback.InterestedMentorship != null)
                    {
                        FBITE = FBITE + 9;
                        AvgFBITE++;
                    }
                    if (objFeedback.InterestedConsultation != null)
                    {
                        FBITP = FBITP + 10;
                        AvgFBITP++;
                    }
                    
                    //objFeedback.InterestedAssistance = objCSVFeedbackModel.InterestedAssistance;
                    //if (objFeedback.InterestedAssistance != null)
                    //{
                    //    FBITE = FBITE + 3;
                    //    AvgFBITE++;
                    //}
                   
                    objFeedback.Informative = objCSVFeedbackModel.Informative;

                    

                    objFeedback.FinalStatus = (objFeedback.FBITP + objFeedback.FBITE) / 2;

                    objFeedback.Notes = objEventQuizModel.Notes;
                    objFeedback.UserId = 1;
                    objFeedback.CreatedBy = 1;
                    objFeedback.CreatedOn = DateTime.Now;

                    objFeedback.ActivityPrice = objCSVFeedbackModel.ActivityPrice;
                    objFeedback.ActivityResource = objCSVFeedbackModel.ActivityResourcePerson;
                    objFeedback.ActivityCareer = objCSVFeedbackModel.ActivityCareerBenefits;
                    objFeedback.ActivityCertificate = objCSVFeedbackModel.ActivityCertificateAffiliation;

                    FBITP = FBITP + 10;
                    AvgFBITP++;

                    objFeedback.IntershipAssistence = objCSVFeedbackModel.InternshipAssistance;
                    if (objCSVFeedbackModel.FinanciallyWeaker.Equals("Yes"))
                        objFeedback.FinanciallyWeaker = true;
                    else
                        objFeedback.FinanciallyWeaker = false;

                    if (objFeedback.FinanciallyWeaker == true)
                    {
                        FBBC = 0;
                        AvgFBBC = 1;
                    }
                    else 
                    {
                        FBBC = 10;
                        AvgFBBC = 1;
                    }

                    if (objCSVFeedbackModel.AvailScholarship.Equals("Yes"))
                        objFeedback.Availscholarship = true;
                    else
                        objFeedback.Availscholarship = false;

                    if (objFeedback.Availscholarship == true)
                    {
                        FBITP = FBITP + 10;
                        AvgFBITP++;
                    }
                    else
                    {
                        AvgFBITP++;
                    }

                    if (objCSVFeedbackModel.ForeignLLMGuidance.Equals("Yes"))
                        objFeedback.ForeignLLMGuidance = true;
                    else
                        objFeedback.ForeignLLMGuidance = false;

                    if (objFeedback.ForeignLLMGuidance == true)
                    {
                        FBBC = FBBC + 10;
                        AvgFBBC++;
                    }
                    else
                    {
                        AvgFBBC++;
                    }

                    objFeedback.Prospectivecareerpath = objCSVFeedbackModel.ProspectiveCareer;

                    objFeedback.FBITP = (FBITP / AvgFBITP);
                    //objFeedback.FBITE = (FBITE / AvgFBITE);
                    objFeedback.FBBC = (FBBC / AvgFBBC);

                    // Add new field
                    //if (objCSVFeedbackModel.EnrollMentorship.Equals("Yes"))
                    //    objFeedback.EnrollMentorship = true;
                    //else
                    //    objFeedback.EnrollMentorship = false;



                    //objFeedback.InToPNotInt = objCSVFeedbackModel.InToPNotInt;
                    //                    objFeedback.InToPCorRes = objCSVFeedbackModel.InToPCorRes;
                    //                    objFeedback.InToPWhiteCollarCrime = objCSVFeedbackModel.InToPWhiteCollarCrime;
                    //                    objFeedback.InToPContractLaw = objCSVFeedbackModel.InToPContractLaw;
                    //                    objFeedback.InToPCompanyLaw = objCSVFeedbackModel.InToPCompanyLaw;
                    //                    objFeedback.InToPPatentLaw = objCSVFeedbackModel.InToPPatentLaw;
                    //objFeedback.InToPTrademarkLaw = objCSVFeedbackModel.InToPTrademarkLaw;
                    //                    objFeedback.IntCopyrightLaw = objCSVFeedbackModel.IntCopyrightLaw;
                             
                    //objFeedback.InToPCompetitionLaw = objCSVFeedbackModel.InToPCompetitionLaw;
                    //                    objFeedback.InTIntTaxationLaw = objCSVFeedbackModel.InTIntTaxationLaw;
                    //objFeedback.IntGeoIndandLaw = objCSVFeedbackModel.IntGeoIndandLaw;
            
                    lstFeedback.Add(objFeedback);
                }

                objCSVFilesAction.AddFeedbackLst(lstFeedback);

            }

            EventMasterAction objEventMasterAction = new EventMasterAction();
            List<EventMaster> lstEventMaster = objEventMasterAction.GetAllEvents();

            ViewBag.Data = lstEventMaster;

            TempData["data"] = "Record(s) Added successfully";

            return View();
        }


        [HttpGet]
        public ActionResult Quiz()
        {
            SessionStore.SetSessionValue(SessionStore.CSVData.EVENTQUIZ, null);
            EventMasterAction objEventMasterAction = new EventMasterAction();

            List<EventMaster>  lstEventMaster = objEventMasterAction.GetAllEvents();

            ViewBag.Data = lstEventMaster;
            return View();
        }
   
       [HttpPost]
        public ActionResult Quiz(EventQuizModel objEventQuizModel, HttpPostedFileBase postedSourceFile)
        {
            string filePath = string.Empty;

            if (postedSourceFile != null)
            {
                string path = Server.MapPath("~/CSVQuizAdd/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filePath = path + Path.GetFileName(postedSourceFile.FileName.Substring(0, postedSourceFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                string extension = Path.GetExtension(postedSourceFile.FileName);
                postedSourceFile.SaveAs(filePath + extension);

                //Read the contents of CSV file.

                List<CSVEventQuizModel> QuizData = System.IO.File.ReadAllLines(filePath + extension)
                                               .Skip(1)
                                               .Select(v => EventQuizCSV.FromEventQuizCSV(v))
                                               .ToList();

                IList<EventQuiz> lstEventQuiz = new List<EventQuiz>();

                EventQuiz objEventQuiz = null;
                CSVFilesAction objCSVFilesAction = new CSVFilesAction();
                EventMasterAction objEvent1MasterAction = new EventMasterAction();

                int EventId = Convert.ToInt32(objEventQuizModel.EventId);
                string EventName = objEvent1MasterAction.GetEventNameById(Convert.ToInt32(objEventQuizModel.EventId));
                string SelectQuizType = objEventQuizModel.QuizNo;

                foreach (CSVEventQuizModel objCSVEventQuizModel in QuizData)
                {
                    objEventQuiz = new EventQuiz();
                    objEventQuiz.EventId = EventId;
                    objEventQuiz.EventName = EventName;
                    objEventQuiz.SelectQuizType = SelectQuizType;

                    objEventQuiz.LoginEmail     = objCSVEventQuizModel.LoginEmail;
                    objEventQuiz.Email          = objCSVEventQuizModel.Email;
                    objEventQuiz.FullName       = objCSVEventQuizModel.FullName;
                               
                    objEventQuiz.Phone          = objCSVEventQuizModel.Phone;
                    objEventQuiz.CurrentStatus = objCSVEventQuizModel.CurrentStatus;
                    objEventQuiz.College        = objCSVEventQuizModel.College;
                    objEventQuiz.SelectQuizType = objEventQuizModel.QuizNo;
                    objEventQuiz.Question1      = objCSVEventQuizModel.Question1;
                    objEventQuiz.Question2      = objCSVEventQuizModel.Question2;
                    objEventQuiz.Question3      = objCSVEventQuizModel.Question3;
                    objEventQuiz.Question4      = objCSVEventQuizModel.Question4;
                    objEventQuiz.Question5      = objCSVEventQuizModel.Question5;
                    objEventQuiz.Notes          = objEventQuizModel.Notes;

                    //objEventQuiz.UserId         = 1;
                    objEventQuiz.CreatedBy      =  ((UtilUser) SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERDETAILS)).Id;
                    objEventQuiz.CreatedOn      = DateTime.Now;
                    
                    lstEventQuiz.Add(objEventQuiz);
                }

                objCSVFilesAction.AddEventQuizLst(lstEventQuiz);

            }

            EventMasterAction objEventMasterAction = new EventMasterAction();
            List<EventMaster> lstEventMaster = objEventMasterAction.GetAllEvents();

            ViewBag.Data = lstEventMaster;
            TempData["data"] = "Record(s) Added successfully";

            return View();
        }
        
        [HttpPost]
        public JsonResult GetQuizList(DatatableGridRequestQueryStringModel parameters, string search, string searchQuizNo, string searchEventId,string range)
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

                EventAction objEventAction = new EventAction();

                List<sp_GetEventQuizList_Result> lstEventQuizrData = objEventAction.GetEventQuizList(page, pageSize, search, searchQuizNo, range);

                SessionStore.SetSessionValue(SessionStore.CSVData.EVENTQUIZ, lstEventQuizrData);


                if (lstEventQuizrData != null && lstEventQuizrData.Count > 0)
                {
                    var total = Convert.ToInt32(lstEventQuizrData.FirstOrDefault().TotalCount);
                    return Json(new DatatableGridModel
                    {
                        recordsTotal = total,
                        recordsFiltered = total,
                        data = lstEventQuizrData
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


        [HttpPost]
        public JsonResult GetFeedbackList(DatatableGridRequestQueryStringModel parameters, string search, string searchInFields)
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

                EventAction objEventAction = new EventAction();

                List<sp_GetEventFeedback_Result> lstControllerData = objEventAction.GetEventFeedbackist(page, pageSize, search);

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

        public ActionResult EventSummary()
        {
            //TempData["data"] = "";
            //EventMasterAction objEventMasterAction = new EventMasterAction();
            //List<EventMaster> lstEventMaster = objEventMasterAction.GetAllEvents();

            //ViewBag.Data = lstEventMaster;


            return View();
        }

        [HttpPost]
        public JsonResult GetEventSummary(DatatableGridRequestQueryStringModel parameters, string search, string searchInFields)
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

                EventAction objEventAction = new EventAction();

                List<sp_GetFeedBackSummary_Result> lstControllerData = objEventAction.GetEventSummaryList(page, pageSize, search);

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


        [HttpPost]
        public ActionResult ExportQuizdataToCsv()
        {
            List<string> listQuizdatastring = new List<string>();



            List<sp_GetEventQuizList_Result> lstEventQuizrData  = (List<sp_GetEventQuizList_Result>)SessionStore.GetSessionValue(SessionStore.CSVData.EVENTQUIZ);

            string csv = String.Join(",", lstEventQuizrData.Select(x => x.ToString()).ToArray());
            //var lstData = new DataDbHandler().GetDetails();
            var sb = new StringBuilder();
            foreach (var data in lstEventQuizrData)
            {
                sb.AppendLine(data.Id + "," + data.LoginEmail + ","+data.Phone+", "+data.EventName+", "+data.Email);
            }

            DownloadReport(sb.ToString());

            //File(new UTF8Encoding().GetBytes(sb.ToString()), "text/csv", "Quizdata.csv");
            //SaveAndDownloadCsv(sb.ToString(), "Quizdatas", "Quizdata.csv");

            EventMasterAction objEventMasterAction = new EventMasterAction();
            List<EventMaster> lstEventMaster = objEventMasterAction.GetAllEvents();

            ViewBag.Message = "Common Records Exported successfully";

            return View("Quiz");
        }

        public FileResult DownloadReport(string datacsv)
        {
          
            return File(new UTF8Encoding().GetBytes(datacsv.ToString()), "text/csv", "export.csv");
        }

    }
}