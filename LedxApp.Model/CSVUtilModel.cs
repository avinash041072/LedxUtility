using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class CSVRegModel
    {
        public string userName { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string campaign { get; set; }
        public string college { get; set; }
        public string committee { get; set; }
        public string designation { get; set; }
        public string eventLink { get; set; }
        public string timestamp { get; set; }
        public string stream { get; set; }
        public string city { get; set; }
        public string rate { get; set; }
        public string platformFeedback { get; set; }
        public string satisfiedVirtualPlateform { get; set; }
        public string satisfiedCoordination { get; set; }
        public string satisfiedLearning { get; set; }
        public string satisfiedService { get; set; }
        public string recommendation { get; set; }
        public string whenYouHear { get; set; }
        public string wantOrganizeMoreSession { get; set; }
        public string experience { get; set; }
        public string remark { get; set; }
        public string notes { get; set; }
        public string userId { get; set; }
        public string bitrixLeadId { get; set; }
        public string bitrixContactId { get; set; }
    }

    public class CompareValues
    {
        public static string FromCsv(string csvLine)
        {
            string[] values = csvLine.Split(',');
           
            return values[0].Trim();
        }
        
    }

    public class RegUserCSV
    {
        public static CSVRegModel FromFacebookCSV(string csvLine)
        {
            string[] values = csvLine.Split(',');

            CSVRegModel objCSVRegModel = new CSVRegModel();

            objCSVRegModel.campaign = values[0].Trim();
            objCSVRegModel.userName = values[1].Trim();
            objCSVRegModel.email = values[2].Trim();
            objCSVRegModel.phone = values[3].Trim();

            return objCSVRegModel;
        }

        public static CSVRegModel FromPartnerCsv(string csvLine)
        {
            string[] values = csvLine.Split(',');

            CSVRegModel objCSVRegModel = new CSVRegModel();

            objCSVRegModel.college = values[0].Trim();
            objCSVRegModel.committee = values[1].Trim();
            objCSVRegModel.email = values[2].Trim();
            objCSVRegModel.userName = values[3].Trim();
            objCSVRegModel.designation = values[4].Trim();
            objCSVRegModel.phone = values[5].Trim();
            objCSVRegModel.eventLink = values[6].Trim();

            return objCSVRegModel;
        }

        public static CSVRegModel FromFeedbackCsv(string csvLine)
        {
            string[] values = csvLine.Split(',');

            CSVRegModel objCSVRegModel = new CSVRegModel();

            objCSVRegModel.college = values[0].Trim();
            objCSVRegModel.committee = values[1].Trim();
            objCSVRegModel.email = values[2].Trim();
            objCSVRegModel.userName = values[3].Trim();
            objCSVRegModel.designation = values[4].Trim();
            objCSVRegModel.phone = values[5].Trim();
            objCSVRegModel.eventLink = values[6].Trim();

            return objCSVRegModel;
        }
    }

    public class TataInboundModel
    {

        //public int Id { get; set; }
        public string Status { get; set; }
        public string CallDateTime { get; set; }
        public string ClientNo { get; set; }
        public string MyNo { get; set; }
        public string AutoAttended { get; set; }
        public string Department { get; set; }
        public string AnsweredByAgent { get; set; }
        public string NoAnsweredByAgent { get; set; }
        public int CallDuration { get; set; }
        public int InboundDuration { get; set; }
        public int OutboundDuration { get; set; }
        public string HangupCause { get; set; }
        public string Notes { get; set; }
        public string Recording { get; set; }
        public string Circle { get; set; }
        public string Operator { get; set; }
        public string ReasonKey { get; set; }
    }

    public class TataInboundCSV
    {
        public static TataInboundModel FromInboundCSV(string csvInbound)
        {
            string[] values = csvInbound.Split(',');

            TataInboundModel objTataInboundModel = new TataInboundModel();

            objTataInboundModel.Status = values[1].Trim();
            objTataInboundModel.CallDateTime = values[2].Trim();
            objTataInboundModel.ClientNo = values[4].Trim();
            objTataInboundModel.MyNo = values[5].Trim();
            objTataInboundModel.AutoAttended = values[7].Trim();
            objTataInboundModel.Department = values[8].Trim();
            objTataInboundModel.AnsweredByAgent = values[11].Trim();
            objTataInboundModel.NoAnsweredByAgent = values[12].Trim();
            objTataInboundModel.CallDuration = values[13] != "" ?  Convert.ToInt32(values[13]) : 0;
            objTataInboundModel.InboundDuration = values[14] != "" ? Convert.ToInt32(values[14]) : 0;
            objTataInboundModel.OutboundDuration = values[15] != "" ? Convert.ToInt32(values[15]) : 0;
            objTataInboundModel.HangupCause = values[16];
            objTataInboundModel.Notes = values[17];
            objTataInboundModel.Recording = values[19];
            objTataInboundModel.Circle = values[21];
            objTataInboundModel.Operator = values[22];
            objTataInboundModel.ReasonKey = values[23];

            return objTataInboundModel;
        }
    }

    public class TataOutboundModel
    {

        //public int Id { get; set; }
        public string Status { get; set; }
        public string CallDateTime { get; set; }
        public string ClientNo { get; set; }
        public string MyNo { get; set; }
        public int CallDuration { get; set; }
        public int InboundDuration { get; set; }
        public int OutboundDuration { get; set; }
        public string HangupCause { get; set; }
        public string Notes { get; set; }
        public string Recording { get; set; }
        public string Circle { get; set; }
        public string Operator { get; set; }
        public string ReasonKey { get; set; }
        public string AgentName { get; set; }
        public int AgentOnCallTime { get; set; }
    }

    public class TataOutboundCSV
    {
        public static TataOutboundModel FromOutboundCSV(string csvOutbound)
        {
            string[] values = csvOutbound.Split(',');

            TataOutboundModel objTataOutboundModel = new TataOutboundModel();

            objTataOutboundModel.Status = values[1].Trim();
            objTataOutboundModel.CallDateTime = values[2].Trim();
            objTataOutboundModel.ClientNo = values[4].Trim();
            objTataOutboundModel.MyNo = values[5].Trim();
            objTataOutboundModel.CallDuration = values[13] != "" ? Convert.ToInt32(values[13]) : 0;
            objTataOutboundModel.InboundDuration = values[14] != "" ? Convert.ToInt32(values[14]) : 0;
            objTataOutboundModel.OutboundDuration = values[15] != "" ? Convert.ToInt32(values[15]) : 0;
            objTataOutboundModel.HangupCause = values[16];
            objTataOutboundModel.Notes = values[17];
            objTataOutboundModel.Recording = values[19];
            objTataOutboundModel.Circle = values[21];
            objTataOutboundModel.Operator = values[22];
            objTataOutboundModel.ReasonKey = values[23];
            objTataOutboundModel.AgentName = values[26].Trim();
            objTataOutboundModel.AgentOnCallTime = values[27] != "" ? Convert.ToInt32(values[27]) : 0;

            return objTataOutboundModel;
        }
    }

    public class CSVEventQuizModel
    {

        public Nullable<int> EventId { get; set; }
        public string EventName { get; set; }
        public Nullable<int> UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string CurrentStatus { get; set; }
        public string College { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public string SelectQuizType { get; set; }
        public string Question1 { get; set; }
        public string Question2 { get; set; }
        public string Question3 { get; set; }
        public string Question4 { get; set; }
        public string Question5 { get; set; }
        public string Notes { get; set; }
        public string LoginEmail { get; set; }
    }

    public class EventQuizCSV
    {
        public static CSVEventQuizModel FromEventQuizCSV(string csvInbound)
        {
            string[] values = csvInbound.Split(',');

            CSVEventQuizModel objCSVEventQuizModel = new CSVEventQuizModel();

            objCSVEventQuizModel.LoginEmail = values[1].Trim();
            
            objCSVEventQuizModel.FullName = values[2].Trim();
            objCSVEventQuizModel.Email = values[3].Trim();
            objCSVEventQuizModel.Phone = values[4].Trim();
            objCSVEventQuizModel.CurrentStatus = values[5].Trim();
            objCSVEventQuizModel.College = values[6].Trim();
                     
            objCSVEventQuizModel.Question1 = values[7].Trim();
            objCSVEventQuizModel.Question2 = values[8].Trim();
            objCSVEventQuizModel.Question3 = values[9].Trim();
            objCSVEventQuizModel.Question4 = values[10].Trim();
            objCSVEventQuizModel.Question5 = values[11].Trim();



            return objCSVEventQuizModel;
        }
    }

    public class CSVFeedbackModel
    {

        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string College { get; set; }
        public string Stream { get; set; }
        public string PursuingYear { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public string LogisticsPlateform { get; set; }
        public string LogisticsCoordination { get; set; }
        public string LogisticsLearning { get; set; }
        public string LogisticsService { get; set; }
        public string TopicDefinitely { get; set; }
        public string TopicProbably { get; set; }
        public string TopicMay { get; set; }
        public string TopicProbablyNot { get; set; }
        public string TopicDefinitelyNot { get; set; }

        public string Activity { get; set; }
        public string ActivityPrice { get; set; }
        public string ActivityResourcePerson { get; set; }
        public string ActivityCareerBenefits { get; set; }
        public string ActivityCertificateAffiliation { get; set; }

        public string Informative { get; set; }
        public string Recommend { get; set; }
        public string HearAboutUs { get; set; }
        public string InterestedDemo { get; set; }
        public string InterestedCertified { get; set; }
        public string InterestedMentorship { get; set; }
        public string InterestedAssistance { get; set; }
        public string InterestedConsultation { get; set; }
        public string Experience { get; set; }
        public string LedXNewsletter { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> EventId { get; set; }
        public string EventName { get; set; }
        public Nullable<int> UserId { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public string LoginEmail { get; set; }
        public string Notes { get; set; }
        public string TopicDetail { get; set; }
        public string InterestedDetails { get; set; }
        public string InternshipAssistance { get; set; }
        public string FinanciallyWeaker { get; set; }
        public string AvailScholarship { get; set; }
        public string ForeignLLMGuidance { get; set; }
        public string ProspectiveCareer { get; set; }
        public string EnrollMentorship { get; set; }
        public string InToPNotInt { get; set; }
        public string InToPCorRes { get; set; }
        public string InToPWhiteCollarCrime { get; set; }
        public string InToPContractLaw { get; set; }
        public string InToPCompanyLaw { get; set; }
        public string InToPPatentLaw { get; set; }
        public string InToPTrademarkLaw { get; set; }
        public string InToPWhiteCrimeIndLaw { get; set; }
        public string InToPCompetitionLaw { get; set; }
        public string InTIntTaxationLaw { get; set; }
        public string InttoPurDetail { get; set; }
        public string IntCopyrightLaw { get; set; }
        public string IntGeoIndandLaw { get; set; }
    }

    public class FeedbackCSV
    {
        public static CSVFeedbackModel FromFeedbackCSV(string csvInbound)
        {

            csvInbound = csvInbound.Replace("  ", " ");
            csvInbound = csvInbound.Replace("\t", " ");
            csvInbound = csvInbound.Replace("\n", " ");

            csvInbound = Regex.Replace((csvInbound ?? "").Replace("'", @"\'").Trim(), @"[\r\n]+", " ");

            Regex.Replace(csvInbound, "[^a-zA-Z0-9_.]+", "", RegexOptions.Compiled);

            string[] values = csvInbound.Split(',');

            CSVFeedbackModel objCSVFeedbackModel = new CSVFeedbackModel();
            objCSVFeedbackModel.Email = values[1].Trim();
            objCSVFeedbackModel.FullName = values[2].Trim();
            //  objCSVFeedbackModel.Email = values[3].Trim();
            objCSVFeedbackModel.Phone = values[3].Trim();
            objCSVFeedbackModel.City = values[4].Trim();

            objCSVFeedbackModel.College = values[5].Trim();
            

            objCSVFeedbackModel.Stream = values[6].Trim();
            objCSVFeedbackModel.PursuingYear = values[7].Trim();

            objCSVFeedbackModel.LogisticsPlateform = values[8].Trim();
            objCSVFeedbackModel.LogisticsCoordination = values[9].Trim();
            objCSVFeedbackModel.LogisticsLearning = values[10].Trim();
            objCSVFeedbackModel.LogisticsService = values[11].Trim();

            objCSVFeedbackModel.TopicDetail = values[12].Trim(); //How likely are you to purchase an advanced or add on learning experience on this topic.

            var topicresults = objCSVFeedbackModel.TopicDetail.Split('|');

            foreach (string topic in topicresults)

            {
                if(topic.Trim() == "Probably")
                {
                                        objCSVFeedbackModel.TopicProbably = topic.ToString();
                }
                else if (topic.Trim() == "Definitely")
                {
                                        objCSVFeedbackModel.TopicDefinitely = topic.ToString();
                }
                else if (topic.Trim() == "May or May not")
                {
                                        objCSVFeedbackModel.TopicMay = topic.ToString();
                }
                else if (topic.Trim() == "Probably not")
                {
                                        objCSVFeedbackModel.TopicProbablyNot = topic.ToString();
                }
                else if (topic.Trim() == "Definitely not")
                {
                                        objCSVFeedbackModel.TopicDefinitelyNot = topic.ToString();
                  }
            }

           // objCSVFeedbackModel.Activity = values[13].Trim();//Which is the most relevant factor for you while deciding on enrolling for such activity? 
            var ActivityResults = values[13].Trim().Split('|');

            foreach (string activity in ActivityResults)
            {
                if (activity.Trim() == "Price")
                {
                    objCSVFeedbackModel.ActivityPrice = activity.ToString();
                }
                else if (activity.Trim() == "Resource Person")
                {
                    objCSVFeedbackModel.ActivityResourcePerson = activity.ToString();
                }
                else if (activity.Trim() == "Career Benefits")
                {
                    objCSVFeedbackModel.ActivityCareerBenefits = activity.ToString();
                }
                else if (activity.Trim() == "Certificate Affiliation")
                {
                    objCSVFeedbackModel.ActivityCertificateAffiliation = activity.ToString();
                }
            }

            objCSVFeedbackModel.Informative = values[14].Trim();//How would you rate this session in terms of being innovative & informative 
            objCSVFeedbackModel.Recommend = values[15].Trim();//How likely would you recommend this to a friend or colleague?
            objCSVFeedbackModel.HearAboutUs = values[16].Trim();//Where did you hear about us?

            objCSVFeedbackModel.InterestedDetails = values[17].Trim();//Which of the following would you be interested in? 

            var Interestedresults = objCSVFeedbackModel.InterestedDetails.Split('|');

            foreach (string InterestTopic in Interestedresults)

            {
                if (InterestTopic.Trim() == "Demo session for LedX Online Certificate Courses")
                {
                    objCSVFeedbackModel.InterestedDemo = InterestTopic.ToString();
                }
                else if ((InterestTopic.Trim() == "Workshops & Bootcamps by Industry Experts") || (InterestTopic.Trim() == "Certified Webinars"))
                {
                    objCSVFeedbackModel.InterestedCertified = "Certified Webinars, Workshops & Bootcamps by Industry Experts";
                }
                else if (InterestTopic.Trim() == "LedX Mentorship Programme")
                {
                    objCSVFeedbackModel.InterestedMentorship = InterestTopic.ToString();
                }
                //else if (InterestTopic.Trim() == "Law School Assistance")
                //{
                //    objCSVFeedbackModel.InterestedAssistance = InterestTopic.ToString();
                //}
                else if (InterestTopic.Trim() == "Purchase Consultation - to help you choose the best available services/products for you")
                {
                    objCSVFeedbackModel.InterestedConsultation = InterestTopic.ToString();
                }
            }

            objCSVFeedbackModel.InternshipAssistance = values[18].Trim();
            objCSVFeedbackModel.FinanciallyWeaker = values[19].Trim();
            objCSVFeedbackModel.AvailScholarship = values[20].Trim();
            objCSVFeedbackModel.ForeignLLMGuidance = values[21].Trim();
            objCSVFeedbackModel.ProspectiveCareer = values[22].Trim();

            objCSVFeedbackModel.Experience = values[23].Trim();//Please enter your experience with us.


            //objCSVFeedbackModel.InttoPurDetail = values[24].Trim();
            //var InttoPuesults = objCSVFeedbackModel.InttoPurDetail.Split('|');

            //foreach (string purresult in InttoPuesults)

            //{
            //    if (purresult.Trim() == "Not Interested")
            //    {
            //        objCSVFeedbackModel.InToPNotInt = purresult.ToString().Trim();
            //    }
            //    else if (purresult.Trim() == "Corporate Restructuring")
            //    {
            //        objCSVFeedbackModel.InToPCorRes = purresult.ToString().Trim();
            //    }
            //    else if (purresult.Trim() == "White Collar Crime")
            //    {
            //        objCSVFeedbackModel.InToPWhiteCollarCrime = purresult.ToString().Trim();
            //    }
            //    else if (purresult.Trim() == "Contract Law")
            //    {
            //        objCSVFeedbackModel.InToPContractLaw = purresult.ToString().Trim();
            //    }
            //    else if (purresult.Trim() == "Company Law")
            //    {
            //        objCSVFeedbackModel.InToPCompanyLaw = purresult.ToString().Trim();
            //    }

            //    else if (purresult.Trim() == "Patent Law")
            //    {
            //        objCSVFeedbackModel.InToPPatentLaw = purresult.ToString().Trim();
            //    }
            //    else if (purresult.Trim() == "Copyright Law")
            //    {
            //         objCSVFeedbackModel.IntCopyrightLaw = purresult.ToString().Trim();
                   
            //    }
            //    else if (purresult.Trim() == "Trademark Law")
            //    { 
            //        objCSVFeedbackModel.InToPTrademarkLaw = purresult.ToString().Trim();
            //    }
            //    else if (purresult.Trim() == "Geographical Indication and Law")
            //    {
            //       objCSVFeedbackModel.IntGeoIndandLaw = purresult.ToString();
            //    }
            //    else if (purresult.Trim() == "Competition Law")
            //    {
            //        objCSVFeedbackModel.InToPCompetitionLaw = purresult.ToString().Trim();
            //    }
            //    else if (purresult.Trim() == "International Taxation Law")
            //    {
            //         objCSVFeedbackModel.InTIntTaxationLaw = purresult.ToString().Trim();
            //    }
            //}

            //objCSVFeedbackModel.EnrollMentorship = values[24].Trim();
            //objCSVFeedbackModel.LedXNewsletter = values[18].Trim();//Do you want to receive LedX Newsletter, Reading Materials & Upcoming Activities Information 

            return objCSVFeedbackModel;
        }



        public class CSVMailmodoCampaignEmailModel
        {

            public int Id { get; set; }
            public string LeadEmail { get; set; }
            public string Status { get; set; }
            

        }

        public class MailmodoCampaignEmailCSV
        {
            public static CSVMailmodoCampaignEmailModel FromMailmodoCampaignEmailCSV(string csvInbound)
            {


                string[] values = csvInbound.Split(',');

                CSVMailmodoCampaignEmailModel objCSVMailmodoCampaignEmailModel = new CSVMailmodoCampaignEmailModel();
                objCSVMailmodoCampaignEmailModel.LeadEmail = values[1].Trim();


                var topen  = values[3].Trim();

                if (topen.Trim() != "0" &&  string.IsNullOrEmpty(objCSVMailmodoCampaignEmailModel.Status))
                {
                    objCSVMailmodoCampaignEmailModel.Status = "Open";
                }
                var click = values[5].Trim(); 

                if (click.Trim() != "0" && string.IsNullOrEmpty(objCSVMailmodoCampaignEmailModel.Status))
                {
                    objCSVMailmodoCampaignEmailModel.Status = "Click";
                }
                var unsubscribe = values[8].Trim(); 

                if (unsubscribe.Trim() == "TRUE" && string.IsNullOrEmpty(objCSVMailmodoCampaignEmailModel.Status))
                {
                    objCSVMailmodoCampaignEmailModel.Status = "unsubscribe";
                }

                var complaints = values[9].Trim(); 

                if (complaints.Trim() == "TRUE" && string.IsNullOrEmpty(objCSVMailmodoCampaignEmailModel.Status))
                {
                    objCSVMailmodoCampaignEmailModel.Status = "complaints";
                }

                var bounced = values[13].Trim(); 

                if (bounced.Trim() == "TRUE" && string.IsNullOrEmpty(objCSVMailmodoCampaignEmailModel.Status))
                {
                    objCSVMailmodoCampaignEmailModel.Status = "Bounced";
                }

                
                var blocked = values[15].Trim(); 

                if (blocked.Trim() == "TRUE" && string.IsNullOrEmpty(objCSVMailmodoCampaignEmailModel.Status))
                {
                    objCSVMailmodoCampaignEmailModel.Status = "Blocked";
                }

                var delivery = values[10].Trim(); 

                if (delivery.Trim() == "TRUE" && string.IsNullOrEmpty(objCSVMailmodoCampaignEmailModel.Status))
                {
                    objCSVMailmodoCampaignEmailModel.Status = "delivery";
                }

                return objCSVMailmodoCampaignEmailModel;
            }
        }

        }
}

