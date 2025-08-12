
using Bitrix.Lib;
using LedxApp.Business;
using LedxApp.Data;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.Mvc;
namespace LedxApp.Controllers
{
    public class RndLeadAddController : Controller
    {
        // GET: CreateLead
       // public ActionResult AddLead()
       // {
       //     return View();
       // }


       // [HttpPost]
       // public ActionResult AddLead(string lead)
       // {


       //     //string baseurl = "https://b24-4denxr.bitrix24.in/rest/crm.lead.add.json?auth=06786a62005b1ef3005b178500000001282307eddddca5922c463ef57bf41396f31332&full=true&";




       //     // [Responsible],    
       //     //[Salutation],

       //     //[Source],
       //     //[External Source Name],
       //     //[External Source Information],
       //     //[Have you organized events before ? Please share details of the sa],
       //     //[organization],
       //     //[Internal Source Name
       //     //[Utm Id],
       //     //[User_id],


       //     //string accessToken = "fcbc6b62005b1ef3005b178500000001282307082b41bb015ec8eff88b48891e111c7d";
       //     string token = AccessToken.GetAccessToken();
       //     JObject obj = JObject.Parse(token);
       //     string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");

       //     ErrorLogAction objErrorLogAction = new ErrorLogAction();

       //     try
       //     {

       //         string baseurl = "https://b24-4denxr.bitrix24.in/rest/crm.lead.add.json";





       //         //List<Registered_Users> lstRegistered_Users = null;

       //         //Registered_UsersAction objRegistered_UsersAction = new Registered_UsersAction();
       //         //lstRegistered_Users = objRegistered_UsersAction.GetAllRegistered_UsersDataForAddinbitrix(5);

       //         //if (lstRegistered_Users.Count == 0)
       //         //{
       //         //    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");
       //         //    TempData["data"] = "NO record Found for add data in bitrix server";
       //         //    return View();
       //         //}
       //         //else
       //         //{
       //         //    foreach (Registered_Users item in lstRegistered_Users.ToList())
       //         //    {

       //         var data = new
       //         {
       //             fields = new
       //             {
       //                 TITLE = "Lead 30",                  //[Lead Name],
       //                                                     //CURRENCY_ID = "INR",
       //                 STATUS_ID = "NEW",                  //[Status],
       //                                                     //OPENED = "Y",
       //                                                     //OPPORTUNITY = "5000",
       //                                                     //ASSIGNED_BY_ID = 1,
       //                                                     //COMPANY_TITLE = "Test Company2",
       //                 NAME = "Ritu",                  //[First Name],
       //                 SECOND_NAME = "Ragwar1",               //[Middle Name],
       //                 LAST_NAME = "Ragwar",               //[Last Name],
       //                 DATA_CREATE = "07.02.2022 08:27:10 pm",  //[Created],
       //                 DATA_MODIFY = "24.02.2022 1:50:26 am",  //[Modified],
       //                                                         //UTM_SOURCE =item.utm_source,                //[UTM Source Web],
       //                                                         //UTM_MEDIUM = item.utm_medium,              //[UTM Medium Web],
       //                                                         //UTM_CAMPAIGN = item.utm_campaign,                    //[UTM Campaign Web],
       //                                                         //Mobile = item.mobile_no,                  //[Mobile],
       //                                                         //UF_CRM_1651141757 = item.utm_id,             // UTMId
       //                                                         //UF_CRM_1651141786 = item.registration_date,        //                    RegDate
       //                                                         //UF_CRM_1651141811 = item.registration_date
       //                                                         //                    RegDateTime

       //                 PHONE = new List<PHONE>() { new PHONE() { VALUE_TYPE = "WORK", TYPE_ID = "PHONE", VALUE = "994556765" } }.ToArray(),  //[Work Phone],
       //                 EMAIL = new List<EMAIL>() { new EMAIL() { VALUE_TYPE = "WORK", TYPE_ID = "EMAIL", VALUE = "abc@gmail.com" } }.ToArray()  //[Work E - mail]
       //             },
       //             @params = new
       //             {
       //                 REGISTER_SONET_EVENT = "Y"
       //             }
       //         };


       //         PostToAPI(baseurl, data, accessToken);

