using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class FeedbackController : Controller
    {
        // GET: Feedback
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult UserFeedback()
        {
            return View();
        }

        public ActionResult FeedbackThanks()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UserFeedback(FeedbackModel objFeedbackModel)
        {
             FeedbackAction objFeedbackAction = new FeedbackAction();

            Feedback objFeedback = new Feedback();

            objFeedback.FullName = objFeedbackModel.FullName;
            objFeedback.Email = objFeedbackModel.Email;
            objFeedback.College = objFeedbackModel.College;
            objFeedback.Stream = objFeedbackModel.Stream;
            objFeedback.City = objFeedbackModel.City;
            objFeedback.Phone = objFeedbackModel.Phone;
            objFeedback.LogisticsPlateform = objFeedbackModel.LogisticsPlateform;
            objFeedback.LogisticsCoordination = objFeedbackModel.LogisticsCoordination;
            objFeedback.LogisticsLearning = objFeedbackModel.LogisticsLearning;
            objFeedback.LogisticsService = objFeedbackModel.LogisticsService;
            if(objFeedbackModel.TopicDefinitely)
                objFeedback.TopicDefinitely = "Definitely";
            if (objFeedbackModel.TopicProbably)
                objFeedback.TopicProbably = "Probably";
            if (objFeedbackModel.TopicMay)
                objFeedback.TopicMay = "May or May not";
            if (objFeedbackModel.TopicProbablyNot)
                objFeedback.TopicProbablyNot = "Probably not";
            if (objFeedbackModel.TopicDefinitelyNot)
                objFeedback.TopicDefinitelyNot = "Definitely not";
            objFeedback.Activity = objFeedbackModel.Activity;
            objFeedback.Informative = objFeedbackModel.Informative;
            objFeedback.Recommend = objFeedbackModel.Recommend;
            objFeedback.HearAboutUs = objFeedbackModel.HearAboutUs;
            if (objFeedbackModel.InterestedDemo)
                objFeedback.InterestedDemo = "Demo session for LedX Online Certificate Courses";
            if (objFeedbackModel.InterestedCertified)
                objFeedback.InterestedCertified = "Certified Webinars, Workshops & Bootcamps by Industry Experts";
            if (objFeedbackModel.InterestedMentorship)
                objFeedback.InterestedMentorship = "LedX Mentorship Programme";
            if (objFeedbackModel.InterestedAssistance)
                objFeedback.InterestedAssistance = "Law School Assistance";
            if (objFeedbackModel.InterestedConsultation)
                objFeedback.InterestedConsultation = "Purchase Consultation - to help you choose the best available services/products for you";
            objFeedback.Experience = objFeedbackModel.Experience;
            objFeedback.LedXNewsletter = objFeedbackModel.LedXNewsletter;
            objFeedback.CreatedOn = DateTime.Now;

            objFeedbackAction.AddFeedback(objFeedback);

            return RedirectToAction("FeedbackThanks", "Feedback");

            //return View();
        }

     
    }
}