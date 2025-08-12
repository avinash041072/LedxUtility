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
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;

namespace LedxApp.WebApi.Controllers
{
    public class BitrixController : ApiController
    {

        [HttpGet]
        //[Route("api/test/SyncPaidUserbyModel")]

        public string BitrixHandler(string Data)
        {
            //    clientid =   local.62667533b92371.12589527
            //      client sec=    aUys9H4R5urmJgidOYZ9FTgSraSn7lmDdf26xZktgQxMHlGy5Q
            Data = "testas";

            return Data;

        }
        [HttpGet]
        //[Route("api/test/SyncPaidUserbyModel")]

        public string BitrixInstall()
        {

            string bitrix_url = "https://b24-4denxr.bitrix24.in/";


            string client_id = "local.62667533b92371.12589527";
            string redirect_uri = "http://lxapi.ledx.digital/api/Bitrix/BitrixHandler";

            //$code_url = $bitrix_url.'oauth/authorize/?client_id='.$client_id.'&response_type=code&redirect_uri= '.$redirect_uri;


            string url = bitrix_url + "oauth/authorize/?client_id=" + client_id + "&response_type=code&redirect_uri=" + redirect_uri;




            WebAPIUtil.WriteAPILogs("Base Url: " + url);
            string responcemessage = "";
            //  header("location:".$code_url);

            responcemessage = GrtUrl(url);

            var request = (HttpWebRequest)HttpWebRequest.Create(url);
            request.Method = "POST";
            request.AllowAutoRedirect = true;
            request.ContentType = "application/x-www-form-urlencoded";
            var response = request.GetResponse();
            // return response.ResponseUri.AbsoluteUri.ToString();
            responcemessage = response.ResponseUri.AbsoluteUri;

            return responcemessage;



        }

        public string GrtUrl(string url)
        {

            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
            webRequest.AllowAutoRedirect = false;  // IMPORTANT
            string uriString = "";
            webRequest.Timeout = 10000;           // timeout 10s
            webRequest.Method = "HEAD";
            // Get the response ...
            HttpWebResponse webResponse;
            using (webResponse = (HttpWebResponse)webRequest.GetResponse())
            {
                // Now look to see if it's a redirect
                if ((int)webResponse.StatusCode >= 300 &&
                    (int)webResponse.StatusCode <= 399)
                {
                    uriString = webResponse.Headers["Location"];
                    Console.WriteLine("Redirect to " + uriString ?? "NULL");
                    webResponse.Close(); // don't forget to close it - or bad things happen
                }



            }

            //WebAPIUtil.WriteAPILogs("Redirect Url: " + uriString);
            return uriString;
        }


        [HttpPost]
        [Route("api/Bitrix/SyncRegisteredUsersToBitrix")]
        public HttpResponseMessage PostSyncRegisteredUsersToBitrix(string Token)

        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();

            try
            {

                if (string.IsNullOrEmpty(Token))
                {
                    objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", "Token is not valid", "");
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                }
                string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                {
                    string Addresult = AddContact();
                   if (Addresult != "Success")
                    {
                        objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", Addresult, "");
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Addresult);

                    }
                }

                else
                    {
                        objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", "Token is not valid", "");
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                    }

            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("SyncRegisteredUsersToBitrix" + message + "");
                objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", message, "");
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }

            return Request.CreateResponse(HttpStatusCode.OK, "Records addedd successfully");

        }

        public string AddContact()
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
                    objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", "Error: ", "No record Found");
                    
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
                                objRegisteredUser.Status_Check = "Error while update record in bitrix server";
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

                return  "Error" ;
            }

            return message;

        }

        [HttpPost]
        [Route("api/Bitrix/SyncUpdateRegisteredUsersToBitrix")]
        public HttpResponseMessage PostSyncUpdateRegisteredUsersToBitrix(string Token)

        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();

            try
            {

                if (string.IsNullOrEmpty(Token))
                {
                    objErrorLogAction.SetErrorLog("SyncUpdateRegisteredUsersToBitrix", "Token is not valid", "");
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                }
                string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                {
                    string Updateresult = UpdateBitrixContact();
                    if (Updateresult != "Success")
                    {
                        objErrorLogAction.SetErrorLog("SyncUpdateRegisteredUsersToBitrix", Updateresult, "");
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Updateresult);

                    }
                }

                else
                {
                    objErrorLogAction.SetErrorLog("SyncRegisteredUsersToBitrix", "Token is not valid", "");
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                }

            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("SyncUpdateRegisteredUsersToBitrix" + message + "");
                objErrorLogAction.SetErrorLog("SyncUpdateRegisteredUsersToBitrix", message, "");
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }

            return Request.CreateResponse(HttpStatusCode.OK, "Records addedd successfully");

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
                lstRegisteredUser = objRegisteredUserAction.GetAllRegistered_UsersDataForUpdateinContact(10);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    objErrorLogAction.SetErrorLog("SyncUpdateRegisteredUsersToBitrix", "Error: ", "No record Found");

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
                                objRegisteredUser.BitrixUpdate = false;
                                objRegisteredUser.Status_Check = "Error while update record in bitrix server";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                            }
                            else
                            {
                                //// update the record in Registered_Users table

                                RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                objRegisteredUserNew.BitrixUpdate = false;
                                objRegisteredUserNew.Status_Check = "Record Update in bitrix server while Update";
                                objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                                message = "Success";
                            }
                        }
                        

                    }
                }
            }
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("SyncUpdateRegisteredUsersToBitrix", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }

        [HttpPost]
        [Route("api/Bitrix/SyncLeadDataToBitrix")]
        public HttpResponseMessage PostSyncLeadDataToBitrix(string Token)

        {
            ErrorLogAction objErrorLogAction = new ErrorLogAction();

            try
            {

                if (string.IsNullOrEmpty(Token))
                {
                    objErrorLogAction.SetErrorLog("SyncLeadDataToBitrix", "Token is not valid", "");
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                }
                string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

                if (strtoken.ToString() == Token.ToString() && (!string.IsNullOrEmpty(Token.ToString())))
                {
                    string Addresult = AddbitrixLeadData();
                    if (Addresult != "Success")
                    {
                        objErrorLogAction.SetErrorLog("SyncLeadDataToBitrix", Addresult, "");
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Addresult);

                    }
                }

                else
                {
                    objErrorLogAction.SetErrorLog("SyncLeadDataToBitrix", "Token is not valid", "");
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, " Token is not valid");
                }

            }
            catch (Exception ex)
            {
                string message = ex.Message.ToString();
                WebAPIUtil.WriteAPILogs("SyncLeadDataToBitrix" + message + "");
                objErrorLogAction.SetErrorLog("SyncLeadDataToBitrix", message, "");
                return Request.CreateErrorResponse(HttpStatusCode.NotFound, message);
            }

            return Request.CreateResponse(HttpStatusCode.OK, "Records addedd successfully");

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
                lstRegisteredUser = objRegisteredUserAction.GetAllRegisteredUsersDataForAddinLead(1);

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
            catch (Exception ex)
            {
                objErrorLogAction.SetErrorLog("AddLead", "Error: ", ex.Message);

                return "Error";
            }

            return message;

        }


    }
}
