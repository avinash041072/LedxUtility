using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class EventQuizModel
    {
        [Display(Name = "QuizNo")]
        public string QuizNo { get; set; }
        [Display(Name = "SearchQuizNo")]
        public string SearchQuizNo { get; set; }

        [Display(Name = "Notes")]
        public string Notes { get; set; }

        [Display(Name = "EventId")]
        public string EventId { get; set; }
        [Display(Name = "SearchEventId")]
        public string SearchEventId { get; set; }

        [Display(Name = "Search")]
        public string Search { get; set; }

        //[Display(Name = "College")]
        //[Required(ErrorMessage = "This is a required question")]
        //public string College { get; set; }
    }

    public class EventSummaryModel
    {
        [Display(Name = "Final Status")]
        public string FinalStatus { get; set; }

        [Display(Name = "Is Event User")]
        public string ISEventUser { get; set; }

        [Display(Name = "Is Registered User")]
        public string IsRegisteredUser { get; set; }

        [Display(Name = "Is Jio Attendees")]
        public string IsJioAttendees { get; set; }

        [Display(Name = "Search")]
        public string Search { get; set; }
    }
}