       //         //// update the record in Registered_Users table

       //         //Registered_Users objRegistered_Users = new Registered_Users();
       //         //objRegistered_Users = objRegistered_UsersAction.GetRegistered_UsersById(item.id);
       //         //objRegistered_Users.NeedtoBitrixUpdate = false;
       //         //objRegistered_UsersAction.UpdateRegistered_Users(objRegistered_Users);


       //         //}


       //         TempData["data"] = "Record(s) Added in bitrix server";
       //         //}
       //     }
       //     catch (Exception ex)
       //     {
       //         //objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);
       //         TempData["data"] = "Error: Record(s) not Added in bitrix server";
       //         return View();
       //     }

       //     return View();
       // }

       // public ActionResult UpdateLead()
       // {
       //     return View();
       // }


       // [HttpPost]
       // public ActionResult UpdateLead(string lead)
       // {

       //     ErrorLogAction objErrorLogAction = new ErrorLogAction();
       //     try
       //     {
       //         string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
       //         //string token = AccessToken.GetAccessToken();
       //         //JObject obj = JObject.Parse(token);
       //         //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");




       //         List<RegisteredUser> lstRegistered_Users = null;

       //         //RegisteredUsersAction objRegistered_UsersAction = new RegisteredUsersAction();
       //         //lstRegistered_Users = objRegistered_UsersAction.GetAllRegistered_UsersDataForUpdateinbitrix(1);

       //         //if (lstRegistered_Users.Count == 0 || lstRegistered_Users==null)
       //         //{
       //         //    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");
       //         //    TempData["data"] = "NO record Found for  updated data in bitrix server";
       //         //    return View();
       //         //}
       //         //else
       //         //{

       //         int ids = 10;
       //         //    foreach (Registered_Users item in lstRegistered_Users.ToList())
       //         //    {
       //         //ids = 32;
       //         // Test Url
       //         string baseurl = "https://b24-4denxr.bitrix24.in/rest/crm.lead.update.json?id=" + ids; //item.BitrixId
       //         var data = new
       //         {
       //             id = ids,                           // item.BitrixId
       //             fields = new
       //             {
       //                 TITLE = "Change by userid " + ids.ToString(),
       //                 // UF_CRM_1651141757 = item.user_id + ids,
       //             },
       //             @params = new
       //             {
       //                 REGISTER_SONET_EVENT = "Y"
       //             }
       //         };



       //         //                $params = [
       //         //    'order'	=> [
       //         //        'STAGE_ID'	=> 'ASC'
       //         //    ],
       //         //	'filter'    => [

       //         //        [
       //         //			'LOGIC' => 'OR',
       //         //			'UF_CRM_***1' => trim( $_GET['proposal']),
       //         //			'UF_CRM_***2' => trim( $_GET['proposal'])
       //         //        ]
       //         //	],
       //         //	'select'	=> [ 'COMPANY_ID', 'STAGE_ID', 'UF_CRM_***'1, 'UF_CRM_***'2, 'DATE_MODIFY' ]
       //         //];












       //         PostToAPI(baseurl, data, accessToken);

       //         ////// update the record in Registered_Users table

       //         //Registered_Users objRegistered_Users = new Registered_Users();
       //         //objRegistered_Users = objRegistered_UsersAction.GetRegistered_UsersById(item.id);
       //         //objRegistered_Users.NeedtoBitrixUpdate = false;
       //         //objRegistered_UsersAction.UpdateRegistered_Users(objRegistered_Users);

       //         ids = ids + 2;
       //         // }


       //         TempData["data"] = "Record(s) updated in bitrix server";
       //         //}
       //     }
       //     catch (Exception ex)
       //     {
       //         objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);
       //         TempData["data"] = "Error: Record(s) not updated in bitrix server";
       //         throw;
       //     }
       //     return View();

       // }

       // private void PostToAPI(string url, object data, string token)

       // {
       //     {
       //         string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);

       //         var http = (HttpWebRequest)WebRequest.Create(new Uri(url));
       //         http.Accept = "application/json; charset=utf-8";
       //         http.ContentType = "application/json; charset=utf-8";
       //         http.Method = "POST";
       //         http.Headers.Add("Authorization", "Bearer " + token);

