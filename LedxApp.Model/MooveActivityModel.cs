using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class MooveActivityModel
    {
   
        public int post_id { get; set; }
        //id
       
        public Nullable<int> user_id { get; set; }
        public string user_ip { get; set; }
        public string display_name { get; set; }
        public string user_email { get; set; }
        public string referer { get; set; }
        public string permalink { get; set; }
        public string campaign_id { get; set; }
        public string city { get; set; }
        public string utm_source { get; set; }
        public string utm_medium { get; set; }
        public string utm_campaign { get; set; }
        public string device { get; set; }
        public string device_id { get; set; }
        public string utm_id { get; set; }
        public string status { get; set; }
        public string post_type { get; set; }
        public int time_spent { get; set; }
        public string month_year { get; set; }
        public int type { get; set; }
        //public int event { get; set; }
        public string extras { get; set; }
        public string user_session_id { get; set; }
        public string post_title { get; set; }
        public Nullable<bool> IsTestUser { get; set; }
        public Nullable<System.DateTime> visit_date { get; set; }
    }
}
