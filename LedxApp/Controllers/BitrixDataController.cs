using Bitrix.Lib;
using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class BitrixDataController : Controller
    {
        // GET: CreateLead


        // For bitli link

        //public ActionResult Entry(string entryData)
        //{

        //    UTMAction uTMAction = new UTMAction();
        //    UTMMaster objUTMMaster = new UTMMaster();

        //    objUTMMaster = uTMAction.GetUTMMasterByUtmid(entryData);
        //    // set defualt url to redirect 
        //    string url = String.Empty;

        //    if ( objUTMMaster != null)
        //    {
        //        url = objUTMMaster.UTMLink.ToString();
        //    }

        //    return Redirect(url);
         
        //}
      

        public ActionResult UpdateContact()
        {
            return View();
        }
        [HttpPost]
        public ActionResult UpdateContact(string lead)
        {

            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            //try
            //{

            //    string Updateresult = UpdateBitrixContact();
            //    if (Updateresult != "Success")
            //    {
            //        objErrorLogAction.SetErrorLog("UpdateContact", Updateresult, "");
            //        TempData["data"] = "Error: Record(s) not updated in bitrix server";
            //        return View();

            //    }
            //    else
            //    {

            //        TempData["data"] = "Record(s) updated in bitrix server";
            //    }

            //}
            //catch (Exception ex)
            //{
            //    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);
            //    TempData["data"] = "Error: Record(s) not updated in bitrix server";
            //    throw;
            //}
            return View();

        }

        private void PostToAPI(string url, object data, string token)

        {
            {
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);

                var http = (HttpWebRequest)WebRequest.Create(new Uri(url));
                http.Accept = "application/json; charset=utf-8";
                http.ContentType = "application/json; charset=utf-8";
                http.Method = "POST";
                http.Headers.Add("Authorization", "Bearer " + token);

                UTF8Encoding encoding = new UTF8Encoding();
                Byte[] bytes = encoding.GetBytes(json);

                Stream newStream = http.GetRequestStream();
                newStream.Write(bytes, 0, bytes.Length);
                newStream.Close();

                var response = http.GetResponse();

                WebHeaderCollection header = response.Headers;


                Stream dataStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                string strResponse = reader.ReadToEnd();


                JObject obj = JObject.Parse(strResponse);
                int leadid = (Int32)obj["result"];


            }


        }

        private void PostToAPIwithouttokae(string url, object data)

        {
            {
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);

                var http = (HttpWebRequest)WebRequest.Create(new Uri(url));
                http.Accept = "application/json; charset=utf-8";
                http.ContentType = "application/json; charset=utf-8";
                http.Method = "POST";
                // http.Headers.Add("Authorization", "Bearer " + token);

                UTF8Encoding encoding = new UTF8Encoding();
                Byte[] bytes = encoding.GetBytes(json);

                Stream newStream = http.GetRequestStream();
                newStream.Write(bytes, 0, bytes.Length);
                newStream.Close();

                var response = http.GetResponse();

                WebHeaderCollection header = response.Headers;


                Stream dataStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                string strResponse = reader.ReadToEnd();


                JObject obj = JObject.Parse(strResponse);
                int leadid = (Int32)obj["result"];

            }

        }

        public ActionResult UpdateContact1234()
        {
            ContactMethods objContactMethods = new ContactMethods();

            objContactMethods.UpdateIndividualContact(708, "ContactType", "Male");

            return View();
        }

        public ActionResult UpdateContact123()
        {
            //string result;
            try
            {
                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();

                // Check bitrixid to get list
                lstRegisteredUser = objRegisteredUserAction.GetAllRegistered_UsersDataForUpdateinContact(50);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    TempData["data"] = "NO record Found";
                    return View();
                }
                else
                {
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {
                        ContactMethods objContactMethods = new ContactMethods();

                        objContactMethods.UpdateIndividualContact(2, "ContactType", "");

                        // update the record in Registered_Users table

                        //RegisteredUser objRegisteredUser = new RegisteredUser();
                        //objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                        //objRegisteredUser.BitrixUpdate = false;
                        //objRegisteredUser.Status_Check = "Update in bitrix server";
                        //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                    }

                    TempData["data"] = "Record(s) updated in bitrix server";
                }
            }
            catch (Exception ex)
            {
                //objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);
                TempData["data"] = "Error: Record(s) not updated in bitrix server";
                throw;
            }
            return View();
        }

        // GET: CreateLead
        public ActionResult AddContact()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddContact(string lead)
        {

            ErrorLogAction objErrorLogAction = new ErrorLogAction();

            //try
            //{
            //    string Token = "ApiConntoken";
            //    if (string.IsNullOrEmpty(Token))
            //    {
            //        objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", "Token is not valid", "");
            //        TempData["data"] = "Token is not valid";
            //        return View();
            //    }
            //    string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

            //    if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
            //    {
            //        string Addresult = AddbitrixContactData();
            //        if (Addresult != "Success")
            //        {
            //            objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", Addresult, "");
            //            TempData["data"] = "Record(s) not added in bitrix server";
            //            return View();

            //        }
            //    }

            //    else
            //    {
            //        objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", "Token is not valid", "");
            //        TempData["data"] = "Token is not valid";
            //        return View();
            //    }

            //    TempData["data"] = "Record(s) Added in bitrix server";
            //}
            //catch (Exception ex)
            //{
            //    string message = ex.Message.ToString();

            //    objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", message, "");
            //    TempData["data"] = "Record(s) not added in bitrix server";
            //    return View();
            //}

            return View();

        }

        private string AddbitrixContactData()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");

                int isdataexits = 0;
                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllRegistered_UsersDataForAddinContact(10);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {

                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {


                        ContactMethods objContactMethods = new ContactMethods();

                        //if (isdataexits != 0)
                        if (objContactMethods.GetContactByEmail(item.UserEmail) != 0)
                        {
                            // update the user id
                            //// update the record in Registered_Users table
                            /// send RegisteredUser object for update the userid field in bitrix server


                            //if (objContactMethods.UpdateUserId((int)item.BitrixId, item.UserId.ToString()) != "Success")
                            if (objContactMethods.UpdateContact(item) != "Success")

                            {

                                message = "Error";

                                //// update the record in Registered_Users table
                                RegisteredUser objRegisteredUser = new RegisteredUser();
                                objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUser.BitrixAdd = false;
                                objRegisteredUser.Status_Check = "Error whole update record in bitrix server";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                            }
                            else
                            {
                                //// update the record in Registered_Users table

                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.BitrixAdd = false;
                                objRegisteredUserNew.Status_Check = "Record Update in bitrix server while add";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                message = "Success";
                            }
                        }
                        else if (isdataexits == 0)
                        {

                            // webhook live
                            //string baseurl = "https://ledx-law.bitrix24.in/rest/136/9vzpi8g3tf024jys/crm.contact.add.json";


                            int insertedBitrix = objContactMethods.AddBitrixContact(item);

                            if (insertedBitrix != 0)
                            {
                                ///(/ update the record in Registered_Users table
                                message = "Success";
                                RegisteredUser objRegisteredUser = new RegisteredUser();
                                objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUser.BitrixId = insertedBitrix;
                                objRegisteredUser.BitrixAdd = false;
                                objRegisteredUser.Status_Check = "Add in bitrix server";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                            }
                            else
                            {
                                message = "Error";
                                RegisteredUser objRegisteredUser = new RegisteredUser();
                                objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUser.BitrixId = insertedBitrix;
                                objRegisteredUser.BitrixAdd = false;
                                objRegisteredUser.Status_Check = "Error while add in bitrix server";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);

                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }
             
        public string UpdateBitrixContact()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllRegistered_UsersDataForUpdateinContact(250);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("SyncUpdateRegisteredUsersToBitrix", "Error: ", "No record Found");

                    return "Error";
                }
                else
                {

                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {


                        if (item.BitrixContactId == null || item.BitrixContactId == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixUpdate = false;
                           // objRegisteredUserNew.BitrixContactStatus = "Bitrixcontactid is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {



                            ContactMethods objContactMethods = new ContactMethods();

                            //if (isdataexits != 0)
                            //if (objContactMethods.GetContactByEmail(item.UserEmail) != 0)
                            //{
                                // update the user id
                                //// update the record in Registered_Users table
                                /// send RegisteredUser object for update the userid field in bitrix server


                                //if (objContactMethods.UpdateUserId((int)item.BitrixId, item.UserId.ToString()) != "Success")
                                if (objContactMethods.UpdateContact(item) != "Success")

                                {

                                    message = "Error";

                                    //// update the record in Registered_Users table
                                    RegisteredUser objRegisteredUser = new RegisteredUser();
                                    objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUser.BitrixUpdate = false;
                                    //objRegisteredUser.BitrixContactStatus = "Error while update contact in bitrix server";
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                                }
                                else
                                {
                                    //// update the record in Registered_Users table

                                    //RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    //objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //objRegisteredUserNew.BitrixUpdate = false;
                                    //objRegisteredUserNew.BitrixContactStatus = "Contact Update in bitrix server while Update";
                                    //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                    //message = "Success";


                                UtilMethods.WriteLogs(item.Id.ToString());

                                message = "Success";
                            }
                            }

                        }
                    }
                //}
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateContact", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }



        //public string AddLeadFinal()
        //{
        //    string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();


        //    string message = string.Empty;
        //    //ErrorLogAction objErrorLogAction = new ErrorLogAction();
        //    try
        //    {
        //        // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
        //        //string token = AccessToken.GetAccessToken();
        //        //JObject obj = JObject.Parse(token);
        //        //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


        //        List<RegisteredUser> lstRegisteredUser = null;

        //        RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
        //        lstRegisteredUser = objRegisteredUserAction.GetAllRegisteredUsersDataForAddinLead(10);

        //        if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
        //        {
        //            //objErrorLogAction.SetErrorLog("AddLead", "Error: ", "NO record Found");

        //            return "Count 0";
        //        }
        //        else
        //        {

        //            foreach (RegisteredUser item in lstRegisteredUser.ToList())
        //            {

        //                if (item.UserEmail == null || string.IsNullOrEmpty(item.UserEmail))
        //                {
        //                    //// update the record in Registered_Users table

        //                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
        //                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
        //                    objRegisteredUserNew.BitrixLeadAdd = false;
        //                    objRegisteredUserNew.Status_Check = "Email is null or 0 ";
        //                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

        //                    message = "Success";
        //                }

        //                else
        //                {


        //                    LeadMethods objLeadMethods = new LeadMethods();

        //                    //if (isdataexits != 0)
        //                    //if (objLeadMethods.GetLeadByUserid((int)item.UserId) != 0)

        //                    //if (objLeadMethods.GetLeadByEmail(item.UserEmail) != 0)

        //                    string bitrixrecords = objLeadMethods.GetLeadByEmail(item.UserEmail);

        //                    var results = bitrixrecords.Split(',');

        //                    int totalcount = int.Parse(results[0]);
        //                    int bitrixServerleadid = int.Parse(results[1]);

        //                    // 
        //                    if (totalcount > 1 && bitrixServerleadid == 0)
        //                    {

        //                        //// update the record in Registered_Users table

        //                        RegisteredUser objRegisteredUserNew = new RegisteredUser();
        //                        objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
        //                        objRegisteredUserNew.BitrixLeadAdd = false;
        //                        objRegisteredUserNew.Status_Check = "More then one records  exits in  bitrix lead ";
        //                        objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

        //                        message = "Success";


        //                    }

        //                    if (totalcount == 1 && bitrixServerleadid > 0)
        //                    {
        //                        // update the user id
        //                        //// update the record in Registered_Users table
        //                        /// send RegisteredUser object for update the userid field in bitrix server

        //                        if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
        //                        {
        //                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
        //                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
        //                            objRegisteredUserNew.BitrixLeadId = bitrixServerleadid;
        //                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

        //                            message = "Success";

        //                        }
        //                        else if (item.BitrixLeadId != null && item.BitrixLeadId > 0)

        //                        {

        //                            if (objLeadMethods.UpdateLeadwhileAdd(item) != "Success")

        //                            {

        //                                message = "Error";

        //                                //// update the record in Registered_Users table
        //                                RegisteredUser objRegisteredUser = new RegisteredUser();
        //                                objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
        //                                objRegisteredUser.BitrixAdd = false;
        //                                objRegisteredUser.Status_Check = "Error whole update record in bitrix lead";
        //                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
        //                            }
        //                            else
        //                            {
        //                                //// update the record in Registered_Users table

        //                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
        //                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
        //                                objRegisteredUserNew.BitrixLeadAdd = false;
        //                                objRegisteredUserNew.Status_Check = "Record Already exits in  bitrix lead ";
        //                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

        //                                message = "Success";
        //                            }

        //                        }



        //                    }
        //                    else if (totalcount == 0 && bitrixServerleadid == 0)  // total count 0 and bitrixid 0 then insert 
        //                    {


        //                        int insertedBitrixLead = objLeadMethods.AddLead(item);

        //                        if (insertedBitrixLead > 0)
        //                        {
        //                            ///(/ update the record in Registered_Users table
        //                            message = "Success";
        //                            RegisteredUser objRegisteredUser = new RegisteredUser();
        //                            objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
        //                            objRegisteredUser.BitrixLeadId = insertedBitrixLead;
        //                            objRegisteredUser.BitrixLeadAdd = false;
        //                            objRegisteredUser.Status_Check = "Add lead in bitrix server";
        //                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
        //                        }
        //                        else
        //                        {
        //                            message = "Error";
        //                            RegisteredUser objRegisteredUser = new RegisteredUser();
        //                            objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
        //                            objRegisteredUser.BitrixLeadId = insertedBitrixLead;
        //                            objRegisteredUser.BitrixLeadAdd = false;
        //                            objRegisteredUser.Status_Check = "Error while add Lead in bitrix server";
        //                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);

        //                        }
        //                    }
        //                }

        //            }
        //        }
        //    }
        //    catch
        //    {
        //        // objErrorLogAction.SetErrorLog("AddLead", "Error: ", ex.Message);

        //        //return "Error";
        //        throw;
        //    }

        //    return message;

        //}

        public ActionResult AddLead()

        {

            AddFaceBookLead();
           return View();
        }


        public string AddLead8August()
        {
            string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();


            string message = string.Empty;
            //ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllRegisteredUsersDataForAddinLead(10);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    //objErrorLogAction.SetErrorLog("AddLead", "Error: ", "NO record Found");

                    return "Count 0";
                }
                else
                {

                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.UserEmail == null || string.IsNullOrEmpty(item.UserEmail))
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadAdd = false;
                            objRegisteredUserNew.Status_Check = "Email is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {


                            LeadMethods objLeadMethods = new LeadMethods();

                            //if (isdataexits != 0)
                            //if (objLeadMethods.GetLeadByUserid((int)item.UserId) != 0)

                            //if (objLeadMethods.GetLeadByEmail(item.UserEmail) != 0)

                            string bitrixrecords = objLeadMethods.GetLeadByEmail(item.UserEmail);

                            var results = bitrixrecords.Split(',');

                            int totalcount = int.Parse(results[0]);
                            int bitrixServerleadid = int.Parse(results[1]);

                            // 
                            if (totalcount > 1 && bitrixServerleadid == 0)
                            {

                                //// update the record in Registered_Users table

                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.BitrixLeadAdd = false;
                                objRegisteredUserNew.Status_Check = "More then one records  exits in  bitrix lead ";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                message = "Success";


                            }

                            if (totalcount == 1 && bitrixServerleadid > 0)
                            {
                                // update the user id
                                //// update the record in Registered_Users table
                                /// send RegisteredUser object for update the userid field in bitrix server

                                if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
                                {
                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.BitrixLeadId = bitrixServerleadid;
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                    message = "Success";

                                }
                                else if (item.BitrixLeadId != null && item.BitrixLeadId > 0)

                                {

                                    if (objLeadMethods.UpdateLeadwhileAdd(item) != "Success")

                                    {

                                        message = "Error";

                                        //// update the record in Registered_Users table
                                        RegisteredUser objRegisteredUser = new RegisteredUser();
                                        objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                        objRegisteredUser.BitrixAdd = false;
                                        objRegisteredUser.Status_Check = "Error whole update record in bitrix lead";
                                        objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                                    }
                                    else
                                    {
                                        //// update the record in Registered_Users table

                                        RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                        objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                        objRegisteredUserNew.BitrixLeadAdd = false;
                                        objRegisteredUserNew.Status_Check = "Record Already exits in  bitrix lead ";
                                        objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                        message = "Success";
                                    }

                                }



                            }
                            else if (totalcount == 0 && bitrixServerleadid == 0)  // total count 0 and bitrixid 0 then insert 
                            {


                                int insertedBitrixLead = objLeadMethods.AddLead(item);

                                if (insertedBitrixLead > 0)
                                {
                                    ///(/ update the record in Registered_Users table
                                    message = "Success";
                                    RegisteredUser objRegisteredUser = new RegisteredUser();
                                    objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUser.BitrixLeadId = insertedBitrixLead;
                                    objRegisteredUser.BitrixLeadAdd = false;
                                    objRegisteredUser.Status_Check = "Add lead in bitrix server";
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                                }
                                else
                                {
                                    message = "Error";
                                    RegisteredUser objRegisteredUser = new RegisteredUser();
                                    objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUser.BitrixLeadId = insertedBitrixLead;
                                    objRegisteredUser.BitrixLeadAdd = false;
                                    objRegisteredUser.Status_Check = "Error while add Lead in bitrix server";
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);

                                }
                            }
                        }

                    }
                }
            }
            catch
            {
                // objErrorLogAction.SetErrorLog("AddLead", "Error: ", ex.Message);

                //return "Error";
                throw;
            }

            return message;

        }


        private string AddbitrixLeadData()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllRegisteredUsersDataForAddinLead(10);

               
                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("AddLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {

                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.UserEmail == null || string.IsNullOrEmpty(item.UserEmail))
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadAdd = false;
                           
                            objRegisteredUserNew.Status_Check = "Email is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {


                            LeadMethods objLeadMethods = new LeadMethods();

                            //if (isdataexits != 0)
                            //if (objLeadMethods.GetLeadByUserid((int)item.UserId) != 0)

                            //if (objLeadMethods.GetLeadByEmail(item.UserEmail) != 0)

                            string bitrixrecords = objLeadMethods.GetLeadByEmail(item.UserEmail);

                            var results = bitrixrecords.Split(',');
                            
                            int totalcount = int.Parse(results[0]); 
                            int bitrixServerleadid = int.Parse(results[1]);

                            // 
                            if (totalcount>1 && bitrixServerleadid == 0)
                            {
                                
                                //// update the record in Registered_Users table

                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.BitrixLeadAdd = false;
                             
                                objRegisteredUserNew.Status_Check = "More then one records  exits in  bitrix lead ";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                message = "Success";


                            }

                            if (totalcount ==1 && bitrixServerleadid >0 )
                            {
                                // update the user id
                                //// update the record in Registered_Users table
                                /// send RegisteredUser object for update the userid field in bitrix server

                                if (item.BitrixLeadId == null || item.BitrixLeadId ==0)
                                {
                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.BitrixLeadId = bitrixServerleadid;
                                    objRegisteredUserNew.Status_Check = "b id update only";
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                    message = "Success";

                                }
                                else if (item.BitrixLeadId != null && item.BitrixLeadId > 0)
                                {
                                    
                                    if (objLeadMethods.UpdateLeadwhileAdd(item) != "Success")

                                    {

                                        message = "Error";

                                        //// update the record in Registered_Users table
                                        RegisteredUser objRegisteredUser = new RegisteredUser();
                                        objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                        objRegisteredUser.BitrixAdd = false;
                                      
                                        objRegisteredUser.Status_Check = "Error whole update record in bitrix lead";
                                        objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                                    }
                                    else
                                    {
                                        //// update the record in Registered_Users table

                                        RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                        objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                        objRegisteredUserNew.BitrixLeadAdd = false;
                                 
                                        objRegisteredUserNew.Status_Check = "Record Already exits in  bitrix lead ";
                                        objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                        message = "Success";
                                    }




                                }
                               


                            }
                            else if (totalcount == 0 && bitrixServerleadid==0)  // total count 0 and bitrixid 0 then insert 
                            {


                                int insertedBitrixLead = objLeadMethods.AddLead(item);

                                if (insertedBitrixLead > 0)
                                {
                                    ///(/ update the record in Registered_Users table
                                    message = "Success";
                                    RegisteredUser objRegisteredUser = new RegisteredUser();
                                    objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUser.BitrixLeadId = insertedBitrixLead;
                                    objRegisteredUser.BitrixLeadAdd = false;
                             
                                    objRegisteredUser.Status_Check = "Add lead in bitrix server";
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                                }
                                else
                                {
                                    message = "Error";
                                    RegisteredUser objRegisteredUser = new RegisteredUser();
                                    objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUser.BitrixLeadId = insertedBitrixLead;
                                    objRegisteredUser.BitrixLeadAdd = false;
                                
                                    objRegisteredUser.Status_Check = "Error while add Lead in bitrix server";
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);

                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("AddLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }

        // GET: CreateLead
        public ActionResult UpdateLead()
        {
            
            return View();
        }

        [HttpPost]
        public ActionResult UpdateLead(string lead)
        {

            UpdateFacebookTitleInLead("Facebook Ads");
            
            return View();

        }
        
        private string UpdatebitrixLeadData()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllRegisteredUsersDataForUpdateinLead(1);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {
                        
                        if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "BitrixLeadId is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {
                            objLeadMethods = new LeadMethods();
                            if (objLeadMethods.UpdateLead(item) != "Success")
                   
                            {
                                message = "Error";
                                //// update the record in Registered_Users table
                                RegisteredUser objRegisteredUser = new RegisteredUser();
                                objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUser.BitrixLeadUpdate = false;
                                objRegisteredUser.Status_Check = "Error in record  while update Lead in bitrix server";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                            }
                            else
                            {
                                //// update the record in Registered_Users table

                                /*
                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.BitrixLeadUpdate = false;
                                objRegisteredUserNew.Status_Check = "Record Update in bitrix server while update Lead";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                */

                                UtilMethods.WriteLogs(item.Id.ToString());

                                  message = "Success";
                            }
                            

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }
        
        public ActionResult Addevent()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Addevent(string lead)
        {

            //AddeventinLeadData();
            return View();
        }
        
        private string AddeventinLeadData()
        {

            string message = string.Empty;

            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");

                List<EventUser> lstEventUser = null;
                EventUserAction objEventUserAction = new EventUserAction();

                lstEventUser = objEventUserAction.GetAllEventDataForUpdateEventInBitrixServer(20);

                if (lstEventUser.Count == 0 || lstEventUser == null)
                {
                    return "Error";
                }
                else
                {

                    foreach (EventUser item in lstEventUser.ToList())
                    {

                        if (item.UserId != null || item.UserId != 0)
                        {
                            //// get the bitrixleadid id from data RegisteredUser table

                            RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            int bitrixleadid = objRegisteredUserAction.GetbitrixLeadByUserId((int)item.UserId);

                            // if id found then insert or update record else move to next
                            if (bitrixleadid > 0)
                            {
                                // get data from bitrix server and update that record with , seprated value

                                LeadMethods objLeadMethods = new LeadMethods();

                                string bitrixeventrecords = objLeadMethods.GetLeadBybitrixleadidid(bitrixleadid);

                                var results = bitrixeventrecords.Split('|');

                                int totalcount = int.Parse(results[0]);
                                string eventids = results[1];

                                // 
                                if (totalcount == 1)
                                {

                                    //string finaleventids = eventids + item.EventId + ",";

                                    string finaleventids =  item.EventId + ",";

                                    // update the record in bitrix server
                                    if (objLeadMethods.UpdateEventinLead(bitrixleadid, finaleventids) == "Success")

                                    {
                                        EventUser objEventUser = new EventUser();
                                        objEventUser = objEventUserAction.GetEventById(item.Id);
                                        objEventUser.BitrixId = bitrixleadid;
                                        objEventUserAction.UpdateEventUser(objEventUser);
                                        message = "Success";
                                    }

                                }

                            }

                        }

                    }
                }
            }
            catch
            {

                return "Error";
            }

            return message;
        }

        public ActionResult AddleadCommentInbound()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddleadCommentInbound(string lead)
        {

           // SynciBboundCommentInLead();

            return View();
        }
        
        public string UpdateBitrixDataAlreadyExitsInLead()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllAlreadyExitsBitrixDataForUpdateinLead(50);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "BitrixLeadId is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {

                            // get records by bitrixid and check 

                            objLeadMethods = new LeadMethods();

                            string bitrixeventrecords = objLeadMethods.GetAllLeadDataByBitrixleadid((int)item.BitrixLeadId);

                            var results = bitrixeventrecords.Split('|');

                            int totalcount = int.Parse(results[0]);

                            if (totalcount == 1)
                            {

                                string TITLE = results[1];
                                string NAME = results[2];
                                string Gender = results[3];
                                string city = results[4];
                                string registrationdate = results[5];
                                string SOURCE_ID = results[6];
                                string BIRTHDATE = results[7];
                                string UtmSource = results[8];
                                string UtmMedium = results[9];
                                string UtmCampaign = results[10];
                                string UtmId = results[11];
                                string newuserid = results[12];
                                string PHONE = results[13];
                                string EMAIL = results[14];
                                string ID = results[15];


                                string url = string.Empty;
                                if (string.IsNullOrEmpty(TITLE) && (!string.IsNullOrEmpty(item.DisplayName)) && (item.DisplayName != "Not Available"))
                                {
                                    url = url + "&fields[TITLE]=" + item.DisplayName;
                                }

                                if (string.IsNullOrEmpty(NAME) && (!string.IsNullOrEmpty(item.DisplayName)) && (item.DisplayName != "Not Available"))
                                {
                                    url = url + "&fields[NAME]=" + item.DisplayName;
                                }
                                if (string.IsNullOrEmpty(Gender) && (!string.IsNullOrEmpty(item.Gender)) && (item.Gender != "Not Available"))
                                {
                                    url = url + "&fields[UF_CRM_1650632617150]=" + item.Gender;
                                }

                                if (string.IsNullOrEmpty(city) && (!string.IsNullOrEmpty(item.City)) && (item.City != "Not Available"))
                                {
                                    url = url + "&fields[UF_CRM_1633673114]=" + item.City;
                                }

                                if (string.IsNullOrEmpty(registrationdate) && (item.RegistrationDate != null))
                                {
                                    url = url + "&fields[UF_CRM_1652264674]=" + item.RegistrationDate;
                                }
                                if (string.IsNullOrEmpty(SOURCE_ID))
                                {
                                    url = url + "&fields[SOURCE_ID]=" + "WEB";
                                }

                                if (string.IsNullOrEmpty(BIRTHDATE) && (item.DOB != null))
                                {
                                    url = url + "&fields[BIRTHDATE]=" + item.DOB.ToString();
                                }

                                if (string.IsNullOrEmpty(UtmSource) && (!string.IsNullOrEmpty(item.UtmSource)) && (item.UtmSource != "Not Available"))
                                {
                                    url = url + "&fields[UF_CRM_1636616157]=" + item.UtmSource;
                                }

                                if (string.IsNullOrEmpty(UtmMedium) && (!string.IsNullOrEmpty(item.UtmMedium)) && (item.UtmMedium != "Not Available"))
                                {
                                    url = url + "&fields[UF_CRM_1636616184]=" + item.UtmMedium;
                                }

                                if (string.IsNullOrEmpty(UtmCampaign) && (!string.IsNullOrEmpty(item.UtmCampaign)) && (item.UtmCampaign != "Not Available"))
                                {
                                    url = url + "&fields[UF_CRM_1636616206]=" + item.UtmCampaign;
                                }

                                if (string.IsNullOrEmpty(UtmId) && (!string.IsNullOrEmpty(item.UtmId)) && (item.UtmId != "Not Available"))
                                {
                                    url = url + "&fields[UF_CRM_1638356047]=" + item.UtmId;
                                }
                                if (string.IsNullOrEmpty(newuserid) && (item.UserId > 0))
                                {
                                    url = url + "&fields[UF_CRM_1652422349]=" + item.UserId;
                                }

                                if (string.IsNullOrEmpty(PHONE) && (!string.IsNullOrEmpty(item.MobileNo)) && (item.MobileNo != "Not Available"))
                                {
                                    url = url + "&fields[PHONE]=" + item.MobileNo;
                                }
                                if (string.IsNullOrEmpty(EMAIL) && (!string.IsNullOrEmpty(item.UserEmail)) && (item.UserEmail != "Not Available"))
                                {
                                    url = url + "&fields[EMAIL]=" + item.UserEmail;
                                }

                                //// update the record in bitrix server
                                ///

                                if (!string.IsNullOrEmpty(url))
                                {

                                    if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadId, url) == "Success")

                                    {
                                        RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                        //objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                        //objRegisteredUserNew.Status_Check = "Record Update in bitrix server while update Lead";
                                        //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                        UtilMethods.WriteLogs(item.Id.ToString());
                                        message = "Success";
                                    }
                                    else
                                    {

                                        RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                        objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                        objRegisteredUserNew.Status_Check = "Error come while update Lead";
                                        objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                        message = "Success";

                                    }
                                }
                                else if (string.IsNullOrEmpty(url))
                                {

                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "All record already add in bitrix Lead";
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    message = "Success";
                                }

                            }


                        }

                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }

        public string SynciBboundCommentInLead()
        {
            //string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();


            string message = string.Empty;
            //ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<TataInbound> lstTataInbound = null;

                TataAction objTataInboundAction = new TataAction();
                lstTataInbound = objTataInboundAction.GetAllInboundDataForAddContactinLead(20);

                if (lstTataInbound.Count == 0 || lstTataInbound == null)
                {
                    //objErrorLogAction.SetErrorLog("AddLead", "Error: ", "NO record Found");

                    return "Count 0";
                }
                else
                {

                    foreach (TataInbound item in lstTataInbound.ToList())
                    {

                        if (item.ClientNo == null || string.IsNullOrEmpty(item.ClientNo))
                        {
                            //// update the record in Registered_Users table

                            TataInbound objTataInboundNew = new TataInbound();
                            objTataInboundNew = objTataInboundAction.GetTataInboundById(item.Id);
                            //objTataInboundNew.BitrixCommenAdd = false;
                            objTataInboundNew.LeadStatus = "Client phone No is null or 0 ";
                            objTataInboundAction.UpdateTataInbound(objTataInboundNew);

                            message = "Success";
                        }

                        else
                        {

                            LeadMethods objLeadMethods = new LeadMethods();
                            string bitrixrecords = objLeadMethods.GetLeadByPhoneselectvalue(item.ClientNo);
                            var results = bitrixrecords.Split('|');

                            int totalcount = int.Parse(results[0]);
                            int bitrixServerleadid = int.Parse(results[1]);
                            int userid = int.Parse(results[2]);
                            string leadStatus = results[3];

                            // 
                            if ((totalcount == 0) || (totalcount > 1) || (bitrixServerleadid == 0))
                            {

                                TataInbound objTataInbound = new TataInbound();
                                objTataInbound = objTataInboundAction.GetTataInboundById(item.Id);
                                // objTataInbound.BitrixCommenAdd = false;
                                objTataInbound.LeadStatus = leadStatus;
                                objTataInboundAction.UpdateTataInbound(objTataInbound);

                                message = "Success";

                            }
                            else
                            {
                                if (totalcount == 1 && bitrixServerleadid > 0)
                                {
                                    // update comment in lead server
                                    if (objLeadMethods.UpdateLeadcomment(item, bitrixServerleadid) == "Success")

                                    {
                                        //// update the record in Registered_Users table
                                        TataInbound objTataInbound = new TataInbound();
                                        objTataInbound = objTataInboundAction.GetTataInboundById(item.Id);
                                        objTataInbound.UserId = userid;
                                        objTataInbound.BitrixDealId = bitrixServerleadid;
                                        objTataInbound.LeadStatus = "Add Comment in bitrix server"; ;
                                        objTataInboundAction.UpdateTataInbound(objTataInbound);


                                        message = "Success";

                                    }
                                    else
                                    {
                                        message = "Error";

                                        //// update the record in TataInbound table

                                        TataInbound objTataInbound = new TataInbound();
                                        objTataInbound = objTataInboundAction.GetTataInboundById(item.Id);
                                        //objTataInbound.BitrixCommenAdd = false;
                                        objTataInbound.LeadStatus = "Error while update comment in bitrix lead";
                                        objTataInboundAction.UpdateTataInbound(objTataInbound);

                                    }
                                }
                            }

                        }

                    }
                }
            }
            catch
            {

                return "Error";
                throw;
            }

            return message;

        }

        public string SyncOutboundCommentInDeal()
        {
            //string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();


            string message = string.Empty;
            //ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<TataOutbound> lstTataOutbound = null;

                LedxApp.Business.TataAction objTataAction = new LedxApp.Business.TataAction();
                lstTataOutbound = objTataAction.GetOutboundDataForDeal();

                if (lstTataOutbound.Count == 0 || lstTataOutbound == null)
                {
                    //objErrorLogAction.SetErrorLog("AddLead", "Error: ", "NO record Found");

                    return "Count 0";
                }
                else
                {

                    foreach (TataOutbound item in lstTataOutbound.ToList())
                    {

                        if (item.UserId == null || (item.UserId==0))
                        {
                            //// update the record in Registered_Users table

                            TataOutbound objTataOutboundNew = new TataOutbound();
                            objTataOutboundNew = objTataAction.GetTataOutboundById(item.Id);
                            //objTataInboundNew.BitrixCommenAdd = false;
                            objTataOutboundNew.DealStatus = "UserId is null or 0 ";
                            objTataAction.UpdateTataOutbound(objTataOutboundNew);

                            message = "Success";
                        }

                        else
                        {

                            DealMethods objDealMethods = new DealMethods();
                            string bitrixrecords = objDealMethods.GetDealByuserid((int)item.UserId);
                            var results = bitrixrecords.Split('|');

                            int totalcount = int.Parse(results[0]);
                            int bitrixServerleadid = int.Parse(results[1]);
                            string leadStatus = results[2];

                            // 
                            if ((totalcount == 0) || (totalcount > 1) || (bitrixServerleadid == 0))
                            {

                                TataOutbound objTataOutbound = new TataOutbound();
                                objTataOutbound = objTataAction.GetTataOutboundById(item.Id);
                                // objTataInbound.BitrixCommenAdd = false;
                                objTataOutbound.DealStatus = leadStatus;
                                objTataAction.UpdateTataOutbound(objTataOutbound);

                                message = "Success";

                            }
                            else
                            {
                                if (totalcount == 1 && bitrixServerleadid > 0)
                                {
                                    // update comment in lead server
                                    if (objDealMethods.UpdateDealcomment(item, bitrixServerleadid) == "Success")

                                    {
                                        //// update the record in Registered_Users table
                                        TataOutbound objTataOutbound = new TataOutbound();
                                        objTataOutbound = objTataAction.GetTataOutboundById(item.Id);
                                        //objTataInbound.BitrixCommenAdd = false;
                                        objTataOutbound.BitrixDealId = bitrixServerleadid;
                                        objTataOutbound.DealStatus = "Add Comment in bitrix server"; ;
                                        objTataAction.UpdateTataOutbound(objTataOutbound);


                                        message = "Success";

                                    }
                                    else
                                    {
                                        message = "Error";

                                        //// update the record in TataInbound table

                                        TataOutbound objTataOutbound = new TataOutbound();
                                        objTataOutbound = objTataAction.GetTataOutboundById(item.Id);
                                        //objTataInbound.BitrixCommenAdd = false;
                                        objTataOutbound.DealStatus = "Error while update comment in bitrix lead";
                                        objTataAction.UpdateTataOutbound(objTataOutbound);

                                    }
                                }
                            }

                        }

                    }
                }
            }
            catch
            {

                return "Error";
                throw;
            }

            return message;

        }
        
        public string UpdateBitrixDatacollageAndcityinLead()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllupdatecollageDataForUpdateinLead(100);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "BitrixLeadId is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {

                            // get records by bitrixid and check 

                            objLeadMethods = new LeadMethods();



                            string city = item.City;
                            string collage = item.College;




                            string url = string.Empty;

                            url = url + "&fields[UF_CRM_1633673114]=" + item.City;
                            url = url + "&fields[UF_CRM_1633607832]=" + item.College;

                            //if ( (item.City != "Not Available"))
                            //    {
                            //        url = url + "&fields[UF_CRM_1633673114]=" + item.City;
                            //    }

                            //    if ( (item.College != "Not Available"))
                            //    {
                            //        url = url + "&fields[UF_CRM_1633607832]=" + item.College;
                            //    }
                                

                                //// update the record in bitrix server
                                ///

                                if (!string.IsNullOrEmpty(url))
                                {

                                    if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadId, url) == "Success")

                                    {
                                    //    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    //    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //    objRegisteredUserNew.Status_Check = "Record collage Update in bitrix server while update Lead";
                                    //objRegisteredUserNew.BitrixLeadUpdate = false;
                                    //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    UtilMethods.WriteLogs(item.Id.ToString());
                                    message = "Success";
                                    }
                                    else
                                    {

                                        RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                        objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                        objRegisteredUserNew.Status_Check = "Error come while update Lead";
                                    objRegisteredUserNew.BitrixLeadUpdate = false;
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                        message = "Success";

                                    }
                                }
                                else if (string.IsNullOrEmpty(url))
                                {

                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "All record already add in bitrix Lead";
                                objRegisteredUserNew.BitrixLeadUpdate = false;
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    message = "Success";
                                }

                            }


                        

                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }


        public string SyncCoupenDetailInLead()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllupdateCoupenDataForUpdateinLead(1);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "BitrixLeadId is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {



                            // get records from paid user table 
                            List<PaidUser> lstPaidUser = null;
                            PaidUserAction objPaidUserAction = new PaidUserAction();
                            lstPaidUser = objPaidUserAction.GetPaidUserCoupenByuserId((int)item.UserId);
                            string coupencode = string.Empty;
                            foreach (PaidUser paiditem in lstPaidUser.ToList())
                            {
                                coupencode = coupencode + " " + paiditem.CouponAmount;

                            }


                           // 

                           objLeadMethods = new LeadMethods();
                           
                            string url = string.Empty;

                            url = url + "&fields[COMMENT]=" + coupencode;
                          
                            if (!string.IsNullOrEmpty(url)) 
                            {

                                if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadId, url) == "Success")

                                {
                                    //    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    //    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //    objRegisteredUserNew.Status_Check = "coupen Update in bitrix server while update Lead";
                                    //objRegisteredUserNew.IsCoupenUpdate = false;
                                    //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    UtilMethods.WriteLogs(item.Id.ToString());
                                    message = "Success";
                                }
                                else
                                {

                                    //PaidUser objPaidUserNew = new RegisteredUser();
                                    //objPaidUserNew = objPaidUserAction.GetRegisteredUserByUserId(item.Id);
                                    //objPaidUserNew.Status_Check = "Error come while update Coupen";
                                    //objPaidUserNew.IsCoupenUpdate = false;
                                    //objRegisteredUserAction.UpdateRegisteredUser(objPaidUserNew);
                                   

                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "Error come while update Coupen";
                                    objRegisteredUserNew.IsCoupenUpdate = false;
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);



                                    message = "Success";

                                }
                            }
                            else if (string.IsNullOrEmpty(url))
                            {

                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.Status_Check = "All Coupen record already add in bitrix Lead";
                                objRegisteredUserNew.IsCoupenUpdate = false;
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                message = "Success";
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }

        public string UpdateFacebookdatainLead()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllupdateFacebookDatainLead(200);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "BitrixLeadId is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {

                            // get records by bitrixid and check 

                            objLeadMethods = new LeadMethods();

                            //UF_CRM_1652264674 = objBitrixContactModel.registrationDate,      //registration date    
                            //UF_CRM_1636616157 = objBitrixContactModel.UtmSource,
                            //UF_CRM_1636616184 = objBitrixContactModel.UtmMedium,
                            //UF_CRM_1636616206 = objBitrixContactModel.UtmCampaign,
                            //UF_CRM_1638356047 = objBitrixContactModel.UtmId,

                            string url = string.Empty;

                            url = url + "&fields[UF_CRM_1652264674]=" + item.RegistrationDate;
                            url = url + "&fields[UF_CRM_1636616157]=" + item.UtmSource;
                            url = url + "&fields[UF_CRM_1636616184]=" + item.UtmMedium;
                            url = url + "&fields[UF_CRM_1636616206]=" + item.UtmCampaign;
                            url = url + "&fields[UF_CRM_1638356047]=" + item.UtmId;

                            //// update the record in bitrix server
                           

                            if (!string.IsNullOrEmpty(url))
                            {

                                if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadId, url) == "Success")

                                {
                                    //    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    //    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //    objRegisteredUserNew.Status_Check = "Record facebook Update in bitrix server while update Lead";
                                    //objRegisteredUserNew.BitrixLeadUpdate = false;
                                    //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    UtilMethods.WriteLogs(item.Id.ToString());
                                    message = "Success";
                                }
                                else
                                {

                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "Error come while update facebook Lead";
                                    objRegisteredUserNew.BitrixLeadUpdate = false;
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    message = "Success";

                                }
                            }
                            else if (string.IsNullOrEmpty(url))
                            {

                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.Status_Check = "Facebook record already add in bitrix Lead";
                                objRegisteredUserNew.BitrixLeadUpdate = false;
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                message = "Success";
                            }

                        }
                        
                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }

        public string MergeDuplicateemaildatainLead()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllDuplicateEmailinLead(1);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    //LeadMethods objLeadMethods = null;
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.UserEmail == null || string.IsNullOrEmpty(item.UserEmail))
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "UserEmail is null  ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {
                            LeadMethods objLeadMethods = new LeadMethods();
                            string duplicateLeadids = string.Empty;
                            duplicateLeadids = objLeadMethods.GetDuplicatedata(item.UserEmail);
                           
                            
                            if (!string.IsNullOrEmpty(duplicateLeadids))
                            {
                                var results = duplicateLeadids.Split(',');
                                string urlmregestring = string.Empty;
                                int i = 0;
                                foreach (string leadids in results)
                                {
                                    urlmregestring = urlmregestring + "&params[entityIds][" + i + "]=" + leadids;
                                    i = i + 1;
                                }
                                
                                if (!string.IsNullOrEmpty(urlmregestring))
                                    {

                                        if (objLeadMethods.mergeLeaddata(urlmregestring) == "Success")

                                        {

                                            //    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                            //    objRegisteredUserNew = objRegisteredUserAction.GetRegiisteredUserByUserId(item.Id);
                                            //    objRegisteredUserNew.Status_Check = "Record merge in bitrix server";
                                        
                                            //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                            UtilMethods.WriteLogs(item.Id.ToString());
                                            message = "Success";
                                        }
                                        else
                                        {

                                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                            objRegisteredUserNew.Status_Check = "Error while merge record";

                                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                            message = "Success";

                                        }
                                    }
                                }
                                else
                                {
                               
                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "Not found duplicate records";
                                   
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    message = "Success";

                                }
                          }
                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }

        public string UpdateUtmDatainLead()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllupdateUtmDatainLead(200);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "BitrixLeadId is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {

                            // get records by bitrixid and check 

                            objLeadMethods = new LeadMethods();

                            //UF_CRM_1652264674 = objBitrixContactModel.registrationDate,      //registration date    
                            //UF_CRM_1636616157 = objBitrixContactModel.UtmSource,
                            //UF_CRM_1636616184 = objBitrixContactModel.UtmMedium,
                            //UF_CRM_1636616206 = objBitrixContactModel.UtmCampaign,
                            //UF_CRM_1638356047 = objBitrixContactModel.UtmId,

                            string url = string.Empty;

                            //url = url + "&fields[UF_CRM_1652264674]=" + item.RegistrationDate;
                            //url = url + "&fields[UF_CRM_1636616157]=" + item.UtmSource;
                            url = url + "&fields[UF_CRM_1636616184]=" + item.UtmMedium;
                            url = url + "&fields[UF_CRM_1636616206]=" + item.UtmCampaign;
                           // url = url + "&fields[UF_CRM_1638356047]=" + item.UtmId;

                            //// update the record in bitrix server


                            if (!string.IsNullOrEmpty(url))
                            {

                                if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadId, url) == "Success")

                                {
                                    //    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    //    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //    objRegisteredUserNew.Status_Check = "Record utm Update in bitrix server";
                                    
                                    //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    UtilMethods.WriteLogs(item.Id.ToString());
                                    message = "Success";
                                }
                                else
                                {

                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "Error come while update utm data in Lead";
                                    
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    message = "Success";

                                }
                            }
                            else if (string.IsNullOrEmpty(url))
                            {

                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.Status_Check = "utm  record already add in bitrix Lead";
                                
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                message = "Success";
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateutmidinLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }

        public string UpdateBitrixDatacollageAndcityAndPersuingyearinLead()
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllupdatecollageDataForUpdateinLead(100);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "BitrixLeadId is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {

                            // get records by bitrixid and check 

                            objLeadMethods = new LeadMethods();


                            string PursuingYear = string.Empty;

                            //string PursuingYear = "not selected";

                            // condition to set PursuingYear


                            if (item.PursuingYear.Trim().Equals("1st Year"))
                                PursuingYear = BitrixFieldValues.IYear;
                            else if (item.PursuingYear.Trim().Equals("2nd Year"))
                                PursuingYear = BitrixFieldValues.IIYear;
                            if (item.PursuingYear.Trim().Equals("3rd Year"))
                                PursuingYear = BitrixFieldValues.IIIYear;
                            else if (item.PursuingYear.Trim().Equals("4th Year"))
                                PursuingYear = BitrixFieldValues.IV;
                            else if (item.PursuingYear.Trim().Equals("5th Year"))
                                PursuingYear = BitrixFieldValues.FinalYear;
                            else if (item.PursuingYear.Trim().Equals("Graduate"))
                                PursuingYear = BitrixFieldValues.GraduatePY;
                            else if (item.PursuingYear.Trim().Equals("12th Class"))
                                PursuingYear = BitrixFieldValues.Twelveth;
                            else if (item.PursuingYear.Trim().Equals("11th Class"))
                                PursuingYear = BitrixFieldValues.Eleventhpy;
                            else if ((item.PursuingYear.Trim().Equals("Others"))|| (item.PursuingYear.Equals("Other")))
                                PursuingYear = BitrixFieldValues.Others;
                            else if (item.PursuingYear.Trim().Equals("Post Graduation"))
                                PursuingYear = BitrixFieldValues.PostGraduation;
                            else if (item.PursuingYear.Trim().Equals("PHD Candidate"))
                                PursuingYear = BitrixFieldValues.PHDCandidate;
                            else if (item.PursuingYear.Trim().Equals("Professional"))
                                PursuingYear = BitrixFieldValues.Professional;

                            string url = string.Empty;


                            //if ((item.City != "Not Available") && (!string.IsNullOrEmpty(item.City)))
                            //{
                            //    url = url + "&fields[UF_CRM_1633673114]=" + item.City;
                            //}

                            //if ((item.College != "Not Available") && (!string.IsNullOrEmpty(item.College)))
                            //{
                            //    url = url + "&fields[UF_CRM_1633607832]=" + item.College;

                            //}
                            
                            if ((PursuingYear != "Not Available") && (PursuingYear != "Not Defined") && (!string.IsNullOrEmpty(PursuingYear)))
                            {
                                url = url + "&fields[UF_CRM_1658129438798]=" + PursuingYear; ;
                            }

                            //url = url + "&fields[UF_CRM_1658129438798]=" + PursuingYear;

                            //// update the record in bitrix server

                            if (!string.IsNullOrEmpty(url))
                            {

                                if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadId, url) == "Success")

                                {
                                    //    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    //    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //    objRegisteredUserNew.Status_Check = "Record callege data Update in bitrix server while update Lead";
                                    //objRegisteredUserNew.BitrixLeadUpdate = false;
                                    //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    UtilMethods.WriteLogs(item.Id.ToString());
                                    message = "Success";
                                }
                                else
                                {

                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "Error come while update Lead";
                                    objRegisteredUserNew.BitrixLeadUpdate = false;
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    message = "Success";

                                }
                            }
                            else if (string.IsNullOrEmpty(url))
                            {

                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.Status_Check = "All record already add in bitrix Lead";
                                objRegisteredUserNew.BitrixLeadUpdate = false;
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                message = "Success";
                            }

                        }




                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }


        public string UpdateLiveEventTitlsInLead( string EventTitle)
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllupdateLiveEventTitlainLead(100);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.BitrixLeadId == null || item.BitrixLeadId == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "BitrixLeadId is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {

                            // get records by bitrixid and check 

                            objLeadMethods = new LeadMethods();
                            
                            // condition to set PursuingYear

                            string url = string.Empty;
                            url = url + "&fields[UF_CRM_1658731574]=" + EventTitle;
                            
                            //// update the record in bitrix server

                            if (!string.IsNullOrEmpty(url))
                            {

                                if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadId, url) == "Success")

                                {
                                    //    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    //    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //    objRegisteredUserNew.Status_Check = "Record callege data Update in bitrix server while update Lead";
                                    //objRegisteredUserNew.BitrixLeadUpdate = false;
                                    //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    UtilMethods.WriteLogs(item.Id.ToString());
                                    message = "Success";
                                }
                                else
                                {

                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "Error come while update Lead";
                                    objRegisteredUserNew.BitrixLeadUpdate = false;
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    message = "Success";

                                }
                            }
                            else if (string.IsNullOrEmpty(url))
                            {

                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.Status_Check = "All record already add in bitrix Lead";
                                objRegisteredUserNew.BitrixLeadUpdate = false;
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                message = "Success";
                            }

                        }




                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }


        public string UpdatebundelInLead(string EventTitle)
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                // string accessToken = "3fd76c62005b2f07005603d9000000882823077404c413dbd564dc5b2e674b9723d02f";
                //string token = AccessToken.GetAccessToken();
                //JObject obj = JObject.Parse(token);
                //string accessToken = (string)obj.SelectToken("AuthModel[0].access_token");


                List<GamingAndGamblingBundleTG> lstGamingAndGamblingBundleTG = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstGamingAndGamblingBundleTG = objRegisteredUserAction.GetAllupdategamingBundleinLead(250);

                if (lstGamingAndGamblingBundleTG.Count == 0 || lstGamingAndGamblingBundleTG == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (GamingAndGamblingBundleTG item in lstGamingAndGamblingBundleTG.ToList())
                    {

                        if (item.BitrixLeadid == null || item.BitrixLeadid == 0)
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.ID);
                            objRegisteredUserNew.BitrixLeadUpdate = false;
                            objRegisteredUserNew.Status_Check = "BitrixLeadId is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {

                            // get records by bitrixid and check 

                            objLeadMethods = new LeadMethods();

                            // condition to set PursuingYear

                            string url = string.Empty;

                            if ( (!string.IsNullOrEmpty(item.MobileNo)) && (item.MobileNo != "Not Available"))
                            {
                                url = url + "&fields[PHONE]=" + item.MobileNo;
                            }


                            url = url + "&fields[UF_CRM_1658731574]=" + EventTitle;

                            //// update the record in bitrix server

                            if (!string.IsNullOrEmpty(url))
                            {

                                if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadid, url) == "Success")

                                {
                                    //    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    //    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //    objRegisteredUserNew.Status_Check = "Record callege data Update in bitrix server while update Lead";
                                    //objRegisteredUserNew.BitrixLeadUpdate = false;
                                    //objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
                                    UtilMethods.WriteLogs(item.ID.ToString());
                                    message = "Success";
                                }
                                else
                                {

                                    GamingAndGamblingBundleTG objGamingAndGamblingBundleTG = new GamingAndGamblingBundleTG();
                                    objGamingAndGamblingBundleTG = objRegisteredUserAction.GetGamingAndGamblingBundleTGId(item.ID);
                                    objGamingAndGamblingBundleTG.StatusCurrent = "Error come while update bumdel in Lead";
                                   
                                    objRegisteredUserAction.UpdateGamingAndGamblingBundle(objGamingAndGamblingBundleTG);
                                    message = "Success";

                                }
                            }
                            else if (string.IsNullOrEmpty(url))
                            {

                                GamingAndGamblingBundleTG objGamingAndGamblingBundleTG1 = new GamingAndGamblingBundleTG();
                                objGamingAndGamblingBundleTG1 = objRegisteredUserAction.GetGamingAndGamblingBundleTGId(item.ID);
                                objGamingAndGamblingBundleTG1.StatusCurrent = "null id  bumdel in Lead";

                                objRegisteredUserAction.UpdateGamingAndGamblingBundle(objGamingAndGamblingBundleTG1);
                                message = "Success";
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdatebundelInLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }



        public string AddInternalLead()
        {
            string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();


            string message = string.Empty;
            //ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                
                List<GamingAndGamblingBundleTG> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllGamingAndGamblingForAddinLead(250);

                
                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                   
                    return "Count 0";
                }
                else
                {

                    foreach (GamingAndGamblingBundleTG item in lstRegisteredUser.ToList())
                    {

                        if (item.Email == null || string.IsNullOrEmpty(item.Email))
                        {
                            //// update the record in Registered_Users table

                            GamingAndGamblingBundleTG objGamingAndGambling = new GamingAndGamblingBundleTG();
                            objGamingAndGambling = objRegisteredUserAction.GetGamingAndGamblingBundleTGId(item.ID);

                            objGamingAndGambling.StatusCurrent = "Email is null or 0 ";
                            objRegisteredUserAction.UpdateGamingAndGamblingBundle(objGamingAndGambling);

                            message = "Success";
                        }

                        else
                        {

                            LeadMethods objLeadMethods = new LeadMethods();

                            string bitrixrecords = objLeadMethods.GetLeadByEmail(item.Email);

                            var results = bitrixrecords.Split(',');

                            int totalcount = int.Parse(results[0]);
                            int bitrixServerleadid = int.Parse(results[1]);

                            // 
                            if (totalcount > 1 && bitrixServerleadid == 0)
                            {

                                GamingAndGamblingBundleTG objGamingAndGambling = new GamingAndGamblingBundleTG();
                                objGamingAndGambling = objRegisteredUserAction.GetGamingAndGamblingBundleTGId(item.ID);
                                objGamingAndGambling.StatusCurrent = "More then one records  exits in  bitrix lead";
                                objRegisteredUserAction.UpdateGamingAndGamblingBundle(objGamingAndGambling);

                                message = "Success";


                            }

                            if (totalcount == 1 && bitrixServerleadid > 0)
                            {
                                // update the user id
                                //// update the record in Registered_Users table
                                /// send RegisteredUser object for update the userid field in bitrix server

                                if (item.BitrixLeadid == null || item.BitrixLeadid == 0)
                                {

                                    GamingAndGamblingBundleTG objGamingAndGambling = new GamingAndGamblingBundleTG();
                                    objGamingAndGambling = objRegisteredUserAction.GetGamingAndGamblingBundleTGId(item.ID);
                                    objGamingAndGambling.StatusCurrent = "BitrixLeadid is null";
                                    objRegisteredUserAction.UpdateGamingAndGamblingBundle(objGamingAndGambling);

                                    message = "Success";

                                }
                                else if (item.BitrixLeadid != null && item.BitrixLeadid > 0)

                                {
                                    GamingAndGamblingBundleTG objGamingAndGambling = new GamingAndGamblingBundleTG();
                                    objGamingAndGambling = objRegisteredUserAction.GetGamingAndGamblingBundleTGId(item.ID);
                                    objGamingAndGambling.StatusCurrent = "BitrixLeadid  is " + item.BitrixLeadid.ToString();
                                    objRegisteredUserAction.UpdateGamingAndGamblingBundle(objGamingAndGambling);

                                    message = "Success";


                                }

                            }
                            else if (totalcount == 0 && bitrixServerleadid == 0)  // total count 0 and bitrixid 0 then insert 
                            {


                                int insertedBitrixLead = objLeadMethods.AddInternalLead(item);

                                if (insertedBitrixLead > 0)
                                {
                                  
                                    UtilMethods.WriteLogs(item.ID.ToString());
                                    message = "Success";
                                }
                                else
                                {
                                    message = "Error";
                                    
                                    GamingAndGamblingBundleTG objGamingAndGambling = new GamingAndGamblingBundleTG();
                                    objGamingAndGambling = objRegisteredUserAction.GetGamingAndGamblingBundleTGId(item.ID);
                                    objGamingAndGambling.StatusCurrent = "Error while add Lead in bitrix server" ;
                                    objRegisteredUserAction.UpdateGamingAndGamblingBundle(objGamingAndGambling);

                                }
                            }
                        }

                    }
                }
            }
            catch
            {
               
                throw;
            }

            return message;

        }


        public string AddFaceBookLead()
        {
            string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();


            string message = string.Empty;
            //ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {

                List<FB_Master_Data> lstFB_Master_Data = null;

                FacebooklAdsAction objRegisteredUserAction = new FacebooklAdsAction();
                lstFB_Master_Data = objRegisteredUserAction.GetAllFB_Master_DataForAddinLead(100);


                if (lstFB_Master_Data.Count == 0 || lstFB_Master_Data == null)
                {

                    return "Count 0";
                }
                else
                {

                    foreach (FB_Master_Data item in lstFB_Master_Data.ToList())
                    {

                        if (item.Email == null || string.IsNullOrEmpty(item.Email))
                        {
                            //// update the record in Registered_Users table

                            FB_Master_Data objFB_Master_Data = new FB_Master_Data();
                            objFB_Master_Data = objRegisteredUserAction.GetFB_Master_DatabyId(item.ID);

                            objFB_Master_Data.StatusCurrent = "Email is null or 0 ";
                            objRegisteredUserAction.UpdateFB_Master_Data(objFB_Master_Data);

                            message = "Success";
                        }

                        else
                        {

                            LeadMethods objLeadMethods = new LeadMethods();

                            string bitrixrecords = objLeadMethods.GetLeadByEmail(item.Email);

                            var results = bitrixrecords.Split(',');

                            int totalcount = int.Parse(results[0]);
                            int bitrixServerleadid = int.Parse(results[1]);

                            // 
                            if (totalcount > 1 && bitrixServerleadid == 0)
                            {
                               
                                FB_Master_Data objFB_Master_Data = new FB_Master_Data();
                                objFB_Master_Data = objRegisteredUserAction.GetFB_Master_DatabyId(item.ID);

                                objFB_Master_Data.StatusCurrent = "More then one records  exits in  bitrix lead";
                                objRegisteredUserAction.UpdateFB_Master_Data(objFB_Master_Data);

                                message = "Success";


                            }

                            if (totalcount == 1 && bitrixServerleadid > 0)
                            {
                                // update the user id
                                //// update the record in Registered_Users table
                                /// send RegisteredUser object for update the userid field in bitrix server

                                if (item.BitrixLeadid == null || item.BitrixLeadid == 0)
                                {
                                    FB_Master_Data objFB_Master_Data = new FB_Master_Data();
                                    objFB_Master_Data = objRegisteredUserAction.GetFB_Master_DatabyId(item.ID);
                                    objFB_Master_Data.BitrixLeadid = bitrixServerleadid;
                                    objFB_Master_Data.StatusCurrent = "BitrixLeadid is update";
                                    objRegisteredUserAction.UpdateFB_Master_Data(objFB_Master_Data);


                                    message = "Success";

                                }
                                else if (item.BitrixLeadid == null && item.BitrixLeadid > 0)

                                {
                                    
                                    FB_Master_Data objFB_Master_Data = new FB_Master_Data();
                                    objFB_Master_Data = objRegisteredUserAction.GetFB_Master_DatabyId(item.ID);

                                    objFB_Master_Data.StatusCurrent = "BitrixLeadid  is " + item.BitrixLeadid.ToString();
                                    objRegisteredUserAction.UpdateFB_Master_Data(objFB_Master_Data);



                                    message = "Success";


                                }

                            }
                            else if (totalcount == 0 && bitrixServerleadid == 0)  // total count 0 and bitrixid 0 then insert 
                            {


                                int insertedBitrixLead = objLeadMethods.AddFacebookAdsLead(item);

                                if (insertedBitrixLead > 0)
                                {

                                    UtilMethods.WriteLogs(item.ID.ToString());
                                    message = "Success";
                                }
                                else
                                {
                                    message = "Error";

                                    FB_Master_Data objFB_Master_Data = new FB_Master_Data();
                                    objFB_Master_Data = objRegisteredUserAction.GetFB_Master_DatabyId(item.ID);

                                    objFB_Master_Data.StatusCurrent = "Error while add Lead in bitrix server";
                                    objRegisteredUserAction.UpdateFB_Master_Data(objFB_Master_Data);


                                }
                            }
                        }

                    }
                }
            }
            catch
            {

                throw;
            }

            return message;

        }

        public string UpdateFacebookTitleInLead(string EventTitle)
        {

            string message = string.Empty;
            ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
              
                List<FB_Master_Data> lstFB_Master_Data = null;

                FacebooklAdsAction objFacebooklAdsAction = new FacebooklAdsAction();
                lstFB_Master_Data = objFacebooklAdsAction.GetAllFB_Master_DataForAddinLead(100);

                if (lstFB_Master_Data.Count == 0 || lstFB_Master_Data == null)
                {
                    objErrorLogAction.SetErrorLog("UpdateLead", "Error: ", "NO record Found");

                    return "Error";
                }
                else
                {
                    LeadMethods objLeadMethods = null;
                    foreach (FB_Master_Data item in lstFB_Master_Data.ToList())
                    {

                        if (item.BitrixLeadid == null || item.BitrixLeadid == 0)
                        {
                            //// update the record in Registered_Users table

                            FB_Master_Data objFB_Master_Data = new FB_Master_Data();
                            objFB_Master_Data = objFacebooklAdsAction.GetFB_Master_DatabyId(item.ID);
                            
                            objFB_Master_Data.StatusCurrent = "BitrixLeadId is null or 0 ";
                            objFacebooklAdsAction.UpdateFB_Master_Data(objFB_Master_Data);

                            message = "Success";
                        }

                        else
                        {

                          

                            objLeadMethods = new LeadMethods();

                          

                            string url = string.Empty;

                           
                            url = url + "&fields[UF_CRM_1658731574]=" + EventTitle;

                            //// update the record in bitrix server

                            if (!string.IsNullOrEmpty(url))
                            {

                                if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadid, url) == "Success")

                                {
                               
                                    UtilMethods.WriteLogs(item.ID.ToString());
                                    message = "Success";
                                }
                                else
                                {

                                    FB_Master_Data objFB_Master_Data = new FB_Master_Data();
                                    objFB_Master_Data = objFacebooklAdsAction.GetFB_Master_DatabyId(item.ID);

                                    objFB_Master_Data.StatusCurrent = "Error come while update bumdel in Lead";
                                    objFacebooklAdsAction.UpdateFB_Master_Data(objFB_Master_Data);

                                    message = "Success";

                                }
                            }
                            else if (string.IsNullOrEmpty(url))
                            {

                                FB_Master_Data objFB_Master_Data = new FB_Master_Data();
                                objFB_Master_Data = objFacebooklAdsAction.GetFB_Master_DatabyId(item.ID);
                                objFB_Master_Data.StatusCurrent = "null id  bumdel in Lead";
                                objFacebooklAdsAction.UpdateFB_Master_Data(objFB_Master_Data);

                                message = "Success";
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("UpdatebundelInLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }


    }
}