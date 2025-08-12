using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Script.Serialization;

namespace LedxApp.WebApi.Controllers
{
    public class SyncWPDataController : ApiController
    {

        public SyncWPDataController()
        {
        }

        [HttpPost]
        [Route("api/SyncWPData/SyncUserCart")]
        public HttpResponseMessage PostSyncUserCart([FromBody] JObject objData, string Token)
        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            IList<UserCartModel> lstUserCartModel = new List<UserCartModel>();
            IList<UserCart> lstUserCart = new List<UserCart>();

            /* json request format */
            /*

           { "UserCartModel":
           [  { "id":"1","user_id":"36325","cart_key":"3837a451cd0abc5ce4069304c5442c87","item_type":"offer","product_id":"2378","product_name":"Bonanza 6999 u2013 28000","product_qty":"1","product_price":"6999","status":"delete","created_date":"2022-08-03 13:22:39"},
              { "id":"2","user_id":"36325","cart_key":"3837a451cd0abc5ce4069304c5442c87","item_type":"offer","product_id":"2378","product_name":"Bonanza 6999 u2013 28000","product_qty":"1","product_price":"6999","status":"delete","created_date":"2022-08-04 06:46:07"},
              { "id":"3","user_id":"36325","cart_key":"5ed9f910a5a0bb195a269bda9d82af81","item_type":"course","product_id":"21010","product_name":"Patent Law","product_qty":"1","product_price":"4999","status":"delete","created_date":"2022-08-03 13:26:49"},
              { "id":"4","user_id":"36325","cart_key":"5ed9f910a5a0bb195a269bda9d82af81","item_type":"course","product_id":"21010","product_name":"Patent Law","product_qty":"1","product_price":"4999","status":"added","created_date":"2022-08-03 13:27:17"},
              { "id":"5","user_id":"36325","cart_key":"cdf6581cb7aca4b7e19ef136c6e601a5","item_type":"classes","product_id":"9966","product_name":"Legal Research and Writing 29th Jan u2013 2nd Feb,","product_qty":"1","product_price":"499","status":"delete","created_date":"2022-08-03 13:28:31"},
              { "id":"6","user_id":"36325","cart_key":"cdf6581cb7aca4b7e19ef136c6e601a5","item_type":"classes","product_id":"9966","product_name":"Legal Research and Writing 29th Jan u2013 2nd Feb,","product_qty":"1","product_price":"499","status":"added","created_date":"2022-08-03 13:28:57"},
              { "id":"7","user_id":"36325","cart_key":"b72a5a099433a2099fc3d92f6ad3accf","item_type":"competition","product_id":"6128","product_name":"LedX National Essay Writing Competition, 2022","product_qty":"1","product_price":"199","status":"delete","created_date":"2022-08-03 13:30:15"},
              { "id":"8","user_id":"36325","cart_key":"b72a5a099433a2099fc3d92f6ad3accf","item_type":"competition","product_id":"6128","product_name":"LedX National Essay Writing Competition, 2022","product_qty":"1","product_price":"199","status":"added","created_date":"2022-08-03 13:31:01"},
              { "id":"9","user_id":"1","cart_key":"95e2b3bc377ab32c26e010300ce0081b","item_type":"classes","product_id":"13971","product_name":"MENTORSHIP","product_qty":"1","product_price":"499.5","status":"added","created_date":"2022-08-03 13:34:28"},
              { "id":"10","user_id":"3508","cart_key":"4139cb778ebae8996577f0a5533e4bb0","item_type":"course","product_id":"26449","product_name":"Cyber Law and Security","product_qty":"1","product_price":"3999","status":"delete","created_date":"2022-08-03 13:36:44"},
              { "id":"11","user_id":"3508","cart_key":"0d761a2f967adfa6ce9660a1738c8306","item_type":"classes","product_id":"14899","product_name":"Combo offer- Advanced Mentorship Programme & ADR Certification","product_qty":"1","product_price":"1499","status":"delete","created_date":"2022-08-03 13:38:01"},
              { "id":"14","user_id":"3508","cart_key":"a9986cb066812f440bc2bb6e3c13696c","item_type":"competition","product_id":"3080","product_name":"LedX Blog Competition","product_qty":"1","product_price":"199","status":"added","created_date":"2022-08-03 13:38:42"},        
              { "id":"15","user_id":"3508","cart_key":"494ba9ff03bdad881378a6fd4092a6c7","item_type":"competition","product_id":"3064","product_name":"Ledx National ADR Drafting Competition","product_qty":"1","product_price":"299","status":"added","created_date":"2022-08-03 13:39:09"},
              { "id":"16","user_id":"36416","cart_key":"0d761a2f967adfa6ce9660a1738c8306","item_type":"classes","product_id":"14899","product_name":"Combo offer- Advanced Mentorship Programme & ADR Certification","product_qty":"1","product_price":"1499","status":"added","created_date":"2022-08-03 13:44:51"},
              { "id":"17","user_id":"26058","cart_key":"7048a4636546df0025a5a78b0fc517c0","item_type":"classes","product_id":"14483","product_name":"Online Certificate Course on Alternative Dispute Resolution","product_qty":"1","product_price":"999","status":"added","created_date":"2022-08-03 14:11:06"},
              { "id":"18","user_id":"20716","cart_key":"f0e37e9e9b28f94f89e67d28df74c2b4","item_type":"course","product_id":"29825","product_name":"International Commercial Arbitration-Interactive Course","product_qty":"1","product_price":"4499","status":"added","created_date":"2022-08-03 14:11:13"},
              { "id":"19","user_id":"20716","cart_key":"e360367584297ee8d2d5afa709cd440e","item_type":"classes","product_id":"10708","product_name":"Criminal Legal Drafting","product_qty":"1","product_price":"499","status":"added","created_date":"2022-08-03 14:12:22"},
              { "id":"21","user_id":"1","cart_key":"b72a5a099433a2099fc3d92f6ad3accf","item_type":"competition","product_id":"6128","product_name":"LedX National Essay Writing Competition, 2022","product_qty":"1","product_price":"199","status":"added","created_date":"2022-08-04 05:57:46"},
              { "id":"22","user_id":"10943","cart_key":"ccbb0d2d7248a094aac08e8ea02fc5b0","item_type":"classes","product_id":"12120","product_name":"CERTIFICATE COURSE ON JUDGMENT READING AND ANALYSIS","product_qty":"1","product_price":"499","status":"added","created_date":"2022-08-04 06:11:11"},
              { "id":"23","user_id":"36842","cart_key":"ca0226c1b273bb50a210ba4a8db4ce8c","item_type":"course","product_id":"12637","product_name":"White Collar Crime","product_qty":"1","product_price":"1999","status":"added","created_date":"2022-08-04 06:11:37"},
              { "id":"24","user_id":"1","cart_key":"3837a451cd0abc5ce4069304c5442c87","item_type":"offer","product_id":"2378","product_name":"Bonanza 6999 u2013 28000","product_qty":"1","product_price":"6999","status":"delete","created_date":"2022-08-04 06:46:07"},
              { "id":"25","user_id":"1","cart_key":"3837a451cd0abc5ce4069304c5442c87","item_type":"offer","product_id":"2378","product_name":"Bonanza 6999 u2013 28000","product_qty":"1","product_price":"6999","status":"delete","created_date":"2022-08-04 06:47:08"},
              { "id":"27","user_id":"13345","cart_key":"7048a4636546df0025a5a78b0fc517c0","item_type":"classes","product_id":"14483","product_name":"Online Certificate Course on Alternative Dispute Resolution","product_qty":"1","product_price":"999","status":"added","created_date":"2022-08-04 10:29:06"},
              { "id":"28","user_id":"35645","cart_key":"d8a3b2dde3181c8257e2e45efbd1e8ae","item_type":"classes","product_id":"12692","product_name":"Advanced Certificate Class On Alternative Dispute Resolution","product_qty":"1","product_price":"7999","status":"added","created_date":"2022-08-04 11:10:31"},
              { "id":"29","user_id":"16054","cart_key":"c7498c23c40caf66d815866fd8c0d398","item_type":"course","product_id":"21795","product_name":"Medical Law and Ethics","product_qty":"1","product_price":"2999","status":"added","created_date":"2022-08-04 12:28:38"}
           ]
           }
*/


