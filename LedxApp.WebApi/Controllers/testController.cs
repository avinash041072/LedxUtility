using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using static LedxApp.Model.RndPaiduser;

namespace LedxApp.WebApi.Controllers
{
    public class testController : ApiController
    {
        public testController()
        {
        }
        [HttpPost]
        [Route("api/test/SyncPaidUserbyModel")]

        public HttpResponseMessage PostSyncPaidUserbyModel([FromBody] RndPaidUsersAdd data)
        {


            IList<RndPaidUsersAdd> lstPaidUserModel = new List<RndPaidUsersAdd>();
            IList<PaidUser> lstPaidUser = new List<PaidUser>();

            string jsonstring = data.ToString();
            //Declare Table model
            try
            {
                if (data == null)
                {
                    string message = string.Format("No Data found");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
                else
                {
                    lstPaidUserModel.Add(data);
                    
                    //lstPaidUserModel = JsonConvert.DeserializeObject<List<RndPaidUsersAdd>>(data.ToString());

                    PaidUser objPaidUser = null;

                    //foreach (RndPaidUserModel item in lstPaidUserModel.ToList())
                    //{
                    //    objPaidUser = new PaidUser();

                    //    objPaidUser.BuyerEmail = item.buyer_email;
                    //    objPaidUser.BuyerFirstName = item.buyer_first_name;
                    //   // objPaidUser.CustomerId = item.customer_id;
                    //    //objPaidUser.CouponId = item
                    //    //objPaidUser.CouponCode = item
                    //    objPaidUser.UserId = item.user_id;
                    //    objPaidUser.OrderId = item.order_id;
                    //    objPaidUser.OrderDate = item.order_date;
                    //    objPaidUser.UserLogin = item.user_login;
                    //    objPaidUser.DisplayName = item.display_name;
                    //    objPaidUser.OrderItemName = item.order_item_name;
                    //    objPaidUser.OrderItemType = item.order_item_type;
                    //    objPaidUser.OrderQty = item.order_qty;
                    //    objPaidUser.ProductNetRevenue = item.product_net_revenue;
                    //    objPaidUser.ProductGrossRevenue = item.product_gross_revenue;
                    //    //objPaidUser.CouponAmount = item
                    //    //objPaidUser.TaxAmount = item
                    //    objPaidUser.SaleAmount = item.sale_amount;
                    //    //objPaidUser.DiscountAmount = item
                    //    //objPaidUser.TaxTotalAmount = item
                    //    objPaidUser.NetTotalAmount = item.net_total_amount;
                    //    objPaidUser.OrderStatus = item.order_status;
                    //    objPaidUser.BuyerFirstName = item.buyer_first_name;
                    //    objPaidUser.BuyerLastName = item.buyer_last_name;
                    //    objPaidUser.BuyerEmail = item.buyer_email;
                    //    //objPaidUser.Gender =item.
                    //    objPaidUser.City = item.city;
                    //    objPaidUser.State = item.state;
                    //    objPaidUser.Country = item.country;
                    //    objPaidUser.BuyerMobileNo = item.buyer_mobile_no;
                    //    objPaidUser.OrderType = item.order_type;
                    //    objPaidUser.PaymentMethod = item.payment_method;
                    //               // objPaidUser.PaymentDate = item.payment_date;
                    //    objPaidUser.UtmId = item.utm_id;
                    //    //objPaidUser.IsTestUser= item
                    //    //objPaidUser.IsRepeatUser=item

                    //    lstPaidUser.Add(objPaidUser);
                    //}

                    // Save into database

                    PaidUserAction objPaidUserAction = new PaidUserAction();
                    objPaidUserAction.AddPaidUserLst(lstPaidUser);

                    // call the store procedure

                    objPaidUserAction.SPProcessPaidUser();

                    return Request.CreateResponse(HttpStatusCode.OK, "Records Addedd Successfully");
                }

            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }

        }


        [HttpPost]
        [Route("api/test/SyncPaidUser")]
        public HttpResponseMessage PostSyncPaidUsers(JObject objData)
        {

            IList<PaidUserModel> lstPaidUserModel = new List<PaidUserModel>();
            IList<PaidUser> lstPaidUser = new List<PaidUser>();



             /*
             {
                "PaidUserModel" :
                [{ "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3381","user_id":"15912","order_id":"49047","order_date":"2022-04-15","user_login":"rakhithakur57057@gmail.com","display_name":"Harshita Thakur","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Harshita Thakur","buyer_last_name":"Thakur","buyer_email":"rakhithakur57057@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+919754879051","order_type":"Event","payment_method":"razorpay","utm_id":"1304LRIM222","payment_date":"2022-04-15 12:19:53"},
                { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3376","user_id":"15906","order_id":"49034","order_date":"2022-04-15","user_login":"reet parihar","display_name":"reet parihar","order_item_name":"LedX National Article Writing Competition","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"199","product_gross_revenue":"199","sale_amount":"199","net_total_amount":"199","order_status":"Completed","buyer_first_name":"reet","buyer_last_name":"parihar","buyer_email":"reetparihar1601@gmail.com","city":"Lucknow","state":"UP","country":"IN","buyer_mobile_no":"+918874869999","order_type":"Event","payment_method":"razorpay","payment_date":"2022-04-15 10:46:02"},
                { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3375","user_id":"15901","order_id":"49031","order_date":"2022-04-15","user_login":"sahilkamdar@gmail.com","display_name":"Sahil Kamdar","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Sahil Kamdar","buyer_last_name":"Kamdar","buyer_email":"sahilkamdar@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+919343676244","order_type":"Event","payment_method":"razorpay","utm_id":"1304LRIM222","payment_date":"2022-04-15 10:37:21"},
                { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3372","user_id":"15878","order_id":"49029","order_date":"2022-04-15","user_login":"kamdars20@gmail.com","display_name":"Sneha kamdar","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Sneha kamdar","buyer_last_name":"Kamdar","buyer_email":"kamdars20@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+917000526993","order_type":"Event","payment_method":"razorpay","utm_id":"1304LRIM222","payment_date":"2022-04-15 10:34:13"},
                { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3358","user_id":"15635","order_id":"49023","order_date":"2022-04-15","user_login":"hy2748141@gmail.com","display_name":"Himanshu Yadav","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Himanshu Yadav","buyer_last_name":"Yadav","buyer_email":"hy2748141@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+919302234671","order_type":"Event","payment_method":"razorpay","payment_date":"2022-04-15 10:20:42"}
            ]}*/


            dynamic jsonData = objData;
                            
            try
            {
                if (objData == null)
                {
                    string message = string.Format("No Data found");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
                else
                {
                     //lstPaidUserModel = JsonConvert.DeserializeObject<List<PaidUserModel>>(data);
             
                    JArray PaidUseDetailsJson = jsonData.PaidUserModel;
                    
                    foreach (var item in PaidUseDetailsJson)
                    {
                        lstPaidUserModel.Add(item.ToObject<PaidUserModel>());
                    }

                    PaidUser objPaidUser = null;

                    foreach (PaidUserModel item in lstPaidUserModel.ToList())
                    {
                        objPaidUser = new PaidUser();

                        objPaidUser.BuyerEmail = item.buyer_email;
                        objPaidUser.BuyerFirstName = item.buyer_first_name;
                        //objPaidUser.CustomerId = item.customer_id;
                        //objPaidUser.CouponId = item
                        //objPaidUser.CouponCode = item
                        objPaidUser.UserId = item.user_id;
                        objPaidUser.OrderId = item.order_id;
                        objPaidUser.OrderDate = item.order_date;
                        objPaidUser.UserLogin = item.user_login;
                        objPaidUser.DisplayName = item.display_name;
                        objPaidUser.OrderItemName = item.order_item_name;
                        objPaidUser.OrderItemType = item.order_item_type;
                        objPaidUser.OrderQty = item.order_qty;
                        objPaidUser.ProductNetRevenue = item.product_net_revenue;
                        objPaidUser.ProductGrossRevenue = item.product_gross_revenue;
                        //objPaidUser.CouponAmount = item
                        //objPaidUser.TaxAmount = item
                        objPaidUser.SaleAmount = item.sale_amount;
                        //objPaidUser.DiscountAmount = item
                        //objPaidUser.TaxTotalAmount = item
                        objPaidUser.NetTotalAmount = item.net_total_amount;
                        objPaidUser.OrderStatus = item.order_status;
                        objPaidUser.BuyerFirstName = item.buyer_first_name;
                        objPaidUser.BuyerLastName = item.buyer_last_name;
                        objPaidUser.BuyerEmail = item.buyer_email;
                        //objPaidUser.Gender =item.
                        objPaidUser.City = item.city;
                        objPaidUser.State = item.state;
                        objPaidUser.Country = item.country;
                        objPaidUser.BuyerMobileNo = item.buyer_mobile_no;
                        objPaidUser.OrderType = item.order_type;
                        objPaidUser.PaymentMethod = item.payment_method;
                                       objPaidUser.PaymentDate = item.payment_date;
                        objPaidUser.UtmId = item.utm_id;
                        //objPaidUser.IsTestUser= item
                        //objPaidUser.IsRepeatUser=item

                        lstPaidUser.Add(objPaidUser);
                    }

                    // Save into database

                    PaidUserAction objPaidUserAction = new PaidUserAction();
                    objPaidUserAction.AddPaidUserLst(lstPaidUser);

                    // call the store procedure

                    objPaidUserAction.SPProcessPaidUser();
                    return Request.CreateResponse(HttpStatusCode.OK, "Records Addedd Successfully");
                }

            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }
                                 
        }

        [HttpPost]
        [Route("api/test/SyncRegisteredUsers")]
        public HttpResponseMessage PostSyncRegisteredUsers(JObject objData)
        {

            IList<PaidUserModel> lstPaidUserModel = new List<PaidUserModel>();
            IList<PaidUser> lstPaidUser = new List<PaidUser>();


            dynamic jsonData = objData;

            try
            {
                if (objData == null)
                {
                    string message = string.Format("No Data found");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
                else
                {

                    //lstPaidUserModel = JsonConvert.DeserializeObject<List<PaidUserModel>>(data);


                    JArray PaidUseDetailsJson = jsonData.PaidUserModel;

                    foreach (var item in PaidUseDetailsJson)
                    {
                        lstPaidUserModel.Add(item.ToObject<PaidUserModel>());
                    }

                    PaidUser objPaidUser = null;

                    foreach (PaidUserModel item in lstPaidUserModel.ToList())
                    {
                        objPaidUser = new PaidUser();

                        objPaidUser.BuyerEmail = item.buyer_email;
                        objPaidUser.BuyerFirstName = item.buyer_first_name;
                        //objPaidUser.CustomerId = item.customer_id;
                        //objPaidUser.CouponId = item
                        //objPaidUser.CouponCode = item
                        objPaidUser.UserId = item.user_id;
                        objPaidUser.OrderId = item.order_id;
                        objPaidUser.OrderDate = item.order_date;
                        objPaidUser.UserLogin = item.user_login;
                        objPaidUser.DisplayName = item.display_name;
                        objPaidUser.OrderItemName = item.order_item_name;
                        objPaidUser.OrderItemType = item.order_item_type;
                        objPaidUser.OrderQty = item.order_qty;
                        objPaidUser.ProductNetRevenue = item.product_net_revenue;
                        objPaidUser.ProductGrossRevenue = item.product_gross_revenue;
                        //objPaidUser.CouponAmount = item
                        //objPaidUser.TaxAmount = item
                        objPaidUser.SaleAmount = item.sale_amount;
                        //objPaidUser.DiscountAmount = item
                        //objPaidUser.TaxTotalAmount = item
                        objPaidUser.NetTotalAmount = item.net_total_amount;
                        objPaidUser.OrderStatus = item.order_status;
                        objPaidUser.BuyerFirstName = item.buyer_first_name;
                        objPaidUser.BuyerLastName = item.buyer_last_name;
                        objPaidUser.BuyerEmail = item.buyer_email;
                        //objPaidUser.Gender =item.
                        objPaidUser.City = item.city;
                        objPaidUser.State = item.state;
                        objPaidUser.Country = item.country;
                        objPaidUser.BuyerMobileNo = item.buyer_mobile_no;
                        objPaidUser.OrderType = item.order_type;
                        objPaidUser.PaymentMethod = item.payment_method;
                                     //objPaidUser.PaymentDate = item.payment_date;
                        objPaidUser.UtmId = item.utm_id;
                        //objPaidUser.IsTestUser= item
                        //objPaidUser.IsRepeatUser=item

                        lstPaidUser.Add(objPaidUser);
                    }

                    // Save into database

                    PaidUserAction objPaidUserAction = new PaidUserAction();
                    /////objPaidUserAction.AddPaidUserLst(lstPaidUser);


                    return Request.CreateResponse(HttpStatusCode.OK, "Records Addedd Successfully");
                }

            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }
         
        }


        //    { "order": {
        //    "CustomerName":"MS"
        //} "itemDetails" = [
        //    { "ItemName": "Desktop", "Quantity": 10, "UnitPrice": 45000 },
        //    { "ItemName": "Laptop", "Quantity": 30, "UnitPrice": 80000 },
        //    { "ItemName": "Router", "Quantity": 50, "UnitPrice": 5000 }
        //]}

        //public class Order
        //{

        //    public int OrderId { get; set; }
        //    public string CustomerName { get; set; }
        //    public ICollection<ItemDetails> Details { get; set; }
        //}

        //public class ItemDetails
        //{

        //    public int ItemId { get; set; }
        //    public string ItemName { get; set; }
        //    public int Quantity { get; set; }
        //    public int UnitPrice { get; set; }
        //    public int OrderId { get; set; }
        //    public Order Order { get; set; }
        //}


        //[HttpPost]
        //[Route("api/test/SyncPaidUser")]

        //public HttpResponseMessage PostSyncPaidUsers(JObject objData)
        //{


        //    // IList<PaidUserModel> lstItemDetails = new List<PaidUserModel>();

        //    List<ItemDetails> lstItemDetails = new List<ItemDetails>();
        //    //1.
        //    dynamic jsonData = objData;
        //    //2.
        //    JObject orderJson = jsonData.order;
        //    //3.
        //    JArray itemDetailsJson = jsonData.itemDetails;
        //    //4.
        //    var Order = orderJson.ToObject<Order>();
        //    //5.
        //    foreach (var item in itemDetailsJson)
        //    {
        //        lstItemDetails.Add(item.ToObject<ItemDetails>());
        //    }
        //    //6.

        //    //7.
        //    ItemDetails objItemDetails = null;
        //    foreach (ItemDetails itemDetail in lstItemDetails)
        //    {
        //        objItemDetails = new ItemDetails();
        //        objItemDetails.ItemName = itemDetail.ItemName;
        //    }

        //    return Request.CreateErrorResponse(HttpStatusCode.NotFound,"message");

        //}


        //string str = "{ \"context_name\": { \"lower_bound\": \"value\", \"upper_bound\": \"value\", \"values\": [ \"value1\", \"valueN\" ] } }";

        //string str1 = maxid2;
        //JObject json = JObject.Parse(str1);

        /*
        [HttpGet]
        public IHttpActionResult Entry(string entryData)
        {

            UTMAction uTMAction = new UTMAction();
            UTMMaster objUTMMaster = new UTMMaster();

            objUTMMaster = uTMAction.GetUTMMasterByUtmid(entryData);

            string url = String.Empty;

            if (objUTMMaster != null)
            {
                url = objUTMMaster.UTMLink.ToString();
            }

            return Redirect(url);

        }
        */
    }
}
