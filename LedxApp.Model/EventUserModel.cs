using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class EventUserModel
    {
        public Nullable<int> event_id { get; set; }
        public string event_title { get; set; }
        public string event_url { get; set; }
        public string event_type { get; set; }
        public Nullable<int> user_id { get; set; }
        public string status { get; set; }
        public System.DateTime created_date { get; set; }
        public Nullable<int> EventTrakerId { get; set; }


    }
}
