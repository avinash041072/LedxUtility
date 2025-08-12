using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class BitrixContactModel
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

    public class GenderModel
    {
        public string name { get; set; }
        public string gender { get; set; }
        public double probability { get; set; }
        public int count { get; set; }
        public string country_id { get; set; }
    }

    public class BitrixcommentModel
    {
        public int bitrixLeadId { get; set; }
        public string comment { get; set; }
        
    }

}
