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
using System.Threading.Tasks;

namespace Bitrix.Lib
{
    public class LeadMethods
    {
        public int AddLead(RegisteredUser objRegisteredUser)
        {
            int bitridId = 0;

            BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMAddLead", typeof(System.String)).ToString();

            try
            {
                //if (objRegisteredUser.City == "Not Available")
                //{
                //    objBitrixContactModel.city = "";
                //}
                //else
                //{
                //    objBitrixContactModel.city = objRegisteredUser.City;
                //}
                objBitrixContactModel.gender = string.Empty;
                objBitrixContactModel.contactType = BitrixFieldValues.CONTACTTYPE;
                objBitrixContactModel.userId = objRegisteredUser.UserId.ToString();
                objBitrixContactModel.city = objRegisteredUser.City == "Not Available" ? "" : objRegisteredUser.City;
                objBitrixContactModel.registrationDate = objRegisteredUser.RegistrationDate.ToString();
                objBitrixContactModel.displayName = objRegisteredUser.DisplayName == "Not Available" ? "" : objRegisteredUser.DisplayName;
                objBitrixContactModel.dob = objRegisteredUser.DOB.ToString();
                objBitrixContactModel.phone = objRegisteredUser.MobileNo == "Not Available" ? "" : objRegisteredUser.MobileNo;
                objBitrixContactModel.email = objRegisteredUser.UserEmail == "Not Available" ? "" : objRegisteredUser.UserEmail;
                objBitrixContactModel.UtmSource = objRegisteredUser.UtmSource;
                objBitrixContactModel.UtmCampaign = objRegisteredUser.UtmCampaign;
                objBitrixContactModel.UtmMedium = objRegisteredUser.UtmMedium;
                objBitrixContactModel.UtmId = objRegisteredUser.UtmId;

                if (objRegisteredUser.Gender != null && objRegisteredUser.Gender != "Not Available")
                {
                    if (objRegisteredUser.Gender.ToUpper().Equals("MALE"))
                        objBitrixContactModel.gender = BitrixFieldValues.LeadMALE;
                    else if (objRegisteredUser.Gender.ToUpper().Equals("FEMALE"))
                        objBitrixContactModel.gender = BitrixFieldValues.LeadFEMALE;
                    //else if (valueToUpdate.Equals("Transander"))
                    //    intBitrixValue = BitrixFieldValues.FEMALE;
                }
                objBitrixContactModel.intuserId = objRegisteredUser.UserId;

                string PursuingYear = string.Empty;
                if (objRegisteredUser.PursuingYear.Trim().Equals("1st Year"))
                    PursuingYear = BitrixFieldValues.IYear;
                else if (objRegisteredUser.PursuingYear.Trim().Equals("2nd Year"))
                    PursuingYear = BitrixFieldValues.IIYear;
                if (objRegisteredUser.PursuingYear.Trim().Equals("3rd Year"))
                    PursuingYear = BitrixFieldValues.IIIYear;
                else if (objRegisteredUser.PursuingYear.Trim().Equals("4th Year"))
                    PursuingYear = BitrixFieldValues.IV;
                else if (objRegisteredUser.PursuingYear.Trim().Equals("5th Year"))
                    PursuingYear = BitrixFieldValues.FinalYear;
                else if (objRegisteredUser.PursuingYear.Trim().Equals("Graduate"))
                    PursuingYear = BitrixFieldValues.GraduatePY;
                else if (objRegisteredUser.PursuingYear.Trim().Equals("12th Class"))
                    PursuingYear = BitrixFieldValues.Twelveth;
                else if (objRegisteredUser.PursuingYear.Trim().Equals("11th Class"))
                    PursuingYear = BitrixFieldValues.Eleventhpy;
                else if ((objRegisteredUser.PursuingYear.Trim().Equals("Others")) || (objRegisteredUser.PursuingYear.Trim().Equals("Other")))
                    PursuingYear = BitrixFieldValues.Others;
                else if (objRegisteredUser.PursuingYear.Trim().Equals("Post Graduation"))
                    PursuingYear = BitrixFieldValues.PostGraduation;
                else if (objRegisteredUser.PursuingYear.Trim().Equals("PHD Candidate"))
                    PursuingYear = BitrixFieldValues.PHDCandidate;
                else if (objRegisteredUser.PursuingYear.Trim().Equals("Professional"))
                    PursuingYear = BitrixFieldValues.Professional;


                var data = new
                {
                    fields = new
                    {

                        TITLE = objBitrixContactModel.displayName,                  //[Lead Name],
                        NAME = objBitrixContactModel.displayName,                   //[DisplayName],
                        STATUS_ID = 1,

                        // live 
                        UF_CRM_1636614176 = objBitrixContactModel.userId,                   //user id
                        UF_CRM_1650632617150 = objBitrixContactModel.gender,                // Gender
                        UF_CRM_1633673114 = objBitrixContactModel.city,                      // city
                        UF_CRM_1652264674 = objBitrixContactModel.registrationDate,      //registration date   

                        //ASSIGNED_BY_ID = 12,      // rsponsible   to be confirm
                        SOURCE_ID = "WEB",         //    
                        OPENED = "Y",               //    
                        BIRTHDATE = objBitrixContactModel.dob,       //[DOB],
                        UF_CRM_1636616157 = objBitrixContactModel.UtmSource,
                        UF_CRM_1636616184 = objBitrixContactModel.UtmMedium,
                        UF_CRM_1636616206 = objBitrixContactModel.UtmCampaign,
                        UF_CRM_1638356047 = objBitrixContactModel.UtmId,

                        UF_CRM_1652422349 = objBitrixContactModel.intuserId,// new user id int val
                        //TYPE_ID = objBitrixContactModel.contactType,                // Customer to be confirm
                         UF_CRM_1658129438798 = PursuingYear,    //PursuingYear

                        PHONE = new List<PHONE>() { new PHONE() { VALUE_TYPE = "WORK", TYPE_ID = "PHONE", VALUE = objBitrixContactModel.phone } }.ToArray(),  //[MobileNo],
                        EMAIL = new List<EMAIL>() { new EMAIL() { VALUE_TYPE = "WORK", TYPE_ID = "EMAIL", VALUE = objBitrixContactModel.email } }.ToArray()  //[UserEmail],

                      

                        //--[LastActiveDate], 
                        //--[IsPaid], 
                        //--[CertificateSent], 
                        //--[UserType], 
                        //--[Address], 
                        //--[Program],-
                        //--[PursuingYearStudies], 
                        //--[Organization], 
                        //--[College], 
                        //--[AreadOfInterest], 
                        //--[InternalSource],
                        //--[ExternalSource],
                        //--[Source], 
                        //--[SourceInfo],
                        //--[YearOfAttempt], 
                        //--[ScoreRange],
                        //--[AIRRange], 
                        //--[Domicile],


                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return bitridId;
        }

        public string UpdateLead(RegisteredUser objRegisteredUser)
        {
            int bitridId = 0;

            BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMUpdateLead", typeof(System.String)).ToString();

            try
            {
                objBitrixContactModel.gender = string.Empty;
                objBitrixContactModel.contactType = BitrixFieldValues.CONTACTTYPE;
                objBitrixContactModel.userId = objRegisteredUser.UserId.ToString();
                objBitrixContactModel.city = objRegisteredUser.City == "Not Available" ? "" : objRegisteredUser.City;
                objBitrixContactModel.registrationDate = objRegisteredUser.RegistrationDate.ToString();
                objBitrixContactModel.displayName = objRegisteredUser.DisplayName == "Not Available" ? "" : objRegisteredUser.DisplayName;
                objBitrixContactModel.dob = objRegisteredUser.DOB.ToString();
                objBitrixContactModel.phone = objRegisteredUser.MobileNo == "Not Available" ? "" : objRegisteredUser.MobileNo;
                objBitrixContactModel.email = objRegisteredUser.UserEmail == "Not Available" ? "" : objRegisteredUser.UserEmail;
                objBitrixContactModel.UtmSource = objRegisteredUser.UtmSource;
                objBitrixContactModel.UtmCampaign = objRegisteredUser.UtmCampaign;
                objBitrixContactModel.UtmMedium = objRegisteredUser.UtmMedium;
                objBitrixContactModel.UtmId = objRegisteredUser.UtmId;
                objBitrixContactModel.BitrixLeadId = objRegisteredUser.BitrixLeadId;
                //-----

                if (objRegisteredUser.Gender != null && objRegisteredUser.Gender != "Not Available")
                {
                    if (objRegisteredUser.Gender.Equals("Male"))
                        objBitrixContactModel.gender = BitrixFieldValues.LeadMALE;
                    else if (objRegisteredUser.Gender.Equals("Female"))
                        objBitrixContactModel.gender = BitrixFieldValues.LeadFEMALE;
                    //else if (valueToUpdate.Equals("Transander"))
                    //    intBitrixValue = BitrixFieldValues.FEMALE;
                }

                objBitrixContactModel.intuserId = objRegisteredUser.UserId;


                var data = new
                {
                    id = objRegisteredUser.BitrixLeadId,
                    fields = new
                    {

                        // live 
                        //UF_CRM_1636614176 = objBitrixContactModel.userId,                   //user id
                        //// live 
                        //TITLE = objBitrixContactModel.displayName,                  //[Lead Name],
                        //NAME = objBitrixContactModel.displayName,                   //[DisplayName],
                        //STATUS_ID = 1,

                        // live 

                        UF_CRM_1650632617150 = objBitrixContactModel.gender,                // Gender
                        UF_CRM_1633673114 = objBitrixContactModel.city,                      // city
                        UF_CRM_1652264674 = objBitrixContactModel.registrationDate,      //registration date   

                        //ASSIGNED_BY_ID = 12,      // rsponsible   to be confirm
                        SOURCE_ID = "WEB",         //    
                        OPENED = "Y",               //    
                        BIRTHDATE = objBitrixContactModel.dob,       //[DOB],
                        //UF_CRM_1636616157 = objBitrixContactModel.UtmSource,
                        //UF_CRM_1636616184 = objBitrixContactModel.UtmMedium,
                        //UF_CRM_1636616206 = objBitrixContactModel.UtmCampaign,
                        //UF_CRM_1638356047 = objBitrixContactModel.UtmId,

                        UF_CRM_1652422349 = objBitrixContactModel.intuserId,// new user id int val

                        //TYPE_ID = objBitrixContactModel.contactType,                // Customer to be confirm


                        //PHONE = new List<PHONE>() { new PHONE() { VALUE_TYPE = "WORK", TYPE_ID = "PHONE", VALUE = objBitrixContactModel.phone } }.ToArray(),  //[MobileNo],
                        //EMAIL = new List<EMAIL>() { new EMAIL() { VALUE_TYPE = "WORK", TYPE_ID = "EMAIL", VALUE = objBitrixContactModel.email } }.ToArray()  //[UserEmail],

                        //--[LastActiveDate], 
                        //--[IsPaid], 
                        //--[CertificateSent], 
                        //--[UserType], 
                        //--[Address], 
                        //--[Program],-
                        //--[PursuingYearStudies], 
                        //--[Organization], 
                        //--[College], 
                        //--[AreadOfInterest], 
                        //--[InternalSource],
                        //--[ExternalSource],
                        //--[Source], 
                        //--[SourceInfo],
                        //--[YearOfAttempt], 
                        //--[ScoreRange],
                        //--[AIRRange], 
                        //--[Domicile],


                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return "Success";
        }

        public string GetLeadByEmail(string email)
        {


            string baseURL = new AppSettingsReader().GetValue("CRMListLead", typeof(System.String)).ToString();


            baseURL += "?filter[EMAIL]=" + email;

            int bitrixid = 0;
            string records = string.Empty;
            //List<BitrixLead> lstBitrixLead = new List<BitrixLead>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Clear();
                //Define request data format
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                if (Res.IsSuccessStatusCode)
                {
                    var Res2 = client.GetStringAsync(baseURL).Result;

                    JObject obj = JObject.Parse(Res2);
                    //bitrixid = (int)obj.SelectToken("result[0].ID");

                    bitrixid = (Int32)obj["total"];

                    if (bitrixid == 0)
                    {
                        records = bitrixid + "," + "0";
                    }
                    else if (bitrixid == 1)
                    {
                        int bitrixleadid = (int)obj.SelectToken("result[0].ID");
                        records = bitrixid + "," + bitrixleadid;
                    }
                    else if (bitrixid > 1)
                    {

                        records = bitrixid + "," + "0";
                    }

                }

            }

            return records;
        }

        private int PostToAPI(string url, object data)
        {
            int bitrixId = 0;
            try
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
                bitrixId = (Int32)obj["result"];
                //result = "Success";
            }
            catch (Exception ex)
            {
                string errormessage = ex.Message;
                throw;
            }

            return bitrixId;
        }

        public int GetLeadByUserid(int userid)
        {

            //https://ledx-law.bitrix24.in/rest/136/349wz7zvbu7rbuos/crm.lead.list.json?filter[UF_CRM_1636614176]=19462

            string baseURL = new AppSettingsReader().GetValue("CRMListLead", typeof(System.String)).ToString();


            baseURL += "?filter[UF_CRM_1636614176]=" + userid;

            int bitrixleadcount = 0;
            //List<BitrixLead> lstBitrixLead = new List<BitrixLead>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Clear();
                //Define request data format
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                if (Res.IsSuccessStatusCode)
                {
                    var Res2 = client.GetStringAsync(baseURL).Result;

                    JObject obj = JObject.Parse(Res2);
                    //bitrixid = (int)obj.SelectToken("result[0].ID");

                    bitrixleadcount = (Int32)obj["total"];
                }
            }

            return bitrixleadcount;
        }

        public string UpdateLeadwhileAdd(RegisteredUser objRegisteredUser)
        {
            int bitridId = 0;

            BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMUpdateLead", typeof(System.String)).ToString();

            try
            {

                objBitrixContactModel.userId = objRegisteredUser.UserId.ToString();
                objBitrixContactModel.registrationDate = objRegisteredUser.RegistrationDate.ToString();

                objBitrixContactModel.intuserId = objRegisteredUser.UserId;


                var data = new
                {
                    id = objRegisteredUser.BitrixLeadId,
                    fields = new
                    {

                        // live 
                        UF_CRM_1636614176 = objBitrixContactModel.userId,                   //user id

                        UF_CRM_1652264674 = objBitrixContactModel.registrationDate,      //registration date   


                        SOURCE_ID = "WEB",         //    


                        UF_CRM_1652422349 = objBitrixContactModel.intuserId,// new user id int val



                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return "Success";
        }

        public string GetLeadBybitrixleadidid(int bitrixleadid)
        {

            string eventrecords = string.Empty;
            
            string baseURL = new AppSettingsReader().GetValue("CRMListLead", typeof(System.String)).ToString();
            string Addurl = "&select[value1]=TITLE&select[value2]=NAME&select[value3]=UF_CRM_1653995143";

            baseURL += "?filter[ID]=" + bitrixleadid + Addurl;


        //https://ledx-law.bitrix24.in/rest/136/wz47dp9r36ef52fl/crm.lead.list.json?filter[ID]=136&select[value1]=TITLE&select[value2]=NAME&select[value3]=UF_CRM_1653995143



            int bitrixid = 0;
            //List<BitrixLead> lstBitrixLead = new List<BitrixLead>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Clear();
                //Define request data format
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                if (Res.IsSuccessStatusCode)
                {
                    var Res2 = client.GetStringAsync(baseURL).Result;

                    JObject obj = JObject.Parse(Res2);

                    // store responce in variable title 

                    bitrixid = (Int32)obj["total"];

                    if (bitrixid == 0)
                    {
                        eventrecords = bitrixid + "|" + "0";
                    }
                    else if (bitrixid == 1)
                    {
                        string eventids = (string)obj.SelectToken("result[0].UF_CRM_1653995143").ToString();
                        eventrecords = bitrixid + "|" + eventids;
                    }
                    else if (bitrixid > 1)
                    {

                        eventrecords = bitrixid + "|" + "0";
                    }
                }
            }

            return eventrecords;

        }

        public string UpdateEventinLead(int bitrixleadid, string eventIds)
        {
            int bitridId = 0;

            BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMUpdateLead", typeof(System.String)).ToString();

            try
            {

                var data = new
                {
                    id = bitrixleadid,
                    fields = new
                    {
                        UF_CRM_1653995143 = eventIds, // Eventid val
                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return "Success";
        }

        public string GetLeadByPhone(string Phone)
        {

            string baseURL = new AppSettingsReader().GetValue("CRMListLead", typeof(System.String)).ToString();

            baseURL += "?filter[PHONE]=" + Phone;

            int bitrixid = 0;
            string records = string.Empty;
            //List<BitrixLead> lstBitrixLead = new List<BitrixLead>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Clear();
                //Define request data format
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                if (Res.IsSuccessStatusCode)
                {
                    var Res2 = client.GetStringAsync(baseURL).Result;

                    JObject obj = JObject.Parse(Res2);
                    //bitrixid = (int)obj.SelectToken("result[0].ID");

                    bitrixid = (Int32)obj["total"];

                    if (bitrixid == 0)
                    {
                        records = bitrixid + "|" + "0" + "|" + "Phone no. not found";
                    }
                    else if (bitrixid == 1)
                    {
                        int bitrixleadid = (int)obj.SelectToken("result[0].ID");
                        records = bitrixid + "|" + bitrixleadid + "|" + "Phone found";
                    }
                    else if (bitrixid > 1)
                    {

                        records = bitrixid + "|" + "0" + "|" + "Muiltiple phone no found";
                    }

                }

            }

            return records;
        }

        public string UpdateLeadcomment(TataInbound objTataInbound, int leadid)
        {
            int bitridId = 0;

            BitrixcommentModel objBitrixcommentModel = new BitrixcommentModel();
            string baseURL = new AppSettingsReader().GetValue("CRMLeadComment", typeof(System.String)).ToString();

            try
            {
                objBitrixcommentModel.comment = ("Inbound") + " " +  (objTataInbound.Recording == null ? "" : objTataInbound.Recording) + " " +
                                                (objTataInbound.CallDateTime == null ? null : objTataInbound.CallDateTime).ToString() + " " +
                                                (objTataInbound.AnsweredByAgent == null ? "" : objTataInbound.AnsweredByAgent) 
                                                ;

                var data = new
                {

                    fields = new
                    {
                        ENTITY_ID = leadid,
                        ENTITY_TYPE = "lead",
                        COMMENT = objBitrixcommentModel.comment,      //lead comment  
                    }
                    ,
                    //@params = new
                    //{
                    //    REGISTER_SONET_EVENT = "Y"
                    //}
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return "Success";
        }


        public string UpdateLeadPhone(int bitrixleadid, string phoneMumber)
        {
            int bitridId = 0;

            //BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMUpdateLead", typeof(System.String)).ToString();

            try
            {
                var data = new
                {
                    id = bitrixleadid,
                    fields = new
                    {
                        PHONE = new List<PHONE>() { new PHONE() { VALUE_TYPE = "WORK", TYPE_ID = "PHONE", VALUE = phoneMumber } }.ToArray(),  //[MobileNo],
                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return "Success";
        }

        public string UpdateLeaOutBoundcomment(TataOutbound objTataOutbound, int leadid)
        {
            int bitridId = 0;

            BitrixcommentModel objBitrixcommentModel = new BitrixcommentModel();
            string baseURL = new AppSettingsReader().GetValue("CRMLeadComment", typeof(System.String)).ToString();

            try
            {
                objBitrixcommentModel.comment = ("Outbound") + " " + ( objTataOutbound.Recording == null ? "" : objTataOutbound.Recording) + " " +
                                                (objTataOutbound.CallDateTime == null ? null : objTataOutbound.CallDateTime).ToString() + " " +
                                                (objTataOutbound.AgentName == null ? "" : objTataOutbound.AgentName)
                                                ;

                var data = new
                {

                    fields = new
                    {
                        ENTITY_ID = leadid,
                        ENTITY_TYPE = "lead",
                        COMMENT = objBitrixcommentModel.comment,      //lead comment  
                    }
                    ,
                    //@params = new
                    //{
                    //    REGISTER_SONET_EVENT = "Y"
                    //}
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return "Success";
        }

        public string GetAllLeadDataByBitrixleadid(int bitrixleadid)
        {

            string Leadrecords = string.Empty;

            string baseURL = new AppSettingsReader().GetValue("CRMListLead", typeof(System.String)).ToString();
            string Addurl = "&select[value1]=TITLE&select[value2]=NAME&select[value3]=UF_CRM_1650632617150" +
                            "&select[value4]=UF_CRM_1633673114&select[value5]=UF_CRM_1652264674" +
                            "&select[value6]=SOURCE_ID&select[value7]=BIRTHDATE&select[value8]=UF_CRM_1636616157" +
                            "&select[value9]=UF_CRM_1636616184&select[value10]=UF_CRM_1636616206&select[value11]=UF_CRM_1638356047" +
                            "&select[value12]=UF_CRM_1652422349&select[value13]=PHONE&select[value14]=EMAIL&select[value15]=ID";

            baseURL += "?filter[ID]=" + bitrixleadid + Addurl;
            try
            {
                int bitrixid = 0;
               
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseURL);
                    client.DefaultRequestHeaders.Clear();
                    //Define request data format
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                    if (Res.IsSuccessStatusCode)
                    {
                        var Res2 = client.GetStringAsync(baseURL).Result;

                        JObject obj = JObject.Parse(Res2);

                        // store responce in variable title 

                        bitrixid = (Int32)obj["total"];

                        if (bitrixid == 0)
                        {
                            Leadrecords = bitrixid + "|" + "0";
                        }
                        else if (bitrixid == 1)
                        {
                            string PHONE = "";
                            string EMAIL = "";
                            string TITLE = (string)obj.SelectToken("result[0].TITLE").ToString();
                            string NAME = (string)obj.SelectToken("result[0].NAME").ToString();

                            string Gender = (string)obj.SelectToken("result[0].UF_CRM_1650632617150 ").ToString();
                            string city = (string)obj.SelectToken("result[0].UF_CRM_1633673114").ToString();
                            string registrationdate = (string)obj.SelectToken("result[0].UF_CRM_1652264674").ToString();
                            string SOURCE_ID = (string)obj.SelectToken("result[0].SOURCE_ID").ToString();
                            string BIRTHDATE = (string)obj.SelectToken("result[0].BIRTHDATE").ToString();
                            string UtmSource = (string)obj.SelectToken("result[0].UF_CRM_1636616157").ToString();
                            string UtmMedium = (string)obj.SelectToken("result[0].UF_CRM_1636616184").ToString();
                            string UtmCampaign = (string)obj.SelectToken("result[0].UF_CRM_1636616206").ToString();
                            string UtmId = (string)obj.SelectToken("result[0].UF_CRM_1638356047").ToString();
                            string newuserid = (string)obj.SelectToken("result[0].UF_CRM_1652422349").ToString();
                            if (obj.SelectToken("result[0].PHONE[0].VALUE") != null) { PHONE = (string)obj.SelectToken("result[0].PHONE[0].VALUE").ToString(); }
                            if (obj.SelectToken("result[0].EMAIL[0].VALUE") != null) { EMAIL = (string)obj.SelectToken("result[0].EMAIL[0].VALUE").ToString(); }

                            string ID = (string)obj.SelectToken("result[0].ID").ToString();

                            Leadrecords = bitrixid + "|" + TITLE + "|" + NAME + "|" + Gender + "|" + city + "|" + registrationdate + "|" + SOURCE_ID + "|" +
                                BIRTHDATE + "|" + UtmSource + "|" + UtmMedium + "|" + UtmCampaign + "|" + UtmId + "|" + newuserid + "|" + PHONE + "|" + EMAIL + "|" + ID;

                            
                        }
                        else if (bitrixid > 1)
                        {

                            Leadrecords = bitrixid + "|" + "0";
                        }
                    }
                }
            }
            catch {

            }
            return Leadrecords;

        }


        public string UpdateDynamicLeaddata(int bitrixleadid, string url)
        {
           
            string baseURL = new AppSettingsReader().GetValue("CRMUpdateLead", typeof(System.String)).ToString();
  
            try
            {
                string updateurl = baseURL + "?id="+ bitrixleadid + url + "&params[REGISTER_SONET_EVENT]=Y";

                WebRequest request = HttpWebRequest.Create(updateurl);
                WebResponse response = request.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream());
                string responseStr = reader.ReadToEnd();

             
            }
            catch
            {

                return "Error";

            }
                return "Success";
            }

        public string GetLeadByPhoneselectvalue(string Phone)
        {

            string baseURL = new AppSettingsReader().GetValue("CRMListLead", typeof(System.String)).ToString();
            string Addurl = "&select[value1]=TITLE&select[value2]=NAME&select[value3]=UF_CRM_1652422349" +
                           "&select[value4]=ID&select[value5]=PHONE";

            baseURL += "?filter[PHONE]=" + Phone + Addurl;

            int bitrixid = 0;
            string records = string.Empty;
            //List<BitrixLead> lstBitrixLead = new List<BitrixLead>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Clear();
                //Define request data format
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                if (Res.IsSuccessStatusCode)
                {
                    var Res2 = client.GetStringAsync(baseURL).Result;

                    JObject obj = JObject.Parse(Res2);
                    //bitrixid = (int)obj.SelectToken("result[0].ID");

                    bitrixid = (Int32)obj["total"];

                    if (bitrixid == 0)
                    {
                        records = bitrixid + "|" + "0" + "|" + "0" + "|" + "Phone no. not found";
                    }
                    else if (bitrixid == 1)
                    {
                        int bitrixleadid = (int)obj.SelectToken("result[0].ID");
                        int userid = (int)obj.SelectToken("result[0].UF_CRM_1652422349");
                        records = bitrixid + "|" + bitrixleadid + "|" + userid + "|" + "Phone found";
                    }
                    else if (bitrixid > 1)
                    {

                        records = bitrixid + "|" + "0" + "|" + "0" + "|" + "Muiltiple phone no found";
                    }

                }

            }

            return records;
        }


        public int AddLeadNew(RegisteredUser objRegisteredUser)
        {
            int bitridId = 0;

            BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMAddLead", typeof(System.String)).ToString();

            try
            {
               
                objBitrixContactModel.gender = string.Empty;
                objBitrixContactModel.contactType = BitrixFieldValues.CONTACTTYPE;
                objBitrixContactModel.userId = objRegisteredUser.UserId.ToString();
                objBitrixContactModel.city = objRegisteredUser.City == "Not Available" ? "" : objRegisteredUser.City;
                objBitrixContactModel.registrationDate = objRegisteredUser.RegistrationDate.ToString();
                objBitrixContactModel.displayName = objRegisteredUser.DisplayName == "Not Available" ? "" : objRegisteredUser.DisplayName;
                objBitrixContactModel.dob = objRegisteredUser.DOB.ToString();
                objBitrixContactModel.phone = objRegisteredUser.MobileNo == "Not Available" ? "" : objRegisteredUser.MobileNo;
                objBitrixContactModel.email = objRegisteredUser.UserEmail == "Not Available" ? "" : objRegisteredUser.UserEmail;
                objBitrixContactModel.UtmSource = objRegisteredUser.UtmSource;
                objBitrixContactModel.UtmCampaign = objRegisteredUser.UtmCampaign;
                objBitrixContactModel.UtmMedium = objRegisteredUser.UtmMedium;
                objBitrixContactModel.UtmId = objRegisteredUser.UtmId;

                if (objRegisteredUser.Gender != null && objRegisteredUser.Gender != "Not Available")
                {
                    if (objRegisteredUser.Gender.ToUpper().Equals("MALE"))
                        objBitrixContactModel.gender = BitrixFieldValues.LeadMALE;
                    else if (objRegisteredUser.Gender.ToUpper().Equals("FEMALE"))
                        objBitrixContactModel.gender = BitrixFieldValues.LeadFEMALE;
                    
                }
                objBitrixContactModel.intuserId = objRegisteredUser.UserId;

                var data = new
                {
                    fields = new
                    {

                        TITLE = objBitrixContactModel.displayName,                  //[Lead Name],
                        NAME = objBitrixContactModel.displayName,                   //[DisplayName],
                        STATUS_ID = 1,

                        //live
                        UF_CRM_1636614176 = objBitrixContactModel.userId,                   //user id
                        UF_CRM_1650632617150 = objBitrixContactModel.gender,                // Gender
                        UF_CRM_1633673114 = objBitrixContactModel.city,                      // city
                        UF_CRM_1652264674 = objBitrixContactModel.registrationDate,      //registration date   


                        SOURCE_ID = "WEB",         //    
                        OPENED = "Y",               //    
                        BIRTHDATE = objBitrixContactModel.dob,       //[DOB],
                        UF_CRM_1636616157 = objBitrixContactModel.UtmSource,
                        UF_CRM_1636616184 = objBitrixContactModel.UtmMedium,
                        UF_CRM_1636616206 = objBitrixContactModel.UtmCampaign,
                        UF_CRM_1638356047 = objBitrixContactModel.UtmId,

                        UF_CRM_1652422349 = objBitrixContactModel.intuserId,// new user id int val
                        


                        PHONE = new List<PHONE>() { new PHONE() { VALUE_TYPE = "WORK", TYPE_ID = "PHONE", VALUE = objBitrixContactModel.phone } }.ToArray(),  //[MobileNo],
                        EMAIL = new List<EMAIL>() { new EMAIL() { VALUE_TYPE = "WORK", TYPE_ID = "EMAIL", VALUE = objBitrixContactModel.email } }.ToArray()  //[UserEmail],






                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return bitridId;
        }

        public string GetDuplicatedataold(string email)
        {
            string duplicateLeadids = string.Empty;
            string baseURL = new AppSettingsReader().GetValue("CRMFindDuplicate", typeof(System.String)).ToString();
           
            try
            {
                string updateurl = baseURL + "entity_type=LEAD&type=EMAIL&values[0]=" + email;

                WebRequest request = HttpWebRequest.Create(updateurl);
                WebResponse response = request.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream());
                string responseStr = reader.ReadToEnd();
               

                JObject obj = JObject.Parse(responseStr);


                //duplicateLeadids = (string)obj["result"];
              string  duplicateLeadids1 = (string)obj.SelectToken("result[0].LEAD").ToString();

            }
            catch (Exception ex)
            {

                return "Error";

            }
            return duplicateLeadids;
        }

        public string mergeLeaddata(string url)
        {

            string baseURL = new AppSettingsReader().GetValue("CRMMergeData", typeof(System.String)).ToString();

            try
            {
                string updateurl = baseURL + "params[entityTypeId]=1" +  url ;

                //WebRequest request = HttpWebRequest.Create(updateurl);
                //WebResponse response = request.GetResponse();
                //StreamReader reader = new StreamReader(response.GetResponseStream());
                //string responseStr = reader.ReadToEnd();


            }
            catch
            {

                return "Error";

            }
            return "Success";
        }



        public string GetDuplicatedata(string email)
        {
            string duplicateLeadids = string.Empty;
            string baseURL = new AppSettingsReader().GetValue("CRMFindDuplicate", typeof(System.String)).ToString();

            baseURL +=  "entity_type=LEAD&type=EMAIL&values[0]=" + email;
            try
            {
               using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseURL);
                    client.DefaultRequestHeaders.Clear();
                    //Define request data format
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                    if (Res.IsSuccessStatusCode)
                    {
                        var Res2 = client.GetStringAsync(baseURL).Result;

                        JObject obj = JObject.Parse(Res2);

                        // store responce in variable title 

                       JArray leadids = (JArray)obj["result"]["LEAD"];
                        string leadid = string.Empty;
                        foreach (var item in leadids)
                        {
                            leadid = leadid + item + ",";
                        }

                        duplicateLeadids = leadid.Remove(leadid.Length - 1);

                    }
                }
            }
            catch
            {

            }
            return duplicateLeadids;

        }



        public int AddInternalLead(GamingAndGamblingBundleTG objInternalLeadData)
        {
            int bitridId = 0;

            BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMAddLead", typeof(System.String)).ToString();

            try
            {

                objBitrixContactModel.gender = string.Empty;
                //objBitrixContactModel.college = string.Empty;

                objBitrixContactModel.city = objInternalLeadData.City == "Not Available" ? "" : objInternalLeadData.City;
              
                objBitrixContactModel.displayName = objInternalLeadData.Name == "Not Available" ? "" : objInternalLeadData.Name;
                objBitrixContactModel.dob = objInternalLeadData.DOB.ToString();
                objBitrixContactModel.phone = objInternalLeadData.MobileNo == "Not Available" ? "" : objInternalLeadData.MobileNo;
                objBitrixContactModel.email = objInternalLeadData.Email == "Not Available" ? "" : objInternalLeadData.Email;
               

                if (objInternalLeadData.Gender != null && objInternalLeadData.Gender != "Not Available")
                {
                    if (objInternalLeadData.Gender.ToUpper().Equals("MALE"))
                        objBitrixContactModel.gender = BitrixFieldValues.LeadMALE;
                    else if (objInternalLeadData.Gender.ToUpper().Equals("FEMALE"))
                        objBitrixContactModel.gender = BitrixFieldValues.LeadFEMALE;

                }
                

                string PursuingYear = string.Empty;

                if (!string.IsNullOrEmpty(objInternalLeadData.PursuingYear))
                {
                    if (objInternalLeadData.PursuingYear.Trim().Equals("1st Year"))
                        PursuingYear = BitrixFieldValues.IYear;
                    else if (objInternalLeadData.PursuingYear.Trim().Equals("2nd Year"))
                        PursuingYear = BitrixFieldValues.IIYear;
                    if (objInternalLeadData.PursuingYear.Trim().Equals("3rd Year"))
                        PursuingYear = BitrixFieldValues.IIIYear;
                    else if (objInternalLeadData.PursuingYear.Trim().Equals("4th Year"))
                        PursuingYear = BitrixFieldValues.IV;
                    else if (objInternalLeadData.PursuingYear.Trim().Equals("5th Year"))
                        PursuingYear = BitrixFieldValues.FinalYear;
                    else if (objInternalLeadData.PursuingYear.Trim().Equals("Graduate"))
                        PursuingYear = BitrixFieldValues.GraduatePY;
                    else if (objInternalLeadData.PursuingYear.Trim().Equals("12th Class"))
                        PursuingYear = BitrixFieldValues.Twelveth;
                    else if (objInternalLeadData.PursuingYear.Trim().Equals("11th Class"))
                        PursuingYear = BitrixFieldValues.Eleventhpy;
                    else if ((objInternalLeadData.PursuingYear.Trim().Equals("Others")) || (objInternalLeadData.PursuingYear.Trim().Equals("Other")))
                        PursuingYear = BitrixFieldValues.Others;
                    else if (objInternalLeadData.PursuingYear.Trim().Equals("Post Graduation"))
                        PursuingYear = BitrixFieldValues.PostGraduation;
                    else if (objInternalLeadData.PursuingYear.Trim().Equals("PHD Candidate"))
                        PursuingYear = BitrixFieldValues.PHDCandidate;
                    else if (objInternalLeadData.PursuingYear.Trim().Equals("Professional"))
                        PursuingYear = BitrixFieldValues.Professional;
                }

                var data = new
                {
                    fields = new
                    {

                        TITLE = objBitrixContactModel.displayName,                  //[Lead Name],
                        NAME = objBitrixContactModel.displayName,                   //[DisplayName],
                        STATUS_ID = 1,

                        // live 

                        UF_CRM_1650632617150 = objBitrixContactModel.gender,                // Gender
                        UF_CRM_1633673114 = objBitrixContactModel.city,                      // city


                        SOURCE_ID = "UC_B0O3TB",         //    
                        OPENED = "Y",               //    
                        BIRTHDATE = objBitrixContactModel.dob,       //[DOB],
                        UF_CRM_1633607832 = objInternalLeadData.college,
                        UF_CRM_1658731574 = "GamingAndGamblingBundle", // 
                      
                        UF_CRM_1658129438798 = PursuingYear,    //PursuingYear

                        PHONE = new List<PHONE>() { new PHONE() { VALUE_TYPE = "WORK", TYPE_ID = "PHONE", VALUE = objBitrixContactModel.phone } }.ToArray(),  //[MobileNo],
                        EMAIL = new List<EMAIL>() { new EMAIL() { VALUE_TYPE = "WORK", TYPE_ID = "EMAIL", VALUE = objBitrixContactModel.email } }.ToArray()  //[UserEmail],

                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return bitridId;
        }



        public int AddFacebookAdsLead(FB_Master_Data objInternalLeadData)
        {
            int bitridId = 0;

            BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMAddLead", typeof(System.String)).ToString();

            try
            {

                objBitrixContactModel.gender = string.Empty;
                //objBitrixContactModel.college = string.Empty;

                objBitrixContactModel.displayName = objInternalLeadData.Name == "Not Available" ? "" : objInternalLeadData.Name;
                
                objBitrixContactModel.phone = objInternalLeadData.MobileNo == "Not Available" ? "" : objInternalLeadData.MobileNo;
                objBitrixContactModel.email = objInternalLeadData.Email == "Not Available" ? "" : objInternalLeadData.Email;


                var data = new
                {
                    fields = new
                    {

                        TITLE = objBitrixContactModel.displayName,                  //[Lead Name],
                        NAME = objBitrixContactModel.displayName,                   //[DisplayName],
                        STATUS_ID = 1,

                        // live 

                      
                        SOURCE_ID = "UC_I7VJXG",         //   facebook ads 
                        OPENED = "Y",               //    
                        BIRTHDATE = objBitrixContactModel.dob,       //[DOB],
                    
                        UF_CRM_1658731574 = "Facebook Ads", // 

                       

                        PHONE = new List<PHONE>() { new PHONE() { VALUE_TYPE = "WORK", TYPE_ID = "PHONE", VALUE = objBitrixContactModel.phone } }.ToArray(),  //[MobileNo],
                        EMAIL = new List<EMAIL>() { new EMAIL() { VALUE_TYPE = "WORK", TYPE_ID = "EMAIL", VALUE = objBitrixContactModel.email } }.ToArray()  //[UserEmail],

                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                bitridId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return bitridId;
        }





    }
}
