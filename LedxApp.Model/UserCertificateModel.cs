using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    public class UserCertificateModel
    {
        public int Id { get; set; }
        public Nullable<int> user_id { get; set; }
        public string user_name { get; set; }
        public string certificate { get; set; }
        public string user_email { get; set; }
        public Nullable<int> event_id { get; set; }
        public string event1 { get; set; }
        public string status { get; set; }
        public Nullable<System.DateTime> datatime { get; set; }
        public Nullable<int> CertificateId { get; set; }



    }
}
