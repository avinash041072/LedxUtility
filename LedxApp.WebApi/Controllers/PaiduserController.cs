using LedxApp.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LedxApp.Data;
using LedxApp.Business;


namespace LedxApp.WebApi.Controllers
{
    public class PaiduserController : ApiController
    {
        public PaiduserController()
        {
        }
       // [Route("api/Paiduser/SyncPaidUsers")]

        [HttpGet]
        public bool GetSyncPaidUsers(string data)
        {
            PaidUserAction objPaidUserAction = new PaidUserAction();

            List<string> obj = objPaidUserAction.SPProcessPaidUser();

            IList<PaidUserModel> lstPaidUserModel = new List<PaidUserModel>();
            IList<PaidUser> lstPaidUser = new List<PaidUser>();

            data = @"[{ ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3381"",""user_id"":""15912"",""order_id"":""49047"",""order_date"":""2022-04-15"",""user_login"":""rakhithakur57057@gmail.com"",""display_name"":""Harshita Thakur"",""order_item_name"":""Legge Rhythms International Model United Nations"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""1326"",""product_gross_revenue"":""1326"",""sale_amount"":""1326"",""net_total_amount"":""1326"",""order_status"":""Completed"",""buyer_first_name"":""Harshita Thakur"",""buyer_last_name"":""Thakur"",""buyer_email"":""rakhithakur57057@gmail.com"",""city"":""Bhopal"",""state"":""MP"",""country"":""IN"",""buyer_mobile_no"":""+919754879051"",""order_type"":""Event"",""payment_method"":""razorpay"",""utm_id"":""1304LRIM222"",""payment_date"":""2022-04-15 12:19:53""},
            { ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3376"",""user_id"":""15906"",""order_id"":""49034"",""order_date"":""2022-04-15"",""user_login"":""reet parihar"",""display_name"":""reet parihar"",""order_item_name"":""LedX National Article Writing Competition"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""199"",""product_gross_revenue"":""199"",""sale_amount"":""199"",""net_total_amount"":""199"",""order_status"":""Completed"",""buyer_first_name"":""reet"",""buyer_last_name"":""parihar"",""buyer_email"":""reetparihar1601@gmail.com"",""city"":""Lucknow"",""state"":""UP"",""country"":""IN"",""buyer_mobile_no"":""+918874869999"",""order_type"":""Event"",""payment_method"":""razorpay"",""payment_date"":""2022-04-15 10:46:02""},
            { ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3375"",""user_id"":""15901"",""order_id"":""49031"",""order_date"":""2022-04-15"",""user_login"":""sahilkamdar@gmail.com"",""display_name"":""Sahil Kamdar"",""order_item_name"":""Legge Rhythms International Model United Nations"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""1326"",""product_gross_revenue"":""1326"",""sale_amount"":""1326"",""net_total_amount"":""1326"",""order_status"":""Completed"",""buyer_first_name"":""Sahil Kamdar"",""buyer_last_name"":""Kamdar"",""buyer_email"":""sahilkamdar@gmail.com"",""city"":""Bhopal"",""state"":""MP"",""country"":""IN"",""buyer_mobile_no"":""+919343676244"",""order_type"":""Event"",""payment_method"":""razorpay"",""utm_id"":""1304LRIM222"",""payment_date"":""2022-04-15 10:37:21""},
            { ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3372"",""user_id"":""15878"",""order_id"":""49029"",""order_date"":""2022-04-15"",""user_login"":""kamdars20@gmail.com"",""display_name"":""Sneha kamdar"",""order_item_name"":""Legge Rhythms International Model United Nations"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""1326"",""product_gross_revenue"":""1326"",""sale_amount"":""1326"",""net_total_amount"":""1326"",""order_status"":""Completed"",""buyer_first_name"":""Sneha kamdar"",""buyer_last_name"":""Kamdar"",""buyer_email"":""kamdars20@gmail.com"",""city"":""Bhopal"",""state"":""MP"",""country"":""IN"",""buyer_mobile_no"":""+917000526993"",""order_type"":""Event"",""payment_method"":""razorpay"",""utm_id"":""1304LRIM222"",""payment_date"":""2022-04-15 10:34:13""},
            { ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3358"",""user_id"":""15635"",""order_id"":""49023"",""order_date"":""2022-04-15"",""user_login"":""hy2748141@gmail.com"",""display_name"":""Himanshu Yadav"",""order_item_name"":""Legge Rhythms International Model United Nations"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""1326"",""product_gross_revenue"":""1326"",""sale_amount"":""1326"",""net_total_amount"":""1326"",""order_status"":""Completed"",""buyer_first_name"":""Himanshu Yadav"",""buyer_last_name"":""Yadav"",""buyer_email"":""hy2748141@gmail.com"",""city"":""Bhopal"",""state"":""MP"",""country"":""IN"",""buyer_mobile_no"":""+919302234671"",""order_type"":""Event"",""payment_method"":""razorpay"",""payment_date"":""2022-04-15 10:20:42""}
            ]";


            // Declare Table model


            bool result = false;

            try
            {

                //.DeserializeObject    // Parse Json into model  // Assign into Paid user model

                lstPaidUserModel = JsonConvert.DeserializeObject<List<PaidUserModel>>(data);

                PaidUser objPaidUser = null;
                //PaidUserAction objPaidUserAction = new PaidUserAction();

                foreach (PaidUserModel item in lstPaidUserModel.ToList())
                {
                    objPaidUser = new PaidUser();

                    objPaidUser.BuyerEmail = item.buyer_email;
                    objPaidUser.BuyerFirstName = item.buyer_first_name;

                    //try
                    //{
                    //    lstPaidUser.Add(objPaidUser);
                    //}
                    //catch (Exception ex)
                    //{
                    //    string msg = ex.Message;
                    //}

                    lstPaidUser.Add(objPaidUser);

                    // Add single record

                    //objPaidUserAction.AddPaidUser(objPaidUser);

                }



                //PaidUserAction objPaidUserAction = new PaidUserAction();

                objPaidUserAction.AddPaidUserLst(lstPaidUser);

                // Save into database

                // write in text file

                //using (TextWriter tw = new StreamWriter("E:\\Final_RndWebApi\\SavedList.txt"))
                //{
                //    foreach (PaidUserModel item in objPaidUserModel.ToList())
                //    {
                //        //tw.WriteLine(string.Format("order_year: {0} -order_quarter: {1} -order_year: {2} -user_login: {3} ", item.order_year, item.order_quarter, item.order_year, item.user_login.ToString()));
                //    }
                //}

                //Create object of business class
                // Insert data into registered iser
                result = true;
            }
            catch (Exception ex)
            {
                WebAPIUtil.WriteAPILogs("GetSyncPaidUsers: " + ex.Message);
                //return result;
            }


            return result;
        }

        /*
        [Route("api/Paiduser/SyncresponcePaidUsers")]
        //[Route("api/SyncresponcePaidUsers")]
        public HttpResponseMessage GetSyncresponcePaidUsers(string data)
        {

            IList<PaidUsers> PaidUser = new List<PaidUsers>();

            string jsonstring = @"[{ ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3381"",""user_id"":""15912"",""order_id"":""49047"",""order_date"":""2022-04-15"",""user_login"":""rakhithakur57057@gmail.com"",""display_name"":""Harshita Thakur"",""order_item_name"":""Legge Rhythms International Model United Nations"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""1326"",""product_gross_revenue"":""1326"",""sale_amount"":""1326"",""net_total_amount"":""1326"",""order_status"":""Completed"",""buyer_first_name"":""Harshita Thakur"",""buyer_last_name"":""Thakur"",""buyer_email"":""rakhithakur57057@gmail.com"",""city"":""Bhopal"",""state"":""MP"",""country"":""IN"",""buyer_mobile_no"":""+919754879051"",""order_type"":""Event"",""payment_method"":""razorpay"",""utm_id"":""1304LRIM222"",""payment_date"":""2022-04-15 12:19:53""},
            { ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3376"",""user_id"":""15906"",""order_id"":""49034"",""order_date"":""2022-04-15"",""user_login"":""reet parihar"",""display_name"":""reet parihar"",""order_item_name"":""LedX National Article Writing Competition"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""199"",""product_gross_revenue"":""199"",""sale_amount"":""199"",""net_total_amount"":""199"",""order_status"":""Completed"",""buyer_first_name"":""reet"",""buyer_last_name"":""parihar"",""buyer_email"":""reetparihar1601@gmail.com"",""city"":""Lucknow"",""state"":""UP"",""country"":""IN"",""buyer_mobile_no"":""+918874869999"",""order_type"":""Event"",""payment_method"":""razorpay"",""payment_date"":""2022-04-15 10:46:02""},
            { ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3375"",""user_id"":""15901"",""order_id"":""49031"",""order_date"":""2022-04-15"",""user_login"":""sahilkamdar@gmail.com"",""display_name"":""Sahil Kamdar"",""order_item_name"":""Legge Rhythms International Model United Nations"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""1326"",""product_gross_revenue"":""1326"",""sale_amount"":""1326"",""net_total_amount"":""1326"",""order_status"":""Completed"",""buyer_first_name"":""Sahil Kamdar"",""buyer_last_name"":""Kamdar"",""buyer_email"":""sahilkamdar@gmail.com"",""city"":""Bhopal"",""state"":""MP"",""country"":""IN"",""buyer_mobile_no"":""+919343676244"",""order_type"":""Event"",""payment_method"":""razorpay"",""utm_id"":""1304LRIM222"",""payment_date"":""2022-04-15 10:37:21""},
            { ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3372"",""user_id"":""15878"",""order_id"":""49029"",""order_date"":""2022-04-15"",""user_login"":""kamdars20@gmail.com"",""display_name"":""Sneha kamdar"",""order_item_name"":""Legge Rhythms International Model United Nations"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""1326"",""product_gross_revenue"":""1326"",""sale_amount"":""1326"",""net_total_amount"":""1326"",""order_status"":""Completed"",""buyer_first_name"":""Sneha kamdar"",""buyer_last_name"":""Kamdar"",""buyer_email"":""kamdars20@gmail.com"",""city"":""Bhopal"",""state"":""MP"",""country"":""IN"",""buyer_mobile_no"":""+917000526993"",""order_type"":""Event"",""payment_method"":""razorpay"",""utm_id"":""1304LRIM222"",""payment_date"":""2022-04-15 10:34:13""},
            { ""order_year"":""2022"",""order_quarter"":""2"",""order_month"":""4"",""order_day"":""15"",""current_year"":""2022"",""current_quarter"":""2"",""current_month"":""4"",""current_day"":""15"",""customer_id"":""3358"",""user_id"":""15635"",""order_id"":""49023"",""order_date"":""2022-04-15"",""user_login"":""hy2748141@gmail.com"",""display_name"":""Himanshu Yadav"",""order_item_name"":""Legge Rhythms International Model United Nations"",""order_item_type"":""line_item"",""order_qty"":""1.0000"",""product_net_revenue"":""1326"",""product_gross_revenue"":""1326"",""sale_amount"":""1326"",""net_total_amount"":""1326"",""order_status"":""Completed"",""buyer_first_name"":""Himanshu Yadav"",""buyer_last_name"":""Yadav"",""buyer_email"":""hy2748141@gmail.com"",""city"":""Bhopal"",""state"":""MP"",""country"":""IN"",""buyer_mobile_no"":""+919302234671"",""order_type"":""Event"",""payment_method"":""razorpay"",""payment_date"":""2022-04-15 10:20:42""}
            ]";

            //string jsonstring = data.ToString();
            // Declare Table model
            try
            {
                if (jsonstring == null)
                {
                    string message = string.Format("No Data found");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
                else
                {

                    //.DeserializeObject    // Parse Json into model  // Assign into Paid user model
                    PaidUser = JsonConvert.DeserializeObject<List<PaidUsers>>(jsonstring);

                    // write in text file

                    using (TextWriter tw = new StreamWriter("E:\\Final_RndWebApi\\SavedList.txt"))
                    {
                        foreach (var item in PaidUser.ToList())
                        {
                            tw.WriteLine(string.Format("order_year: {0} -order_quarter: {1} -order_year: {2} -user_login: {3} ", item.order_year, item.order_quarter, item.order_year, item.user_login.ToString()));
                        }
                    }


                    //Create object of business class
                    // Insert data into registered iser


                    return Request.CreateResponse(HttpStatusCode.OK, data);

                }


            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }



        }

        */
    }

}