       //         UTF8Encoding encoding = new UTF8Encoding();
       //         Byte[] bytes = encoding.GetBytes(json);

       //         Stream newStream = http.GetRequestStream();
       //         newStream.Write(bytes, 0, bytes.Length);
       //         newStream.Close();

       //         var response = http.GetResponse();

       //         WebHeaderCollection header = response.Headers;


       //         Stream dataStream = response.GetResponseStream();
       //         StreamReader reader = new StreamReader(dataStream);
       //         string strResponse = reader.ReadToEnd();


       //         JObject obj = JObject.Parse(strResponse);
       //         int leadid = (Int32)obj["result"];



       //     }


       // }

       // private void PostToAPIwithouttokae(string url, object data)

       // {
       //     {
       //         string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);

       //         var http = (HttpWebRequest)WebRequest.Create(new Uri(url));
       //         http.Accept = "application/json; charset=utf-8";
       //         http.ContentType = "application/json; charset=utf-8";
       //         http.Method = "POST";
       //         // http.Headers.Add("Authorization", "Bearer " + token);

       //         UTF8Encoding encoding = new UTF8Encoding();
       //         Byte[] bytes = encoding.GetBytes(json);

       //         Stream newStream = http.GetRequestStream();
       //         newStream.Write(bytes, 0, bytes.Length);
       //         newStream.Close();

       //         var response = http.GetResponse();

       //         WebHeaderCollection header = response.Headers;


       //         Stream dataStream = response.GetResponseStream();
       //         StreamReader reader = new StreamReader(dataStream);
       //         string strResponse = reader.ReadToEnd();


       //         JObject obj = JObject.Parse(strResponse);
       //         int leadid = (Int32)obj["result"];



       //     }


       // }

       // // GET: CreateLead
       // public ActionResult AddContact()
       // {
       //     return View();
       // }


       // [HttpPost]
       // public ActionResult AddContact(string lead)
       // {

       //     ErrorLogAction objErrorLogAction = new ErrorLogAction();

       //     try
       //     {
       //         // webhook
       //         string baseurl = "https://b24-4denxr.bitrix24.in/rest/1/wpk7us5swdnn81b3/crm.contact.add.json";

       //         //string baseurl = "https://b24-4denxr.bitrix24.in/rest/crm.lead.add.json";



       //         var data = new
       //         {
       //             fields = new
       //             {
       //                 NAME = "John 7",
       //                 SECOND_NAME = "Lancelot 7",
       //                 LAST_NAME = "Doe",
       //                 OPENED = "Y",
       //                 ASSIGNED_BY_ID = 1,
       //                 TYPE_ID = "CLIENTS",
       //                 SOURCE_ID = "SELF",
                      
       //                 //,
       //                 //PHONE = new List<PHONE>() { new PHONE() { VALUE_TYPE = "WORK", TYPE_ID = "PHONE", VALUE = "123456789" } }.ToArray(),  //[Work Phone],
       //                 //EMAIL = new List<EMAIL>() { new EMAIL() { VALUE_TYPE = "WORK", TYPE_ID = "EMAIL", VALUE = "abc125@gmail.com" } }.ToArray()  //[Work E - mail]

       //             },
       //             @params = new
       //             {
       //                 REGISTER_SONET_EVENT = "Y"
       //             }
       //         };


       //         PostToAPIwithouttokae(baseurl, data);


       //         TempData["data"] = "Record(s) Added in bitrix server";

       //     }
       //     catch (Exception ex)
       //     {
       //         objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);
       //         TempData["data"] = "Error: Record(s) not Added in bitrix server";
       //         return View();
       //     }

       //     return View();
       // }

       // public class PHONE
       // {
       //     public int Id { get; set; }
       //     public string VALUE_TYPE { get; set; }
       //     public string TYPE_ID { get; set; }
       //     public string VALUE { get; set; }
       // }

       // public class EMAIL
       // {
       //     public int Id { get; set; }
       //     public string VALUE_TYPE { get; set; }
       //     public string TYPE_ID { get; set; }
       //     public string VALUE { get; set; }


       // }



