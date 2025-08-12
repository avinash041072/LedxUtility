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
    public class ContactMethods
    {
        //public int Token(BitrixLeadModel objBitrixLeadModel)
        //{
        //    int BitrixId = 0;
        //    string Token = AccessToken.GetAccessToken();

        //    return BitrixId;
        //}

        public int AddBitrixContact(RegisteredUser objRegisteredUser)
        {
            int bitridId = 0;

            BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMAddContact", typeof(System.String)).ToString();

            try
            {
                objBitrixContactModel.gender = string.Empty; 
                objBitrixContactModel.contactType = BitrixFieldValues.CONTACTTYPE;
                objBitrixContactModel.userId = objRegisteredUser.UserId.ToString();
                objBitrixContactModel.city = objRegisteredUser.City;
                objBitrixContactModel.registrationDate = objRegisteredUser.RegistrationDate.ToString();
                objBitrixContactModel.displayName = objRegisteredUser.DisplayName;
                objBitrixContactModel.dob = objRegisteredUser.DOB.ToString();
                objBitrixContactModel.phone = objRegisteredUser.MobileNo;
                objBitrixContactModel.email = objRegisteredUser.UserEmail;

                if (objRegisteredUser.Gender.Equals("Male"))
                    objBitrixContactModel.gender = BitrixFieldValues.MALE;
                else if (objRegisteredUser.Gender.Equals("Female"))
                        objBitrixContactModel.gender = BitrixFieldValues.FEMALE;
                    //else if (valueToUpdate.Equals("Transander"))
                    //    intBitrixValue = BitrixFieldValues.FEMALE;

                var data = new
                {
                    fields = new
                    {
                        // live 
                        UF_CRM_618D38CD48CCA = objBitrixContactModel.userId,      //user id
                        UF_CRM_626382F6AFC30 = objBitrixContactModel.gender,         // Gender
                        UF_CRM_61653C90A03F7 = objBitrixContactModel.city,        // city
                        UF_CRM_625F90F20C4B3 = objBitrixContactModel.registrationDate, //registrationdate   

                        //ASSIGNED_BY_ID = 12,      // rsponsible   to be confirm
                        SOURCE_ID = "SELF",         //    to be confirm
                        OPENED = "Y",               //    to be confirm

                        NAME = objBitrixContactModel.displayName,    //[DisplayName],

                        TYPE_ID = objBitrixContactModel.contactType,                // Customer
                        BIRTHDATE = objBitrixContactModel.dob,       //[DOB],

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


        public string UpdateIndividualContact(int bitrixId, string fieldToUpdate, string valueToUpdate)
        {
            string result = "Error";

            string baseURL = new AppSettingsReader().GetValue("CRMUpdateContact", typeof(System.String)).ToString();

            try
            {
                string bitrixField;
                string bitrixValue = "";
               
                if (fieldToUpdate.Equals("Gender"))
                {
                    bitrixField = BitrixFieldName.GENDER;
                    if (valueToUpdate.Equals("Male"))
                        bitrixValue = BitrixFieldValues.MALE;
                    else if (valueToUpdate.Equals("Female"))
                        bitrixValue = BitrixFieldValues.FEMALE;
                    //else if (valueToUpdate.Equals("Transander"))
                    //    intBitrixValue = BitrixFieldValues.FEMALE;
                    else
                        bitrixValue = BitrixFieldValues.MALE;
                }
                //else if (fieldToUpdate.Equals("ContactType"))
                //{
                //    bitrixField = BitrixFieldName.CONTACTTYPE;
                //    if (valueToUpdate.Equals("ContactType"))
                //        bitrixValue = BitrixFieldValues.CONTACTTYPEVAL;
                //}
                else if (fieldToUpdate.Equals("UserId"))
                {
                    bitrixField = BitrixFieldName.USERID;
                    bitrixValue = valueToUpdate;
                }

                var data = new
                {
                    id = bitrixId,
                    fields = new
                    {
                        TYPE_ID = bitrixValue,
                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                 PostToAPI(baseURL, data);

                result = "Success";
            }
            catch
            {
                throw;
            }
            return result;
        }

        public string UpdateUserId(int bitrixId, string valueToUpdate)
        {
            string result = "Error";

            string baseURL = new AppSettingsReader().GetValue("CRMUpdateContact", typeof(System.String)).ToString();

            try
            {
                var data = new
                {
                    id = bitrixId,
                    fields = new
                    {
                        UF_CRM_618D38CD48CCA = valueToUpdate,
                    },
                    @params = new
                    {
                        REGISTER_SONET_EVENT = "Y"
                    }
                };

                PostToAPI(baseURL, data);

                result = "Success";
            }
            catch
            {
                throw;
            }
            return result;
        }

        public string UpdateContact(RegisteredUser objRegisteredUser)
        {
            int bitridId = 0;

            BitrixContactModel objBitrixContactModel = new BitrixContactModel();

            string baseURL = new AppSettingsReader().GetValue("CRMUpdateContact", typeof(System.String)).ToString();

            try
            {
                objBitrixContactModel.gender = string.Empty;
                objBitrixContactModel.contactType = BitrixFieldValues.CONTACTTYPE;
                //objBitrixContactModel.userId = objRegisteredUser.UserId.ToString();
                //objBitrixContactModel.city = objRegisteredUser.City;
                objBitrixContactModel.registrationDate = objRegisteredUser.RegistrationDate.ToString();
                //objBitrixContactModel.displayName = objRegisteredUser.DisplayName;
                //objBitrixContactModel.dob = objRegisteredUser.DOB.ToString();
                //objBitrixContactModel.phone = objRegisteredUser.MobileNo;
                //objBitrixContactModel.email = objRegisteredUser.UserEmail;

                objBitrixContactModel.intuserId = objRegisteredUser.UserId;
                if (objRegisteredUser.Gender.Equals("Male"))
                    objBitrixContactModel.gender = BitrixFieldValues.MALE;
                else if (objRegisteredUser.Gender.Equals("Female"))
                    objBitrixContactModel.gender = BitrixFieldValues.FEMALE;
                //else if (valueToUpdate.Equals("Transander"))
                //    intBitrixValue = BitrixFieldValues.FEMALE;

                var data = new
                {
                    id = objRegisteredUser.BitrixContactId,
                    fields = new
                    {
                        // live 
                        //UF_CRM_618D38CD48CCA = objBitrixContactModel.userId,      //user id


                        UF_CRM_626382F6AFC30 = objBitrixContactModel.gender,         // Gender
                        //UF_CRM_61653C90A03F7 = objBitrixContactModel.city,        // city
                        UF_CRM_1652943415 = objBitrixContactModel.registrationDate, //registrationdate   

                        ////ASSIGNED_BY_ID = 12,      // rsponsible   to be confirm
                        //SOURCE_ID = "SELF",         //    to be confirm
                        //OPENED = "Y",               //    to be confirm

                        //NAME = objBitrixContactModel.displayName,    //[DisplayName],
                        TYPE_ID = objBitrixContactModel.contactType,                // Customer  contact type
                        //BIRTHDATE = objBitrixContactModel.dob,       //[DOB],

                        UF_CRM_627F4D10254EA = objBitrixContactModel.intuserId,  // user id  int type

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

        public int GetContactByEmail(string email)
        {
            //web hook live
            //string Baseurl = "https://ledx-law.bitrix24.in/rest/136/mng2wwsv1bl283pn/crm.contact.list.json?filter[EMAIL]=" + email;

            string baseURL = new AppSettingsReader().GetValue("CRMListContactByEmail", typeof(System.String)).ToString();

           // string strtoken = new AppSettingsReader().GetValue("ConnStrApi", typeof(System.String)).ToString();

            baseURL += "?filter[EMAIL]=" + email;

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
                    //bitrixid = (int)obj.SelectToken("result[0].ID");

                    bitrixid =  (Int32)obj["total"];
                }
            }

            return bitrixid;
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
            catch(Exception ex)
            {
                string errormessage = ex.Message;
                throw;
            }

            return bitrixId;
        }
    }
}
