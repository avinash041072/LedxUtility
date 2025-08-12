using Bitrix.Lib;
using LedxApp.Business;
using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ledx.WindowsService.Bitrix
{
    public class LeadsWSAction
    {

        public string AddLead()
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

        public string AddEvenstinLeadData()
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

                                    string finaleventids = item.EventId + ",";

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
                lstRegisteredUser = objRegisteredUserAction.GetAllAlreadyExitsBitrixDataForUpdateinLead(20);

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
                                        objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                        objRegisteredUserNew.Status_Check = "Record Update in bitrix server while update Lead";
                                        objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);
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
                lstRegisteredUser = objRegisteredUserAction.GetAllupdateUtmDatainLead(50);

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
                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "Record utm Update in bitrix server";
                                     objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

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


                            if ((item.City != "Not Available"))
                            {
                                url = url + "&fields[UF_CRM_1633673114]=" + item.City;
                            }

                            if ((item.College != "Not Available"))
                            {
                                url = url + "&fields[ UF_CRM_1633607832]=" + item.College;
                               // url = url + "&fields[UF_CRM_1634110098]=" + item.College;
                              
                            }


                            //// update the record in bitrix server
                            ///

                            if (!string.IsNullOrEmpty(url))
                            {

                                if (objLeadMethods.UpdateDynamicLeaddata((int)item.BitrixLeadId, url) == "Success")

                                {
                                    RegisteredUser objRegisteredUserNew = new RegisteredUser();
                                    objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    objRegisteredUserNew.Status_Check = "Record collage Update in bitrix server while update Lead";
                                    objRegisteredUserNew.BitrixLeadUpdate = false;
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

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
    }
}