       // // GET: CreateLead
       // public ActionResult UpdateContact()
       // {
       //     return View();
       // }


       // [HttpPost]
       // public ActionResult UpdateContact(string lead)
       // {


       //     ErrorLogAction objErrorLogAction = new ErrorLogAction();
       //     try
       //     {
       //         // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
       //         //string token = AccessToken.GetAccessToken();
       //         //JObject obj = JObject.Parse(token);
       //         //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");




       //         List<RegisteredUser> lstRegisteredUser = null;

       //         RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
       //         lstRegisteredUser = objRegisteredUserAction.GetAllRegistered_UsersDataForUpdateinContact(1);

       //         if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
       //         {
       //             objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");
       //             TempData["data"] = "NO record Found for  updated data in bitrix server";
       //             return View();
       //         }
       //         else
       //         {

       //             int ids = 4;
       //             foreach (RegisteredUser item in lstRegisteredUser.ToList())
       //             {
       //                 ids = 32;
       //                 // Test Url
       //                 string baseurl = "https://b24-4denxr.bitrix24.in/rest/1/ehh2o7v7d2t71b63/crm.contact.update.json?id=" + item.BitrixId;
       //                 var data = new
       //                 {
       //                     id = item.BitrixId,                           // item.BitrixId
       //                     fields = new
       //                     {
       //                         UF_CRM_1651741491 = 14782,    //user id
       //                         UF_CRM_1651741506 = "Female" // Gender
       //                     },
       //                     @params = new
       //                     {
       //                         REGISTER_SONET_EVENT = "Y"
       //                     }
       //                 };

       //                 PostToAPIwithouttokae(baseurl, data);
       //                 //PostToAPI(baseurl, data, accessToken);

       //                 //// update the record in Registered_Users table

       //                 RegisteredUser objRegisteredUser = new RegisteredUser();
       //                 objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
       //                 //objRegisteredUser.NeedtoBitrixUpdate = false;
       //                 objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);


       //             }


       //             TempData["data"] = "Record(s) updated in bitrix server";
       //         }
       //     }
       //     catch (Exception ex)
       //     {
       //         objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);
       //         TempData["data"] = "Error: Record(s) not updated in bitrix server";
       //         throw;
       //     }
       //     return View();







       // }

       // // GET: CreateLead
       // public ActionResult GetContact()
       // {
       //     return View();
       // }


       // [HttpPost]
       // public ActionResult GetContact(string customer)
       // {


       //     //int abc = checkdataexitsinbitrix1();
       //     //ErrorLogAction objErrorLogAction = new ErrorLogAction();

       //     //try
       //     //{
       //     //    // webhook
       //     //    string baseurl = "https://b24-4denxr.bitrix24.in/rest/1/knf5ncyz77deakge/crm.contact.get.json?EMAIL[60][VALUE]=";





       //     //    var data = new
       //     //    {
       //     //        fields = new
       //     //        {
       //     //            NAME = "John 12",
       //     //            SECOND_NAME = "Lancelot 24",
       //     //            LAST_NAME = "Doe",
       //     //            OPENED = "Y",
       //     //            ASSIGNED_BY_ID = 12,
       //     //            TYPE_ID = "CLIENT",
       //     //            SOURCE_ID = "SELF",
       //     //            LEAD_ID = 12
       //     //            //,
       //     //            //PHONE = new List<PHONE>() { new PHONE() { VALUE_TYPE = "WORK", TYPE_ID = "PHONE", VALUE = "123456789" } }.ToArray(),  //[Work Phone],
       //     //            //EMAIL = new List<EMAIL>() { new EMAIL() { VALUE_TYPE = "WORK", TYPE_ID = "EMAIL", VALUE = "abc125@gmail.com" } }.ToArray()  //[Work E - mail]

       //     //        },
       //     //        @params = new
       //     //        {
       //     //            REGISTER_SONET_EVENT = "Y"
       //     //        }
       //     //    };


       //     //    PostToAPIwithouttokae(baseurl, data);


       //     //    TempData["data"] = "Record(s) Added in bitrix server";

       //     //}
       //     //catch (Exception ex)
       //     //{
       //     //    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);
       //     //    TempData["data"] = "Error: Record(s) not Added in bitrix server";
       //     //    return View();
       //     //}

