using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class FeedbackModel
    {
        [Required(ErrorMessage = "This is a required question")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "This is a required question")]
       //[DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Display(Name = "College")]
        [Required(ErrorMessage = "This is a required question")]
        public string College { get; set; }

        [Display(Name = "Stream")]
        [Required(ErrorMessage = "This is a required question")]
        public string Stream { get; set; }

        [Display(Name = "City")]
        [Required(ErrorMessage = "This is a required question")]
        public string City { get; set; }

        [Display(Name = "Phone")]
        [Required(ErrorMessage = "This is a required question")]
        public string Phone { get; set; }

        [Display(Name = "Logistics Plate form")]
       // [Required(ErrorMessage = "Field can't be empty")]
        public string LogisticsPlateform { get; set; }

        [Display(Name = "Logistics Coordination")]
        //[Required(ErrorMessage = "Field can't be empty")]
        public string LogisticsCoordination { get; set; }

        [Display(Name = "Logistics Learning")]
       // [Required(ErrorMessage = "Field can't be empty")]
        public string LogisticsLearning { get; set; }

        [Display(Name = "Logistics Service")]
        //[Required(ErrorMessage = "Field can't be empty")]
        public string LogisticsService { get; set; }

        [Display(Name = "Topic Definitely")]
       // [Required(ErrorMessage = "Field can't be empty")]
        public bool TopicDefinitely { get; set; }

        [Display(Name = "Topic Probably")]
       // [Required(ErrorMessage = "Field can't be empty")]
        public bool TopicProbably { get; set; }

        [Display(Name = "Topic May")]
       // [Required(ErrorMessage = "Field can't be empty")]
        public bool TopicMay { get; set; }

        [Display(Name = "Topic Probably Not")]
        [Required(ErrorMessage = "Field can't be empty")]
        public bool TopicProbablyNot { get; set; }

        [Display(Name = "Topic Definitely Not")]
        //[Required(ErrorMessage = "Field can't be empty")]
        public bool TopicDefinitelyNot { get; set; }

        [Display(Name = "Activity")]
        [Required(ErrorMessage = "This is a required question")]
        public string Activity { get; set; }

        [Display(Name = "Informative")]
        [Required(ErrorMessage = "This is a required question")]
        public string Informative { get; set; }

        [Display(Name = "Recommend")]
        [Required(ErrorMessage = "This is a required question")]
        public string Recommend { get; set; }

        [Display(Name = "Hear About Us")]
        [Required(ErrorMessage = "This is a required question")]
        public string HearAboutUs { get; set; }

        [Display(Name = "Interested Demo")]
        //[Required(ErrorMessage = "This question requires one response per row")]
        public bool InterestedDemo { get; set; }

        [Display(Name = "Interested Certified")]
        //[Required(ErrorMessage = "This question requires one response per row")]
        public bool InterestedCertified { get; set; }

        [Display(Name = "Interested Mentorship")]
       // [Required(ErrorMessage = "This question requires one response per row")]
        public bool InterestedMentorship { get; set; }

        [Display(Name = "Interested Assistance")]
        //[Required(ErrorMessage = "This question requires one response per row")]
        public bool InterestedAssistance { get; set; }

        [Display(Name = "Interested Consultation")]
       // [Required(ErrorMessage = "This question requires one response per row")]
        public bool InterestedConsultation { get; set; }

        [Display(Name = "Experience")]
        [Required(ErrorMessage = "This is a required question")]
        public string Experience { get; set; }

        [Display(Name = "LedXNews Letter")]
        [Required(ErrorMessage = "This is a required question")]
        public string LedXNewsletter { get; set; }
    }
}