            if (string.IsNullOrEmpty(Token))
            {
                objErrorLogAction.SetErrorLog("SyncUsersCart", "Token is not valid", objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
            }

            dynamic jsonData = objData;

            try
            {
                if (objData == null)
                {

                    objErrorLogAction.SetErrorLog("SyncUsersCart", "No Data found", "null");

                    string message = string.Format("No Data found");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);


                }
                else
                {
                    //lstPaidUserModel = JsonConvert.DeserializeObject<List<PaidUserModel>>(data);
                    string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                    if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                    {

                        //JArray UsersCartDetailsJson = jsonData.PaidUserModel;

                        JArray UsersCartDetailsJson = jsonData.UserCartModel;

                        foreach (var item in UsersCartDetailsJson)
                        {
                            lstUserCartModel.Add(item.ToObject<UserCartModel>());
                        }

                        UserCart objUserCart = null;

                        foreach (UserCartModel item in lstUserCartModel.ToList())
                        {
                            objUserCart = new UserCart();

                            objUserCart.CartId = item.id;
                            objUserCart.UserId = item.user_id;
                            objUserCart.CartKey = item.cart_key;
                            objUserCart.ItemType = item.item_type;
                            objUserCart.ProductId = item.product_id;
                            objUserCart.ProductName = item.product_name == null ? "Not Available" : item.product_name.Length > 100 ? item.product_name.Substring(0, 100) : item.product_name;
                            objUserCart.ProductQty = item.product_qty;
                            objUserCart.ProductPrice = item.product_price;
                            objUserCart.Status = item.status;
                            objUserCart.CreatedDate = item.created_date;

                            lstUserCart.Add(objUserCart);
                        }

                        // Save into database

                        CommonAction objCommonAction = new CommonAction();

                        objCommonAction.AddUserCartLst(lstUserCart);

                        return Request.CreateResponse(HttpStatusCode.OK, "Records addedd successfully");

                    }
                    else
                    {
                        objErrorLogAction.SetErrorLog("SyncUserCart", "Token is not valid", objData.ToString());
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                    }
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("SyncUserCart" + message + objData.ToString());
                objErrorLogAction.SetErrorLog("SyncUserCart", message, objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Records not addedd successfully");
            }

        }

        [HttpPost]
        [Route("api/SyncWPData/SyncPaidUser")]
        public HttpResponseMessage PostSyncPaidUsers([FromBody] JObject objData, string Token)
        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            IList<PaidUserModel> lstPaidUserModel = new List<PaidUserModel>();
            IList<PaidUser> lstPaidUser = new List<PaidUser>();

            /* json request format */
            /*
             * 
            {  "PaidUserModel" :
            [	{ "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3381","user_id":"15912","order_id":"49047","order_date":"2022-04-15","user_login":"rakhithakur57057@gmail.com","display_name":"Harshita Thakur","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Harshita Thakur","buyer_last_name":"Thakur","buyer_email":"rakhithakur57057@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+919754879051","order_type":"Event","payment_method":"razorpay","utm_id":"1304LRIM222","payment_date":"2022-04-15 12:19:53","gender":""},
                    { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3376","user_id":"15906","order_id":"49034","order_date":"2022-04-15","user_login":"reet parihar","display_name":"reet parihar","order_item_name":"LedX National Article Writing Competition","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"199","product_gross_revenue":"199","sale_amount":"199","net_total_amount":"199","order_status":"Completed","buyer_first_name":"reet","buyer_last_name":"parihar","buyer_email":"reetparihar1601@gmail.com","city":"Lucknow","state":"UP","country":"IN","buyer_mobile_no":"+918874869999","order_type":"Event","payment_method":"razorpay","payment_date":"2022-04-15 10:46:02","gender":""},
                    { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3375","user_id":"15901","order_id":"49031","order_date":"2022-04-15","user_login":"sahilkamdar@gmail.com","display_name":"Sahil Kamdar","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Sahil Kamdar","buyer_last_name":"Kamdar","buyer_email":"sahilkamdar@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+919343676244","order_type":"Event","payment_method":"razorpay","utm_id":"1304LRIM222","payment_date":"2022-04-15 10:37:21","gender":"Male"},
                    { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3372","user_id":"15878","order_id":"49029","order_date":"2022-04-15","user_login":"kamdars20@gmail.com","display_name":"Sneha kamdar","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Sneha kamdar","buyer_last_name":"Kamdar","buyer_email":"kamdars20@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+917000526993","order_type":"Event","payment_method":"razorpay","utm_id":"1304LRIM222","payment_date":"2022-04-15 10:34:13","gender":""},
                    { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3358","user_id":"15635","order_id":"49023","order_date":"2022-04-15","user_login":"hy2748141@gmail.com","display_name":"Himanshu Yadav","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Himanshu Yadav","buyer_last_name":"Yadav","buyer_email":"hy2748141@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+919302234671","order_type":"Event","payment_method":"razorpay","payment_date":"2022-04-15 10:20:42","gender":"Female"}
             ]
            }

*/


            if (string.IsNullOrEmpty(Token))
            {
                objErrorLogAction.SetErrorLog("SyncPaidUsers", "Token is not valid", objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
            }


            dynamic jsonData = objData;

            try
            {
                if (objData == null)
                {

                    objErrorLogAction.SetErrorLog("SyncPaidUsers", "No Data found", "null");

                    string message = string.Format("No Data found");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);


                }
                else
                {
                    //lstPaidUserModel = JsonConvert.DeserializeObject<List<PaidUserModel>>(data);
                    string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                    if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                    {

                        JArray PaidUseDetailsJson = jsonData.PaidUserModel;

                        foreach (var item in PaidUseDetailsJson)
                        {
                            lstPaidUserModel.Add(item.ToObject<PaidUserModel>());
                        }

                        PaidUser objPaidUser = null;

                        foreach (PaidUserModel item in lstPaidUserModel.ToList())
                        {
                            objPaidUser = new PaidUser();



                            objPaidUser.CouponId = item.Coupon_Id;
                            objPaidUser.CouponCode = item.coupon_code == null ? "Not Available" : item.coupon_code.Length > 50 ? item.coupon_code.Substring(0, 50) : item.coupon_code;
                            objPaidUser.UserId = item.user_id;
                            objPaidUser.ProductType = item.ProductType;
                            objPaidUser.OrderId = item.order_id;
                            objPaidUser.OrderDate = item.order_date;
                            objPaidUser.UserLogin = item.user_login == null ? "Not Available" : item.user_login.Length > 100 ? item.user_login.Substring(0, 100) : item.user_login;
                            //objPaidUser.DisplayName = item.display_name;
                            objPaidUser.DisplayName = item.display_name == null ? "Not Available" : item.display_name.Length > 50 ? item.display_name.Substring(0, 50): item.display_name;
                            objPaidUser.OrderItemName = item.order_item_name == null ? "Not Available" : item.order_item_name.Length > 250 ? item.order_item_name.Substring(0, 250) : item.order_item_name;
                            objPaidUser.OrderItemType = item.order_item_type == null ? "Not Available" : item.order_item_type.Length > 50 ? item.order_item_type.Substring(0, 50) : item.order_item_type;
                            objPaidUser.OrderQty = item.order_qty;
                            objPaidUser.ProductNetRevenue = item.product_net_revenue;
                            objPaidUser.ProductGrossRevenue = item.product_gross_revenue;

                            objPaidUser.CouponAmount = item.coupon_amount;
                            objPaidUser.TaxAmount = item.tax_amount;
                            objPaidUser.DiscountAmount = item.discount_amount;
                            objPaidUser.TaxTotalAmount = item.tax_total_amount;

                            objPaidUser.SaleAmount = item.sale_amount;

                            objPaidUser.NetTotalAmount = item.net_total_amount;
                            objPaidUser.OrderStatus = item.order_status == null ? "Not Available" : item.order_status.Length > 50 ? item.order_status.Substring(0, 50) : item.order_status;
                            objPaidUser.BuyerFirstName = item.buyer_first_name == null ? "Not Available" : item.buyer_first_name.Length > 50 ? item.buyer_first_name.Substring(0, 50) : item.buyer_first_name;
                            objPaidUser.BuyerLastName = item.buyer_last_name == null ? "Not Available" : item.buyer_last_name.Length > 50 ? item.buyer_last_name.Substring(0, 50) : item.buyer_last_name;
                            objPaidUser.BuyerEmail = item.buyer_email == null ? "Not Available" : item.buyer_email.Length > 100 ? item.buyer_email.Substring(0,100) : item.buyer_email;
                            objPaidUser.Gender = item.gender == null ? "NotAvailable" : item.gender.Length >10 ? item.gender.Substring(0, 10) : item.gender;
                            objPaidUser.City = item.city == null ? "Not Available" : item.city.Length > 50 ? item.city.Substring(0, 50) : item.city;
                            objPaidUser.State = item.state == null ? "Not Available" : item.state.Length > 50 ? item.state.Substring(0, 50) : item.state;
                            objPaidUser.Country = item.country == null ? "Not Available" : item.country.Length > 10 ? item.country.Substring(0,10) : item.country;
                            objPaidUser.BuyerMobileNo = item.buyer_mobile_no == null ? "Not Available" : item.buyer_mobile_no.Length > 50 ? item.buyer_mobile_no.Substring(0, 50) : item.buyer_mobile_no;
                            objPaidUser.OrderType = item.order_type == null ? "Not Available" : item.order_type.Length > 50 ? item.order_type.Substring(0, 50) : item.order_type;
                            objPaidUser.PaymentMethod = item.payment_method == null ? "Not Available" : item.payment_method.Length > 50 ? item.payment_method.Substring(0, 50) : item.payment_method;
                            objPaidUser.PaymentDate = item.payment_date;
                            objPaidUser.UtmId = item.utm_id == null ? "Not Available" : item.utm_id.Length > 50 ? item.utm_id.Substring(0, 50) : item.utm_id;

                            objPaidUser.CreatedDate = System.DateTime.Now;
                            lstPaidUser.Add(objPaidUser);
                        }

                        // Save into database

                        PaidUserAction objPaidUserAction = new PaidUserAction();
                        objPaidUserAction.AddPaidUserLst(lstPaidUser);

                        // call the store procedure to perform Action

                        objPaidUserAction.SPProcessPaidUser();

                        return Request.CreateResponse(HttpStatusCode.OK, "Records addedd successfully");

                    }
                    else
                    {
                        objErrorLogAction.SetErrorLog("SyncPaidUsers", "Token is not valid", objData.ToString());
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                    }



                }

            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("SyncPaidUsers" + message + objData.ToString());
                objErrorLogAction.SetErrorLog("SyncPaidUsers", message, objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Records not addedd successfully");
            }

        }

        [HttpPost]
        [Route("api/SyncWPData/SyncRegisteredUsers")]
        public HttpResponseMessage PostSyncRegisteredUsers([FromBody] JObject objData, string Token)

        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            IList<RegisteredUsersModel> lstRegisteredUsersModel = new List<RegisteredUsersModel>();
            IList<RegisteredUser> lstRegisteredUser = new List<RegisteredUser>();

            /* json request format */
            /*
             {  "RegisteredUsersModel" :[ 
                    {"registration_date":"2022-04-13","user_login":"Nihardhalani80@gmail.com","user_id":"15660","user_name":" ","display_name":"Nihar dhalani","user_email":"Nihardhalani80@gmail.com","mobile_no":"+917489573453","city":null,"state":null,"post_code":null,"country":null,"last_active_date":"2022-04-13 10:47:37","user_status":"0","utm_medium":"Not Defined","utm_campaign":"Not Defined","utm_source":"Not Defined","is_test_user":"N","utm_id":"Not Defined"},
                    {"registration_date":"2022-04-13","user_login":"janishajain21@gmail.com","user_id":"15659","user_name":" ","display_name":"Janisha jain","user_email":"janishajain21@gmail.com","mobile_no":"+919826034716","city":null,"state":null,"post_code":null,"country":null,"last_active_date":"2022-04-13 10:28:38","user_status":"0","utm_medium":"Not Defined","utm_campaign":"Not Defined","utm_source":"Not Defined","is_test_user":"N","utm_id":"Not Defined"},
                    {"registration_date":"2022-04-13","user_login":"aashiraasifofficial@gmail.com","user_id":"15658","user_name":" ","display_name":"Aashir Aasif","user_email":"aashiraasifofficial@gmail.com","mobile_no":"+918319843385","city":null,"state":null,"post_code":null,"country":null,"last_active_date":"2022-04-13 10:22:53","user_status":"0","utm_medium":"Not Defined","utm_campaign":"Not Defined","utm_source":"Not Defined","is_test_user":"N","utm_id":"Not Defined"},
                    {"registration_date":"2022-04-13","user_login":"sreelekshmy03@gmail.com","user_id":"15657","user_name":" ","display_name":"Sreelekshmy L","user_email":"sreelekshmy03@gmail.com","mobile_no":"+918606289785","city":null,"state":null,"post_code":null,"country":null,"last_active_date":"2022-04-13 10:08:55","user_status":"0","utm_medium":"Paid-Ads","utm_campaign":"Free-Course--FB-Campaign-11-Jan","utm_source":"Facebook-Ads","is_test_user":"N","utm_id":"2022Jan0035"},
                    {"registration_date":"2022-04-13","user_login":"Sania.mirza.baig875@gmail.com","user_id":"15656","user_name":"Sania Mirza Baig Mirza","display_name":"Sania Mirza Baig","user_email":"Sania.mirza.baig875@gmail.com","mobile_no":"+916232385854","city":"Bhopal","state":"MP","post_code":"462023","country":"IN","last_active_date":"2022-04-13 00:00:00","user_status":"0","utm_medium":"Not Defined","utm_campaign":"Not Defined","utm_source":"Not Defined","is_test_user":"N","utm_id":"Not Defined"}
                    ]}
           */

            //string jsonstring = data.ToString();
            // Declare Table model
            if (string.IsNullOrEmpty(Token))
            {
                objErrorLogAction.SetErrorLog("SyncRegisteredUsers", " Token is not valid", objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
            }

            dynamic jsonData = objData;
            try
            {
                if (objData == null)
                {
                    string message = string.Format("No Data found");
                    objErrorLogAction.SetErrorLog("SyncRegisteredUsers", message, "null");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
                else
                {

                    //lstRegisteredUsersModel = JsonConvert.DeserializeObject<List<RegisteredUsersModel>>(data);
                    string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                    if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                    {
                        JArray RegistereUseDetailsJson = jsonData.RegisteredUsersModel;

                        foreach (var item in RegistereUseDetailsJson)
                        {
                            lstRegisteredUsersModel.Add(item.ToObject<RegisteredUsersModel>());
                        }
                        RegisteredUser objRegisteredUser = null;

                        foreach (RegisteredUsersModel item in lstRegisteredUsersModel.ToList())
                        {
                            objRegisteredUser = new RegisteredUser();


                            objRegisteredUser.UtmId = item.utm_id == null ? "Not Available" : item.utm_id.Length > 50 ? item.utm_id.Substring(0, 50) : item.utm_id;

                            // if  [utm_id] is null or not define  then
                            if (string.IsNullOrEmpty(item.utm_id) || (item.utm_id == "Not Defined"))
                            {

                                objRegisteredUser.UtmMedium = "Ledx";
                                objRegisteredUser.UtmCampaign = "Ledx";
                                objRegisteredUser.UtmSource = "Ledx";
                                objRegisteredUser.UtmId = "UTMWPSITE";

                            }
                            else
                            {

                                objRegisteredUser.UtmMedium = item.utm_medium == null ? "Not Available" : item.utm_medium.Length > 100 ? item.utm_medium.Substring(0, 100) : item.utm_medium;
                                objRegisteredUser.UtmCampaign = item.utm_campaign == null ? "Not Available" : item.utm_campaign.Length > 100 ? item.utm_campaign.Substring(0, 100) : item.utm_campaign; 
                                objRegisteredUser.UtmSource = item.utm_source == null ? "Not Available" : item.utm_source.Length > 100 ? item.utm_source.Substring(0,100) : item.utm_source;
                            }

                            objRegisteredUser.UserSource = item.user_type == null ? "WEBSITE" : item.user_type == "Not Defined" ? "WEBSITE" : item.user_type;

                            objRegisteredUser.RegistrationDate = item.registration_date;
                            objRegisteredUser.UserLogin = item.user_login == null ? "Not Available" : item.user_login.Length > 100 ? item.user_login.Substring(0, 100) : item.user_login;
                            objRegisteredUser.UserId = item.user_id;
                            objRegisteredUser.UserName = item.user_name == null ? "Not Available" : item.user_name.Length > 50 ? item.user_name.Substring(0, 50) : item.user_name;
                            objRegisteredUser.DisplayName = item.display_name == null ? "Not Available" : item.display_name.Length > 50 ? item.display_name.Substring(0, 50) : item.display_name;
                            objRegisteredUser.UserEmail = item.user_email == null ? "Not Available" : item.user_email.Length > 100 ? item.user_email.Substring(0,100) : item.user_email;
                            objRegisteredUser.MobileNo = item.mobile_no == null ? "Not Available" : item.mobile_no.Length > 20 ? item.mobile_no.Substring(0, 20) : item.mobile_no;
                            
                            objRegisteredUser.Gender = item.gender == null ? "Not Available" : item.gender.Length > 10 ? item.gender.Substring(0, 10) : item.gender;

                            if (objRegisteredUser.Gender == "Not Available" && objRegisteredUser.DisplayName != "Not Available")
                            {
                                try
                                {
                                    string[] name = item.display_name.Split(' ');

                                    string url = "https://api.genderize.io?name=" + name[0] + "&country_id=IN";

                                    WebRequest request = HttpWebRequest.Create(url);
                                    WebResponse response = request.GetResponse();
                                    StreamReader reader = new StreamReader(response.GetResponseStream());
                                    string urlTresponse = reader.ReadToEnd(); // it takes the response from your url. now you can use as your need  

                                    JavaScriptSerializer jss = new JavaScriptSerializer();

                                    GenderModel user = jss.Deserialize<GenderModel>(urlTresponse);

                                    objRegisteredUser.Gender = user.gender.Length > 10 ? item.gender.Substring(0, 10) : user.gender;
                                }
                                catch { }
                            }

                            objRegisteredUser.City = item.city == null ? "Not Available" : item.city.Length > 100 ? item.city.Substring(0, 100) : item.city;
                            objRegisteredUser.State = item.state == null ? "Not Available" : item.state.Length > 100 ? item.state.Substring(0, 100) : item.state;
                            objRegisteredUser.PostCode = item.postcode == null ? "Not Available" : item.postcode.Length >20 ? item.postcode.Substring(0, 20) : item.postcode;

                            objRegisteredUser.Country = item.country == null ? "Not Available" : item.country.Length > 10 ? item.country.Substring(0, 10) : item.country;
                            objRegisteredUser.LastActiveDate = item.last_active_date;
                            objRegisteredUser.PursuingYear = item.pursuing_year == null ? "Not Available" : item.pursuing_year.Length > 50 ? item.pursuing_year.Substring(0, 50) : item.pursuing_year;

                            //objRegisteredUser.UserStatus = item.user_status;

                            if (string.IsNullOrEmpty(item.is_test_user) || (item.is_test_user == "N"))
                            {
                                objRegisteredUser.IsTestUser = false;
                            }
                            else { objRegisteredUser.IsTestUser = true; }

                            // objRegisteredUser.IsTestUser = item.is_test_user;
                            // objRegisteredUser.IsTestUser1 = item.is_test_user1;

                            //objRegisteredUser.isPaid = item.isPaid;

                            objRegisteredUser.CreatedDate = System.DateTime.Now;
                            lstRegisteredUser.Add(objRegisteredUser);
                        }


                        // Save into database

                        RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                        objRegisteredUserAction.AddRegisteredUserLst(lstRegisteredUser);

                        // call the store procedure to perform Action

                        objRegisteredUserAction.SPProcessRegisteredUser();

                        return Request.CreateResponse(HttpStatusCode.OK, "Records Addedd Successfully");
                    }
                    else
                    {
                        objErrorLogAction.SetErrorLog("SyncRegisteredUsers", " Token is not valid", objData.ToString());
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                    }
                }


            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("SyncRegisteredUsers"+ message+ objData.ToString());
                objErrorLogAction.SetErrorLog("SyncRegisteredUsers", message, objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }



        }


        [HttpPost]
        [Route("api/SyncWPData/SyncMooveActivityLog")]
        public HttpResponseMessage PostSyncMooveActivityLog([FromBody] JObject objData, string Token)
        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            IList<MooveActivityModel> lstMooveActivityModelcs = new List<MooveActivityModel>();
            IList<MooveActivityLog> lstMooveActivityLog = new List<MooveActivityLog>();


            //data = @"[
            //            {""id"":""349740"",""post_id"":""42365"",""user_id"":""0"",""user_ip"":""132.154.152.27"",""display_name"":""Unknown"",""user_email"":null,""referer"":"""",""permalink"":""https:\/\/ledx.law\/category\/corporate-law\/"",""campaign_id"":""164637363942365"",""city"":""Unknown"",""utm_source"":null,""utm_medium"":null,""utm_campaign"":null,""device"":""Mozilla\/5.0 (Linux; Android 12; CPH2213) AppleWebKit\/537.36 (KHTML, like Gecko) Chrome\/100.0.4896.79 Mobile Safari\/537.36"",""device_id"":""Linux; Android 12; CPH2213"",""utm_id"":null,""status"":""visited"",""post_type"":""lp_course"",""time_spent"":""73"",""month_year"":""042022"",""type"":""0"",""event"":""0"",""extras"":null,""user_session_id"":""287be8775ad5de6c03dfc915a4321057"",""post_title"":""Corporate law"",""visit_date"":""2022-04-13 10:30:45""},
            //            {""id"":""349741"",""post_id"":""48603"",""user_id"":""4"",""user_ip"":""115.246.49.98"",""display_name"":""Shubham Tiwari"",""user_email"":""Shubham.Tiwari@ledx.law"",""referer"":""https:\/\/ledx.law\/free-clat-bootcamp\/"",""permalink"":""https:\/\/ledx.law\/category\/live-classrooms\/"",""campaign_id"":""164983267348603"",""city"":""Unknown"",""utm_source"":null,""utm_medium"":null,""utm_campaign"":null,""device"":""Mozilla\/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit\/537.36 (KHTML, like Gecko) Chrome\/100.0.4896.75 Safari\/537.36"",""device_id"":""Windows NT 10.0; Win64; x64"",""utm_id"":null,""status"":""visited"",""post_type"":""lp_course"",""time_spent"":""3"",""month_year"":""042022"",""type"":""0"",""event"":""0"",""extras"":null,""user_session_id"":""721d32d5ab9e7eea0e1be05905866a0e"",""post_title"":""Live Classrooms"",""visit_date"":""2022-04-13 10:30:48""},
            //            {""id"":""349742"",""post_id"":""48603"",""user_id"":""4"",""user_ip"":""115.246.49.98"",""display_name"":""Shubham Tiwari"",""user_email"":""Shubham.Tiwari@ledx.law"",""referer"":""https:\/\/ledx.law\/category\/live-classrooms\/"",""permalink"":""https:\/\/ledx.law\/courses\/clat-legal-reasoning-free-classes\/"",""campaign_id"":""164983267348603"",""city"":""Unknown"",""utm_source"":null,""utm_medium"":null,""utm_campaign"":null,""device"":""Mozilla\/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit\/537.36 (KHTML, like Gecko) Chrome\/100.0.4896.75 Safari\/537.36"",""device_id"":""Windows NT 10.0; Win64; x64"",""utm_id"":null,""status"":""visited"",""post_type"":""lp_course"",""time_spent"":""0"",""month_year"":""042022"",""type"":""0"",""event"":""0"",""extras"":null,""user_session_id"":""721d32d5ab9e7eea0e1be05905866a0e"",""post_title"":""CLAT Legal Reasoning â€“ What to Study?"",""visit_date"":""2022-04-13 10:30:53""},
            //            {""id"":""349743"",""post_id"":""44786"",""user_id"":""12464"",""user_ip"":""136.232.171.10"",""display_name"":""Adarsh Patel"",""user_email"":""adarshpatel9926@gmail.com"",""referer"":""https:\/\/www.google.com\/"",""permalink"":""https:\/\/ledx.law\/category\/free-courses\/"",""campaign_id"":""164690707044786"",""city"":""Bhiwani"",""utm_source"":null,""utm_medium"":null,""utm_campaign"":null,""device"":""Mozilla\/5.0 (Linux; Android 11; RMX2151) AppleWebKit\/537.36 (KHTML, like Gecko) Chrome\/100.0.4896.79 Mobile Safari\/537.36"",""device_id"":""Linux; Android 11; RMX2151"",""utm_id"":null,""status"":""visited"",""post_type"":""lp_course"",""time_spent"":""8"",""month_year"":""042022"",""type"":""0"",""event"":""0"",""extras"":null,""user_session_id"":""26598c29c02df85c44c6bd22fbbcc01c"",""post_title"":""Free Courses"",""visit_date"":""2022-04-13 10:31:12""},
            //            {""id"":""349744"",""post_id"":""43146"",""user_id"":""12464"",""user_ip"":""136.232.171.10"",""display_name"":""Adarsh Patel"",""user_email"":""adarshpatel9926@gmail.com"",""referer"":""https:\/\/ledx.law\/category\/free-courses\/"",""permalink"":""https:\/\/ledx.law\/courses\/c-l-a-t-legal-reasoning-interactive-course\/"",""campaign_id"":""164663894743146"",""city"":""Bhiwani"",""utm_source"":null,""utm_medium"":null,""utm_campaign"":null,""device"":""Mozilla\/5.0 (Linux; Android 11; RMX2151) AppleWebKit\/537.36 (KHTML, like Gecko) Chrome\/100.0.4896.79 Mobile Safari\/537.36"",""device_id"":""Linux; Android 11; RMX2151"",""utm_id"":null,""status"":""visited"",""post_type"":""lp_course"",""time_spent"":""22"",""month_year"":""042022"",""type"":""0"",""event"":""0"",""extras"":null,""user_session_id"":""26598c29c02df85c44c6bd22fbbcc01c"",""post_title"":""C.L.A.T. Legal Reasoning- Interactive Course"",""visit_date"":""2022-04-13 10:31:27""}
            //            ]";
            if (string.IsNullOrEmpty(Token))
            {
                objErrorLogAction.SetErrorLog("SyncMooveActivityLog", "Token is not valid", objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token is not valid");
            }

            try
            {
                if (objData == null)
                {
                    string message = string.Format("No Data found");
                    objErrorLogAction.SetErrorLog("SyncMooveActivityLog", message, "null");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
                else
                {

                    //lstMooveActivityModelcs = JsonConvert.DeserializeObject<List<MooveActivityModel>>(data);
                    string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                    if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                    {

                        dynamic jsonData = objData;
                        JArray MooveActivityDetailsJson = jsonData.MooveActivityModel;

                        foreach (var item in MooveActivityDetailsJson)
                        {
                            lstMooveActivityModelcs.Add(item.ToObject<MooveActivityModel>());
                        }


                        MooveActivityLog objMooveActivityLog = null;
                        // MooveActivityLogAction objMooveActivityLogAction = new MooveActivityLogAction();
                        foreach (MooveActivityModel item in lstMooveActivityModelcs.ToList())
                        {
                            objMooveActivityLog = new MooveActivityLog();

                            objMooveActivityLog.ActivityId = item.id;
                            objMooveActivityLog.PostId = item.post_id;
                            objMooveActivityLog.VisitDate = item.visit_date;
                            objMooveActivityLog.UserId = item.user_id;
                            objMooveActivityLog.UserIp = item.user_ip == null ? "Not Available" : item.user_ip.Length > 50 ? item.user_ip.Substring(0, 50) : item.user_ip;

                            //  == null ? "Not Available" : item.display_name.Length > 50 ? item.display_name.Substring(0, 50) : item.display_name;
                            objMooveActivityLog.ProductType = item.ProductType;
                            objMooveActivityLog.DisplayName = item.display_name == null ? "Not Available" : item.display_name.Length > 100 ? item.display_name.Substring(0, 100) : item.display_name;
                            objMooveActivityLog.UserEmail = item.user_email == null ? "Not Available" : item.user_email.Length > 50 ? item.user_email.Substring(0, 50) : item.user_email;
                            objMooveActivityLog.Referer = item.referer == null ? "Not Available" : item.referer.Length > 500 ? item.referer.Substring(0, 500) : item.referer;
                            objMooveActivityLog.Permalink = item.permalink == null ? "Not Available" : item.permalink.Length > 250 ? item.permalink.Substring(0, 250) : item.permalink;
                            objMooveActivityLog.CampaignId = item.campaign_id == null ? "Not Available" : item.campaign_id.Length > 50 ? item.campaign_id.Substring(0, 50) : item.campaign_id;
                            objMooveActivityLog.City = item.city == null ? "Not Available" : item.city.Length > 50 ? item.city.Substring(0, 50) : item.city;
                            objMooveActivityLog.UtmSource = item.utm_source == null ? "Not Available" : item.utm_source.Length > 50 ? item.utm_source.Substring(0, 50) : item.utm_source;
                            objMooveActivityLog.UtmMedium = item.utm_medium == null ? "Not Available" : item.utm_medium.Length > 50 ? item.utm_medium.Substring(0, 50) : item.utm_medium;
                            objMooveActivityLog.UtmCampaign = item.utm_campaign == null ? "Not Available" : item.utm_campaign.Length > 200 ? item.utm_campaign.Substring(0, 200) : item.utm_campaign;
                            objMooveActivityLog.Device = item.device == null ? "Not Available" : item.device.Length > 250 ? item.device.Substring(0, 250) : item.device;
                            objMooveActivityLog.DeviceId = item.device_id == null ? "Not Available" : item.device_id.Length > 250 ? item.device_id.Substring(0, 250) : item.device_id;
                            objMooveActivityLog.UtmId = item.utm_id == null ? "Not Available" : item.utm_id.Length > 50 ? item.utm_id.Substring(0, 50) : item.utm_id;
                            objMooveActivityLog.Status = item.status == null ? "Not Available" : item.status.Length > 20 ? item.status.Substring(0,20) : item.status;
                            objMooveActivityLog.UserSessionId = item.user_session_id == null ? "Not Available" : item.user_session_id.Length > 50 ? item.user_session_id.Substring(0, 50) : item.user_session_id;
                            objMooveActivityLog.PostType = item.post_type == null ? "Not Available" : item.post_type.Length > 50 ? item.post_type.Substring(0, 50) : item.post_type;
                            objMooveActivityLog.TimeSpent = item.time_spent;
                            objMooveActivityLog.PostTitle = item.post_title == null ? "Not Available" : item.post_title.Length > 250 ? item.post_title.Substring(0, 250) : item.post_title;
                            objMooveActivityLog.IsTestUser = item.IsTestUser;


                            lstMooveActivityLog.Add(objMooveActivityLog);
                            //objMooveActivityLogAction.AddMooveActivityLog(objMooveActivityLog);
                        }


                        // Save into database

                        MooveActivityLogAction objMooveActivityLogAction = new MooveActivityLogAction();
                        objMooveActivityLogAction.AddMooveActivityLogLst(lstMooveActivityLog);



                        return Request.CreateResponse(HttpStatusCode.OK, "Records Addedd Successfully");
                    }
                    else
                    {
                        objErrorLogAction.SetErrorLog("SyncMooveActivityLog", "Token is not valid", objData.ToString());
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token is not valid");
                    }
                }


            }
            catch (Exception ex)
            {
                //string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("SyncMooveActivityLog" + ex.Message.ToString()+ objData.ToString());

                objErrorLogAction.SetErrorLog("SyncMooveActivityLog", ex.Message.ToString(), objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message.ToString());
            }



        }

        [HttpGet]
        [Route("api/SyncWPData/MaxID")]
        public HttpResponseMessage GetMaxID(string Token)
        {

            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {

                // Get max id from database


                string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();
                if (string.IsNullOrEmpty(Token.ToString()))
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                }

                else if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                {

                    RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                    string maxid = objRegisteredUserAction.GetMaxId();
                    string maxid2 = maxid.TrimStart('"').TrimEnd('"');

                    JObject json = JObject.Parse(maxid2);

                    return Request.CreateResponse(HttpStatusCode.OK, json);

                }
                else
                {
                    objErrorLogAction.SetErrorLog("MaxID", " Token is not valid", "Get method");
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("MaxID" + ex.Message.ToString() + "Get method");
                objErrorLogAction.SetErrorLog("MaxID", message, "Get method");
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Records not found");
            }

        }

        [HttpGet]
        [Route("api/SyncWPData/AllUnderProcessingOrders")]
        public HttpResponseMessage GetAllUnderProcessingOrders(string Token)
        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {

                // Get max id from database


                string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();
                if (string.IsNullOrEmpty(Token.ToString()))
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                }

                //else if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))

                else if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                {

                    PaidUserAction objPaidUserAction = new PaidUserAction();
                    string orderids = objPaidUserAction.GetAllUnderProcessingOrders();

                    if (!string.IsNullOrEmpty(orderids))
                        return Request.CreateResponse(HttpStatusCode.OK, orderids);

                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.OK, "No records found");

                    }


                }
                else
                {
                    objErrorLogAction.SetErrorLog("AllUnderProcessingOrders", "Token is not valid", "Get method");
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token is not valid");
                }
            }


            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("AllUnderProcessingOrders" + ex.Message.ToString() + "Get method");
                objErrorLogAction.SetErrorLog("AllUnderProcessingOrders", message, "Get method");
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Records not found");
            }

        }