       //     return View();
       // }


       // //public int checkdataexitsinbitrix1()
       // //{
       // //    string Baseurl = "https://b24-4denxr.bitrix24.in/rest/1/w26esmqv7vqeo4d9/crm.contact.list.json";
            
       // //    PostToAPIwithouttokae(Baseurl,data);

       // //    return 0;
       // //}

       //public int checkdataexitsinbitrix()
       // {
       //     string Baseurl = "https://b24-4denxr.bitrix24.in/rest/1/w26esmqv7vqeo4d9/crm.contact.list.json";

       // int bitrixid = 0;
       //     List<BitrixLead> lstBitrixLead = new List<BitrixLead>();
       //     using (var client = new HttpClient())
       //     {

       //         client.BaseAddress = new Uri(Baseurl);
       //         client.DefaultRequestHeaders.Clear();
       //         //Define request data format
       //         client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

       //         HttpResponseMessage Res = client.GetAsync(Baseurl).Result;

       //         if (Res.IsSuccessStatusCode)
       //         {

       //             var Res2 = client.GetStringAsync(Baseurl).Result;

       //             dynamic jsonData = JObject.Parse(Res2);


       //             JArray BitrixLeadDetailsJson = jsonData.result;

       //             foreach (var item in BitrixLeadDetailsJson)
       //             {
       //                 lstBitrixLead.Add(item.ToObject<BitrixLead>());
       //             }

       //             foreach (BitrixLead item in lstBitrixLead.ToList())
       //             {
       //                 bitrixid = item.ID;

       //             }

                    
       //         }

       //         return bitrixid;

       //     }


       // }



       // public ActionResult ListLead()
       // {
       //     return View();
       // }


       // [HttpPost]
       // public ActionResult ListLead(string lead)
       // {


           

       //     try
       //     {

       //         string baseURL = new AppSettingsReader().GetValue("CRMListLead", typeof(System.String)).ToString();
       //         baseURL += "?";

       //         // string DATE_MODIFY1 = ">DATE_MODIFY=" ;

       //         //string[,] Tablero = new string[3, 3] {{"a","b","c"},
       //         //                      {"d","e","f"},
       //         //                      {"g","h","i"} };

       //         //string[,] Tablero1 = new string[1, 2] {{"a", "b" } };

       //         //string[,] select = new string[1, 5] { { "a", "b", "c", "d", "e" } } ;

       //         //string[,,,,] select = new string["ID", "TITLE", "STATUS_ID", "OPPORTUNITY", "CURRENCY_ID"];

       //         var data = new
       //         {
       //             filter = new
       //             {
       //                 // DATE_MODIFY = "2022-04-11",
       //                // DATE_MODIFY = "2022-05-22",
       //                // DATE_MODIFY1 = "2022-04-11",
       //                 SOURCE_ID = "WEB",
       //                 EMAIL = "veer05112000@gmail.com"
       //             }
       //             ,
       //             select = new string[1, 5] { {  "TITLE", "SOURCE_ID", "NAME", "BIRTHDATE", "ID", } }
       //             //select = new string[1, 1] { { "UF_ *", } }
                     
       //              //UF_ *

       //             //select [] = new

       //             //[ "ID", "TITLE", "STATUS_ID", "OPPORTUNITY", "CURRENCY_ID" ]


       //             //@params = new
       //             //{
       //             //    REGISTER_SONET_EVENT = "Y"
       //             //}
       //         };


       //         GetlistToAPI(baseURL, data);

            
       //         TempData["data"] = "Record(s) Added in bitrix server";
          
       //     }
       //     catch (Exception ex)
       //     {
          
       //         TempData["data"] = "Error: Record(s) not Added in bitrix server";
       //         return View();
       //     }

       //     return View();
       // }



       // public string GetLeadByEmail(string email)
       // {


       //     string baseURL = new AppSettingsReader().GetValue("CRMListLead", typeof(System.String)).ToString();


       //     baseURL += "?filter[EMAIL]=" + email;

