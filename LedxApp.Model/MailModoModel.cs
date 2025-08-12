using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public  class MailModoQueueModel
    {
        public int Id { get; set; }
        public string CampaignName { get; set; }
        public string EmailId { get; set; }
        public string EventType { get; set; }
        public string EmailIdentifier { get; set; }
        public string EmailType { get; set; }
        public string CampaignId { get; set; }
        public string Link { get; set; }
        public string Reason { get; set; }
        public Nullable<bool> IsHardBounce { get; set; }
        

    }


    public class MailModoMasterModel
    {
        [Display(Name = "Id")]
        public int Id { get; set; }

        [Display(Name = "CampaignId")]
        public string CampaignId { get; set; }

        [Display(Name = "CampaignName")]
        public string CampaignName { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

    }

    public class MailModoCampaignEmailModel
    {
        [Display(Name = "Id")]
        public int Id { get; set; }

        [Display(Name = "CampaignId")]
        public string CampaignId { get; set; }

        [Display(Name = "CampaignName")]
        public string CampaignName { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Category")]
        public string Category { get; set; }

    }












}
