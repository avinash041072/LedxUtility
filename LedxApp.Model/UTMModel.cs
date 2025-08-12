using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class UTMModel
    {
        // public string Id { get; set; }
        public int Id { get; set; }

        [Display(Name = "UTM Id")]
        public string UTMId { get; set; }

        [Display(Name = "Owner")]
        public string Owner { get; set; }

        [Display(Name = "Campaign")]
        public string Campaign { get; set; }

        [Display(Name = "UTMCategory")]
        public string UTMCategory { get; set; }

        [Display(Name = "UTMSource")]
        public string UTMSource { get; set; }

        [Display(Name = "UTMMedium")]
        public string UTMMedium { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "UTMDate")]
        // public DateTime UTMDate { get; set; }
        public Nullable<System.DateTime> UTMDate { get; set; }

        [Display(Name = "UTMLink")]
        public string UTMLink { get; set; }

        [Display(Name = "UTMDepartment")]
        public string UTMDepartment { get; set; }

        [Display(Name = "WebPage")]
        public string WebPage { get; set; }

        [Display(Name = "CreatedDate")]
        //public DateTime CreatedDate { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }

        public string BitlyRandomNo { get; set; }
    }
}