       //     int bitrixid = 0;
       //     string records = string.Empty;
       //     //List<BitrixLead> lstBitrixLead = new List<BitrixLead>();
       //     using (var client = new HttpClient())
       //     {
       //         client.BaseAddress = new Uri(baseURL);
       //         client.DefaultRequestHeaders.Clear();
       //         //Define request data format
       //         client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

       //         HttpResponseMessage Res = client.GetAsync(baseURL).Result;

       //         if (Res.IsSuccessStatusCode)
       //         {
       //             var Res2 = client.GetStringAsync(baseURL).Result;

       //             JObject obj = JObject.Parse(Res2);
       //             //bitrixid = (int)obj.SelectToken("result[0].ID");

       //             bitrixid = (Int32)obj["total"];

       //             if (bitrixid == 0)
       //             {
       //                 records = bitrixid + "," + "0";
       //             }
       //             else if (bitrixid == 1)
       //             {
       //                 int bitrixleadid = (int)obj.SelectToken("result[0].ID");
       //                 records = bitrixid + "," + bitrixleadid;
       //             }
       //             else if (bitrixid > 1)
       //             {

       //                 records = bitrixid + "," + "0";
       //             }

       //         }

       //     }

       //     return records;
       // }

       // private int GetlistToAPI(string url, object data)
       // {
       //     int bitrixId = 0;
       //     try
       //     {
       //         string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);

       //         var http = (HttpWebRequest)WebRequest.Create(new Uri(url));
       //         http.Accept = "application/json; charset=utf-8";
       //         http.ContentType = "application/json; charset=utf-8";
       //         http.Method = "post";
       //         // http.Headers.Add("Authorization", "Bearer " + token);

       //         UTF8Encoding encoding = new UTF8Encoding();
       //         Byte[] bytes = encoding.GetBytes(json);

       //         Stream newStream = http.GetRequestStream();
       //         newStream.Write(bytes, 0, bytes.Length);
       //         newStream.Close();

       //         var response = http.GetResponse();

       //         WebHeaderCollection header = response.Headers;

       //         Stream dataStream = response.GetResponseStream();
       //         StreamReader reader = new StreamReader(dataStream);
       //         string strResponse = reader.ReadToEnd();

       //         JObject obj = JObject.Parse(strResponse);
       //         bitrixId = (Int32)obj["result"];
       //         //result = "Success";
       //     }
       //     catch (Exception ex)
       //     {
       //         string errormessage = ex.Message;
       //         throw;
       //     }

       //     return bitrixId;
       // }


       // public ActionResult Addevent()
       // {
       //     return View();
       // }
       // [HttpPost]
       // public ActionResult Addevent(string lead)
       // {

       //     AddeventinLeadData();
       //     return View();
       // }
        
       // private string AddeventinLeadData()
       // {

       //     string message = string.Empty;
       //     ErrorLogAction objErrorLogAction = new ErrorLogAction();
       //     try
       //     {
       //         // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
       //         //string token = AccessToken.GetAccessToken();
       //         //JObject obj = JObject.Parse(token);
       //         //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


       //         List<EventUser> lstEventUser = null;

       //         EventUserAction objEventUserAction = new EventUserAction();
                
       //         lstEventUser = objEventUserAction.GetAllEventDataForUpdateEventInBitrixServer(1);

       //         if (lstEventUser.Count == 0 || lstEventUser == null)
       //         {
       //             objErrorLogAction.SetErrorLog("Addevent", "Error: ", "NO record Found");

       //             return "Error";
       //         }
       //         else
       //         {

       //             foreach (EventUser item in lstEventUser.ToList())
       //             {

       //                 if (item.UserId != null || item.UserId!=0)
       //                 {
       //                     //// get the bitrixleadid id from data RegisteredUser table

       //                     RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
       //                     RegisteredUser objRegisteredUserNew = new RegisteredUser();
       //                     int bitrixleadid = objRegisteredUserAction.GetbitrixLeadByUserId((int)item.UserId);

                          
       //                     // if id found then insert or update record else move to next 


       //                     if (bitrixleadid > 0 )
       //                     {
       //                         // update records in bitrix server
       //                         // get data from bitrix server and update that record with , seprated value

       //                         //eventrecords

       //                         LeadMethods objLeadMethods = new LeadMethods();

