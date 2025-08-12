using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class LeadSquaredModel
    {
        public int id { get; set; }

        public int bitrixId { get; set; }
        public string userId { get; set; }
        public string displayName { get; set; }
        public string contactType { get; set; }
        public string gender { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string city { get; set; }
        public string registrationDate { get; set; }
        public string dob { get; set; }

        public string UtmSource { get; set; }
        public string UtmCampaign { get; set; }
        public string UtmMedium { get; set; }
        public string UtmId { get; set; }
        public Nullable<int> BitrixLeadId { get; set; }

        public Nullable<int> intuserId { get; set; }
    }
}
