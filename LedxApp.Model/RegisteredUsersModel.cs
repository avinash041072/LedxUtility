using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class RegisteredUsersModel
    {
        public Nullable<System.DateTime> registration_date { get; set; }
        public string user_login { get; set; }
        public int user_id { get; set; }
        public string user_name { get; set; }
        public string display_name { get; set; }
        public string user_email { get; set; }
        public string mobile_no { get; set; }
        public string gender { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string postcode { get; set; }
        public string country { get; set; }
        public Nullable<System.DateTime> last_active_date { get; set; }
        public int user_status { get; set; }
        public string utm_medium { get; set; }
        public string utm_campaign { get; set; }
        public string utm_source { get; set; }
        public string is_test_user { get; set; }
        public string is_test_user1 { get; set; }
        public string utm_id { get; set; }
        public bool isPaid { get; set; }
        public bool is_certificate { get; set; }
    }
}