       //                         string bitrixeventrecords = objLeadMethods.GetLeadBybitrixleadidid(bitrixleadid);

       //                         var results = bitrixeventrecords.Split('|');

       //                         int totalcount = int.Parse(results[0]);
       //                         string eventids = results[1];

       //                         // 
       //                         if (totalcount ==1)
       //                         {
                                   
                                    
       //                             string finaleventids = eventids;
                                    
       //                             // update the record in bitrix server
       //                             //if (objLeadMethods.UpdateEventinLead(bitrixleadid, finaleventids) == "Success")

       //                             //{
       //                             //    EventUser objEventUser = new EventUser();
       //                             //    objEventUser = objEventUserAction.GetEventById(item.Id);
       //                             //    objEventUser.BitrixId = bitrixleadid;
       //                             //     objEventUserAction.UpdateEventUser(objEventUser);
       //                             //    message = "Success";
       //                             //}

       //                         }


       //                     }
                            
       //                 }
                        

       //             }
       //         }
       //     }
       //     catch (Exception ex)
       //     {
       //         objErrorLogAction.SetErrorLog("AddLead", "Error: ", ex.Message);

       //         return "Error";
       //     }

       //     return message;

       // }

        //public void AddInboundData()
        //{
        //    string filePath = "";
        //    string path = "";

        //    //string filePath = Server.MapPath("~/TataInboundFiles/Inbound.csv");
        //    //string path = Server.MapPath("~/TataFiles/");

        //    filePath = System.Web.HttpContext.Current.Server.MapPath("~/TataInboundFiles/Inbound.csv");
        //    path = System.Web.HttpContext.Current.Server.MapPath("~/SignatureImages/");

        //    if (!Directory.Exists(path))
        //    {
        //        Directory.CreateDirectory(path);
        //    }

        //    if (System.IO.File.Exists(filePath))
        //    {

        //        //string csvData = System.IO.File.ReadAllText(filePath);

        //        List<TataInboundModel> FileData = System.IO.File.ReadAllLines(filePath)
        //                                       .Skip(1)
        //                                       .Select(v => TataCSV.FromInboundCSV(v))
        //                                       .ToList();

        //        IList<TataInbound> lstTataInbound = new List<TataInbound>();
        //        TataInbound objTataInbound = null;

        //        foreach (TataInboundModel objTataInboundModel in FileData)
        //        {
        //            objTataInbound = new TataInbound();

        //            objTataInbound.Status = objTataInboundModel.Status;
        //            //objTataInbound.CallDateTime = objTataInboundModel.CallDateTime != null ? Convert.ToDateTime(objTataInboundModel.CallDateTime): null ;
        //            objTataInbound.ClientNo = objTataInboundModel.ClientNo;
        //            objTataInbound.MyNo = objTataInboundModel.MyNo;
        //            objTataInbound.AutoAttended = objTataInboundModel.AutoAttended;
        //            objTataInbound.Department = objTataInboundModel.Department;
        //            objTataInbound.AnsweredByAgent = objTataInboundModel.AnsweredByAgent;
        //            objTataInbound.NoAnsweredByAgent = objTataInboundModel.NoAnsweredByAgent;
        //            objTataInbound.CallDuration = objTataInboundModel.CallDuration;
        //            objTataInbound.InboundDuration = objTataInboundModel.InboundDuration;
        //            objTataInbound.OutboundDuration = objTataInboundModel.OutboundDuration;
        //            objTataInbound.HangupCause = objTataInboundModel.HangupCause;
        //            objTataInbound.Notes = objTataInboundModel.Notes;
        //            objTataInbound.Recording = objTataInboundModel.Recording;
        //            objTataInbound.Circle = objTataInboundModel.Circle;
        //            objTataInbound.Operator = objTataInboundModel.Operator;
        //            objTataInbound.ReasonKey = objTataInboundModel.ReasonKey;

        //            lstTataInbound.Add(objTataInbound);
        //        }

        //        TataInboundAction objTataInboundAction = new TataInboundAction();

        //        objTataInboundAction.AddTataInboundLst(lstTataInbound);

        //        System.IO.File.Move(filePath, path);

        //    }
        //}

    }
}