        [HttpPost]
        [Route("api/SyncWPData/UpdatePaidUsers")]
        public HttpResponseMessage PostUpdatePaidUsers([FromBody] JObject objData, string Token)
        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            IList<PaidUserModel> lstPaidUserModel = new List<PaidUserModel>();
            //IList<PaidUser> lstPaidUser = new List<PaidUser>();
            /*
              {
                "PaidUserModel" :
            [   { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3381","user_id":"15912","order_id":"49047","order_date":"2022-04-15","user_login":"rakhithakur57057@gmail.com","display_name":"Harshita Thakur","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Harshita Thakur","buyer_last_name":"Thakur","buyer_email":"rakhithakur57057@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+919754879051","order_type":"Event","payment_method":"razorpay","utm_id":"1304LRIM222","payment_date":"2022-04-15 12:19:53","gender":""},
                    { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3376","user_id":"15906","order_id":"49034","order_date":"2022-04-15","user_login":"reet parihar","display_name":"reet parihar","order_item_name":"LedX National Article Writing Competition","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"199","product_gross_revenue":"199","sale_amount":"199","net_total_amount":"199","order_status":"Completed","buyer_first_name":"reet","buyer_last_name":"parihar","buyer_email":"reetparihar1601@gmail.com","city":"Lucknow","state":"UP","country":"IN","buyer_mobile_no":"+918874869999","order_type":"Event","payment_method":"razorpay","payment_date":"2022-04-15 10:46:02","gender":""},
                    { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3375","user_id":"15901","order_id":"49031","order_date":"2022-04-15","user_login":"sahilkamdar@gmail.com","display_name":"Sahil Kamdar","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Sahil Kamdar","buyer_last_name":"Kamdar","buyer_email":"sahilkamdar@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+919343676244","order_type":"Event","payment_method":"razorpay","utm_id":"1304LRIM222","payment_date":"2022-04-15 10:37:21","gender":"Male"},
                    { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3372","user_id":"15878","order_id":"49029","order_date":"2022-04-15","user_login":"kamdars20@gmail.com","display_name":"Sneha kamdar","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Sneha kamdar","buyer_last_name":"Kamdar","buyer_email":"kamdars20@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+917000526993","order_type":"Event","payment_method":"razorpay","utm_id":"1304LRIM222","payment_date":"2022-04-15 10:34:13","gender":""},
                    { "order_year":"2022","order_quarter":"2","order_month":"4","order_day":"15","current_year":"2022","current_quarter":"2","current_month":"4","current_day":"15","customer_id":"3358","user_id":"15635","order_id":"49023","order_date":"2022-04-15","user_login":"hy2748141@gmail.com","display_name":"Himanshu Yadav","order_item_name":"Legge Rhythms International Model United Nations","order_item_type":"line_item","order_qty":"1.0000","product_net_revenue":"1326","product_gross_revenue":"1326","sale_amount":"1326","net_total_amount":"1326","order_status":"Completed","buyer_first_name":"Himanshu Yadav","buyer_last_name":"Yadav","buyer_email":"hy2748141@gmail.com","city":"Bhopal","state":"MP","country":"IN","buyer_mobile_no":"+919302234671","order_type":"Event","payment_method":"razorpay","payment_date":"2022-04-15 10:20:42","gender":"Female"}
             ]
            }
            */


