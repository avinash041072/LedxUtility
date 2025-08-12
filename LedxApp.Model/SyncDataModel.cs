using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
    //public class SyncDataModel
    // {
    //}
    public class EventUserModel
    {
        public Nullable<int> event_id { get; set; }
        public string ProductType { get; set; }
        public string event_title { get; set; }
        public string utm_id { get; set; }
        public string user_type { get; set; }
        public string event_url { get; set; }
        public string event_type { get; set; }
        public Nullable<int> user_id { get; set; }
        public string status { get; set; }
        public System.DateTime created_date { get; set; }
        public Nullable<int> EventTrakerId { get; set; }


    }

    public class UserCartModel
    {
        public Nullable<int> id { get; set; }
        public Nullable<int> user_id { get; set; }
        public string cart_key { get; set; }
        public string item_type { get; set; }
        public Nullable<int> product_id { get; set; }
        public string product_name { get; set; }
        public Nullable<int> product_qty { get; set; }
        public Nullable<double> product_price { get; set; }
        public string status { get; set; }
        public System.DateTime created_date { get; set; }
    }

    public class MooveActivityModel
    {

        public int post_id { get; set; }
        //id

        public Nullable<int> user_id { get; set; }
        public int id { get; set; }
        public string user_ip { get; set; }
        public string display_name { get; set; }
        public string user_email { get; set; }
        public string ProductType { get; set; }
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
        public string user_session_id { get; set; }
        public string post_type { get; set; }
        public int time_spent { get; set; }
        public string month_year { get; set; }
        public int type { get; set; }
        //public int event { get; set; }
        public string extras { get; set; }
        public string post_title { get; set; }
        public Nullable<bool> IsTestUser { get; set; }
        public Nullable<System.DateTime> visit_date { get; set; }
    }
    public class PaidUserModel
    {
        public Nullable<int> user_id { get; set; }

        public Nullable<int> Coupon_Id { get; set; }
        public string coupon_code { get; set; }
        public string ProductType { get; set; }

        public Nullable<int> order_year { get; set; }
        public Nullable<int> order_quarter { get; set; }
        public Nullable<int> order_month { get; set; }
        public Nullable<int> order_day { get; set; }
        public Nullable<int> current_year { get; set; }
        public Nullable<int> current_quarter { get; set; }
        public Nullable<int> current_month { get; set; }
        public Nullable<int> current_day { get; set; }

        public Nullable<double> coupon_amount { get; set; }
        public Nullable<double> tax_amount { get; set; }
        public Nullable<double> discount_amount { get; set; }
        public Nullable<double> tax_total_amount { get; set; }

        public int order_id { get; set; }
        public Nullable<System.DateTime> order_date { get; set; }
        public string user_login { get; set; }
        public string display_name { get; set; }
        public string order_item_name { get; set; }
        public string order_item_type { get; set; }
        public Nullable<double> order_qty { get; set; }
        public Nullable<double> product_net_revenue { get; set; }
        public Nullable<double> product_gross_revenue { get; set; }

        public Nullable<double> sale_amount { get; set; }

        public Nullable<double> net_total_amount { get; set; }
        public string order_status { get; set; }
        public string buyer_first_name { get; set; }
        public string buyer_last_name { get; set; }
        public string buyer_email { get; set; }
        public string gender { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string buyer_mobile_no { get; set; }
        public string order_type { get; set; }
        public string payment_method { get; set; }
        public string utm_id { get; set; }
        public Nullable<System.DateTime> payment_date { get; set; }
    }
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
        public string pursuing_year { get; set; }
        public string user_type { get; set; }

    }
    public class UserCertificateModel
    {
        public int Id { get; set; }
        public Nullable<int> user_id { get; set; }
        public string user_name { get; set; }
        public string ProductType { get; set; }
        public string certificate { get; set; }
        public string user_email { get; set; }
        public Nullable<int> event_id { get; set; }
        public string productEvent { get; set; }
        public string status { get; set; }
        public Nullable<System.DateTime> datatime { get; set; }
        public Nullable<int> CertificateId { get; set; }



    }
    public  class ErrorLogModel
    {
        public int Id { get; set; }
        public string ApiMethodName { get; set; }
        public string ExceptionLogDetail { get; set; }
        public string JsonRequest { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
    }

    public class PHONE
    {
        public int Id { get; set; }
        public string VALUE_TYPE { get; set; }
        public string TYPE_ID { get; set; }
        public string VALUE { get; set; }
    }

    public class EMAIL
    {
        public int Id { get; set; }
        public string VALUE_TYPE { get; set; }
        public string TYPE_ID { get; set; }
        public string VALUE { get; set; }


    }

    public class LeadSqardataSync
    {
        public string Attribute { get; set; }
        public string Value { get; set; }

    }
}
