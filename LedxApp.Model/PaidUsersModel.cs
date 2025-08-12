using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Model
{
   
        public class PaidUserModel
        {
        public Nullable<int> user_id { get; set; }

        public Nullable<int> Coupon_Id { get; set; }
        public string coupon_code { get; set; }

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

       
    }