            if (string.IsNullOrEmpty(Token))
            {
                objErrorLogAction.SetErrorLog("UpdatePaidUsers", "Token is not valid", objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
            }

            dynamic jsonData = objData;

            if (jsonData == null)
            {
                string message = string.Format("No Data found");
                objErrorLogAction.SetErrorLog("UpdatePaidUsers", "Token is not valid", "null");
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }
            try
            {


                //lstPaidUserModel = JsonConvert.DeserializeObject<List<PaidUserModel>>(data);
                string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                {

                    //List<int> orderlist = new List<int>();

                    //foreach (string number in orderides.Split(','))
                    //    orderlist.Add(Int32.Parse(number));


                    JArray PaidUseDetailsJson = jsonData.PaidUserModel;

                    foreach (var item in PaidUseDetailsJson)
                    {
                        lstPaidUserModel.Add(item.ToObject<PaidUserModel>());
                    }


                    PaidUser objPaidUser = null;
                    PaidUserAction objPaidUserAction = new PaidUserAction();
                    foreach (PaidUserModel item in lstPaidUserModel.ToList())
                    {

                        // get records based on orderid 
                        objPaidUser = objPaidUserAction.GetPaidUserByOrderId(item.order_id);

                        if (objPaidUser != null)
                        {


                            objPaidUser.CouponId = item.Coupon_Id;
                            objPaidUser.CouponCode = item.coupon_code == null ? "Not Available" : item.coupon_code.Length > 50 ? item.coupon_code.Substring(0, 50) : item.coupon_code;
                            objPaidUser.UserId = item.user_id;
                            objPaidUser.OrderId = item.order_id;
                            objPaidUser.OrderDate = item.order_date;
                            objPaidUser.UserLogin = item.user_login == null ? "Not Available" : item.user_login.Length > 100 ? item.user_login.Substring(0, 100) : item.user_login;
                            //objPaidUser.DisplayName = item.display_name;
                            objPaidUser.DisplayName = item.display_name == null ? "Not Available" : item.display_name.Length > 50 ? item.display_name.Substring(0, 50) : item.display_name;
                            objPaidUser.OrderItemName = item.order_item_name == null ? "Not Available" : item.order_item_name.Length > 250 ? item.order_item_name.Substring(0, 250) : item.order_item_name;
                            objPaidUser.OrderItemType = item.order_item_type == null ? "Not Available" : item.order_item_type.Length > 50 ? item.order_item_type.Substring(0, 50) : item.order_item_type;
                            objPaidUser.OrderQty = item.order_qty;
                            objPaidUser.ProductNetRevenue = item.product_net_revenue;
                            objPaidUser.ProductGrossRevenue = item.product_gross_revenue;

                            objPaidUser.CouponAmount = item.coupon_amount;
                            objPaidUser.TaxAmount = item.tax_amount;
                            objPaidUser.DiscountAmount = item.discount_amount;
                            objPaidUser.TaxTotalAmount = item.tax_total_amount;

                            objPaidUser.SaleAmount = item.sale_amount;

                            objPaidUser.NetTotalAmount = item.net_total_amount;
                            objPaidUser.OrderStatus = item.order_status == null ? "Not Available" : item.order_status.Length > 50 ? item.order_status.Substring(0, 50) : item.order_status;
                            objPaidUser.BuyerFirstName = item.buyer_first_name == null ? "Not Available" : item.buyer_first_name.Length > 50 ? item.buyer_first_name.Substring(0, 50) : item.buyer_first_name;
                            objPaidUser.BuyerLastName = item.buyer_last_name == null ? "Not Available" : item.buyer_last_name.Length > 50 ? item.buyer_last_name.Substring(0, 50) : item.buyer_last_name;
                            objPaidUser.BuyerEmail = item.buyer_email == null ? "Not Available" : item.buyer_email.Length > 100 ? item.buyer_email.Substring(0, 100) : item.buyer_email;
                            objPaidUser.Gender = item.gender == null ? "NotAvailable" : item.gender.Length > 10 ? item.gender.Substring(0, 10) : item.gender;
                            objPaidUser.City = item.city == null ? "Not Available" : item.city.Length > 50 ? item.city.Substring(0, 50) : item.city;
                            objPaidUser.State = item.state == null ? "Not Available" : item.state.Length > 50 ? item.state.Substring(0, 50) : item.state;
                            objPaidUser.Country = item.country == null ? "Not Available" : item.country.Length > 10 ? item.country.Substring(0, 10) : item.country;
                            objPaidUser.BuyerMobileNo = item.buyer_mobile_no == null ? "Not Available" : item.buyer_mobile_no.Length > 50 ? item.buyer_mobile_no.Substring(0, 50) : item.buyer_mobile_no;
                            objPaidUser.OrderType = item.order_type == null ? "Not Available" : item.order_type.Length > 50 ? item.order_type.Substring(0, 50) : item.order_type;
                            objPaidUser.PaymentMethod = item.payment_method == null ? "Not Available" : item.payment_method.Length > 50 ? item.payment_method.Substring(0, 50) : item.payment_method;
                            objPaidUser.PaymentDate = item.payment_date;
                            objPaidUser.UtmId = item.utm_id == null ? "Not Available" : item.utm_id.Length > 50 ? item.utm_id.Substring(0, 50) : item.utm_id;

                            objPaidUser.ModifiedDate = System.DateTime.Now;

                            objPaidUserAction.UpdatePaidUser(objPaidUser);
                        }
                    }

                    return Request.CreateResponse(HttpStatusCode.OK, "Records Updated successfully");

                }
                else
                {
                    objErrorLogAction.SetErrorLog("UpdatePaidUsers", "Token is not valid", objData.ToString());
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                }


            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("UpdatePaidUsers" + message + objData.ToString());
                objErrorLogAction.SetErrorLog("UpdatePaidUsers", message, objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Records not Updated successfully");
            }

        }

        [HttpPost]
        [Route("api/SyncWPData/SyncEventUsers")]
        public HttpResponseMessage PostSyncEventUsers([FromBody] JObject objData, string Token)
        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            IList<EventUserModel> lstEventUserModel = new List<EventUserModel>();
            IList<EventUser> lstEventUser = new List<EventUser>();


            if (string.IsNullOrEmpty(Token))
            {
                objErrorLogAction.SetErrorLog("SyncEventUsers", "Token is not valid", objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
            }

            dynamic jsonData = objData;
            try
            {
                if (objData == null)
                {
                    string message = string.Format("No Data found");
                    objErrorLogAction.SetErrorLog("SyncEventUsers", message, "null");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
                else
                {

                    //lstRegisteredUsersModel = JsonConvert.DeserializeObject<List<RegisteredUsersModel>>(data);
                    string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                    if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                    {
                        JArray EventUserDetailsJson = jsonData.EventUsersModel;

                        foreach (var item in EventUserDetailsJson)
                        {
                            lstEventUserModel.Add(item.ToObject<EventUserModel>());
                        }
                        EventUser objEventUser = null;

                        foreach (EventUserModel item in lstEventUserModel.ToList())
                        {
                            objEventUser = new EventUser();


                            objEventUser.EventId = item.event_id;
                            objEventUser.ProductType = item.ProductType;
                            objEventUser.EventTitle = item.event_title == null ? "Not Available" : item.event_title.Length > 100 ? item.event_title.Substring(0, 100) : item.event_title;
                            objEventUser.EventURL = item.event_url == null ? "Not Available" : item.event_url.Length > 250 ? item.event_url.Substring(0, 250) : item.event_url;
                            objEventUser.EventType = item.event_type == null ? "Not Available" : item.event_type.Length > 250 ? item.event_type.Substring(0, 250) : item.event_type;
                            objEventUser.UserId = item.user_id;
                            objEventUser.Status = item.status == null ? "Not Available" : item.status.Length > 20 ? item.status.Substring(0, 20) : item.status;
                            objEventUser.CreatedDate = item.created_date;
                            objEventUser.EventTrakerId = item.EventTrakerId;
                            objEventUser.UTMId = item.utm_id;
                            objEventUser.UserType = item.user_type;

                            lstEventUser.Add(objEventUser);
                        }

                        // Save into database

                        EventUserAction objEventUserAction = new EventUserAction();
                        objEventUserAction.AddEventUserLst(lstEventUser);

                        return Request.CreateResponse(HttpStatusCode.OK, "Records Addedd Successfully");
                    }
                    else
                    {
                        objErrorLogAction.SetErrorLog("SyncEventUsers", "Token is not valid", objData.ToString());
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token is not valid");
                    }
                }


            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("SyncEventUsers" + message + objData.ToString());
                objErrorLogAction.SetErrorLog("SyncEventUsers", message, objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }



        }

        [HttpPost]
        [Route("api/SyncWPData/SyncUserCertificate")]
        public HttpResponseMessage PostSyncUserCertificate([FromBody] JObject objData, string Token)

        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            IList<UserCertificateModel> lstUserCertificateModel = new List<UserCertificateModel>();
            IList<UserCertificate> lstUserCertificate = new List<UserCertificate>();


            if (string.IsNullOrEmpty(Token))
            {
                objErrorLogAction.SetErrorLog("SyncUserCertificate", " Token is not valid", objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Token is not valid");
            }

            dynamic jsonData = objData;
            try
            {
                if (objData == null)
                {
                    string message = string.Format("No Data found");
                    objErrorLogAction.SetErrorLog("SyncUserCertificate", message, "null");
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
                }
                else
                {

                    //lstRegisteredUsersModel = JsonConvert.DeserializeObject<List<RegisteredUsersModel>>(data);
                    string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                    if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                    {
                        JArray UserCertificateDetailsJson = jsonData.UserCertificateModel;

                        foreach (var item in UserCertificateDetailsJson)
                        {
                            lstUserCertificateModel.Add(item.ToObject<UserCertificateModel>());
                        }
                        UserCertificate objEventUser = null;

                        foreach (UserCertificateModel item in lstUserCertificateModel.ToList())
                        {
                            objEventUser = new UserCertificate();

                            objEventUser.UserId = item.user_id;
                            objEventUser.ProductType = item.ProductType;
                            objEventUser.UserName = item.user_name == null ? "Not Available" : item.user_name.Length > 100 ? item.user_name.Substring(0, 100) : item.user_name;
                            objEventUser.Certificate = item.certificate == null ? "Not Available" : item.certificate.Length > 250 ? item.certificate.Substring(0, 250) : item.certificate;
                            objEventUser.UserEmail = item.user_email == null ? "Not Available" : item.user_email.Length > 100 ? item.user_email.Substring(0, 100) : item.user_email;
                            objEventUser.EventId = item.event_id;
                            objEventUser.Event = item.productEvent == null ? "Not Available" : item.productEvent.Length > 200 ? item.productEvent.Substring(0, 200) : item.productEvent;
                            if (item.status == "1")
                            {
                                objEventUser.CertificateSent = true;
                            }
                            else
                            {
                                objEventUser.CertificateSent = false;
                            }
                            //objEventUser.CertificateSent = item.status;
                            objEventUser.SentDate = item.datatime;
                            objEventUser.CreatedDate = DateTime.Now;
                            objEventUser.CertificateId = item.CertificateId;

                            lstUserCertificate.Add(objEventUser);
                        }

                        // Save into database

                        UserCertificateAction objUserCertificateAction = new UserCertificateAction();
                        objUserCertificateAction.AddUserCertificateLst(lstUserCertificate);

                        return Request.CreateResponse(HttpStatusCode.OK, "Records Addedd Successfully");
                    }
                    else
                    {
                        objErrorLogAction.SetErrorLog("SyncUserCertificate", "Token is not valid", objData.ToString());
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                    }
                }


            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("SyncUserCertificate" + message + objData.ToString());
                objErrorLogAction.SetErrorLog("SyncUserCertificate", message, objData.ToString());
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }



        }

    }
}
