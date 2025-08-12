using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    //public class TataTeleModel
    //{
    //}


    public class CallFlow
    {
        public string type { get; set; }
        public string value { get; set; }
        public string time { get; set; }
    }

    public class ContactDetails
    {
        public string field_0 { get; set; }
        public string field_1 { get; set; }
    }
    public class Circle
    {
        public string Coperator { get; set; }
        public string circle { get; set; }
    }
    public class MissedAgent
    {
        public string name { get; set; }
        public string number { get; set; }
    }

    public class Result
    {
        public string id { get; set; }
        public string call_id { get; set; }
        public string uuid { get; set; }
        public string direction { get; set; }
        public string description { get; set; }
        public object detailed_description { get; set; }
        public string status { get; set; }
        public object blocked_number_id { get; set; }
        public string recording_url { get; set; }
        public string service { get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public string end_stamp { get; set; }
        public object broadcast_id { get; set; }
        public object dtmf_input { get; set; }
        public int call_duration { get; set; }
        public int answered_seconds { get; set; }
        public int minutes_consumed { get; set; }
        public int charges { get; set; }
        public string department_name { get; set; }
        public string agent_number { get; set; }
        public string agent_name { get; set; }
        public string client_number { get; set; }
        public string did_number { get; set; }
        public string reason { get; set; }
        public string hangup_cause { get; set; }
        public String notes { get; set; }
        public ContactDetails contact_details { get; set; }
        public Circle circle { get; set; }
        public List<MissedAgent> missed_agents { get; set; }
        public List<CallFlow> call_flow { get; set; }
    }

    public class RootTataTeleModel
    {
        public int count { get; set; }
        public int limit { get; set; }
        public int size { get; set; }
        public int page { get; set; }
        public List<Result> results { get; set; }
    }

   



}
