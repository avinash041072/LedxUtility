using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net;
using LedxApp.Data;
using LedxApp.Model;
using System.Security.Policy;
using Newtonsoft.Json;
using System.Diagnostics;
using static System.Net.WebRequestMethods;
using System.Collections.Specialized;
using System.Collections;

namespace Bitrix.Lib
{
    public class LeadsquaredLeadMethod
    {
        // private static HttpClient _httpClient = new HttpClient();
        // Add Lead 

        public string AddLeadSqardataLead(RegisteredUser objRegisteredUser)
        {
            string LeadInfo = String.Empty;

            LeadSquaredModel objLeadSquaredModel = new LeadSquaredModel();

            //string baseURL = "https://api-in21.leadsquared.com/v2/LeadManagement.svc/Lead.Create?accessKey=u$rd8b4d9a2a3b86a0e2537af9330d8280f&secretKey=707e6ed76e8d4e7ef9c02ee1c5e55cc9db88bd45";


            string baseURL = new AppSettingsReader().GetValue("LeadSquaredCRMAddLead", typeof(System.String)).ToString();
            baseURL = baseURL + "accessKey=u$rd8b4d9a2a3b86a0e2537af9330d8280f&secretKey=707e6ed76e8d4e7ef9c02ee1c5e55cc9db88bd45";
            try
            {

                objLeadSquaredModel.displayName = objRegisteredUser.DisplayName == "Not Available" ? "" : objRegisteredUser.DisplayName;
                objLeadSquaredModel.email = objRegisteredUser.UserEmail == "Not Available" ? "" : objRegisteredUser.UserEmail;
                objLeadSquaredModel.phone = objRegisteredUser.MobileNo == "Not Available" ? "" : objRegisteredUser.MobileNo;
                objLeadSquaredModel.city = objRegisteredUser.City == "Not Available" ? "" : objRegisteredUser.City;

                //objLeadSquaredModel.gender = string.Empty;
                //objLeadSquaredModel.contactType = BitrixFieldValues.CONTACTTYPE;
                //objLeadSquaredModel.userId = objRegisteredUser.UserId.ToString();
                //objLeadSquaredModel.registrationDate = objRegisteredUser.RegistrationDate.ToString();
                //objLeadSquaredModel.dob = objRegisteredUser.DOB.ToString();
                //objLeadSquaredModel.UtmSource = objRegisteredUser.UtmSource;
                //objLeadSquaredModel.UtmCampaign = objRegisteredUser.UtmCampaign;
                //objLeadSquaredModel.UtmMedium = objRegisteredUser.UtmMedium;
                //objLeadSquaredModel.UtmId = objRegisteredUser.UtmId;

                //if (objRegisteredUser.Gender != null && objRegisteredUser.Gender != "Not Available")
                //{
                //    if (objRegisteredUser.Gender.ToUpper().Equals("MALE"))
                //        objLeadSquaredModel.gender = BitrixFieldValues.LeadMALE;
                //    else if (objRegisteredUser.Gender.ToUpper().Equals("FEMALE"))
                //        objLeadSquaredModel.gender = BitrixFieldValues.LeadFEMALE;
                //    //else if (valueToUpdate.Equals("Transander"))
                //    //    intBitrixValue = BitrixFieldValues.FEMALE;
                //}
                //objLeadSquaredModel.intuserId = objRegisteredUser.UserId;

                //string PursuingYear = string.Empty;
                //if (objRegisteredUser.PursuingYear.Trim().Equals("1st Year"))
                //    PursuingYear = BitrixFieldValues.IYear;
                //else if (objRegisteredUser.PursuingYear.Trim().Equals("2nd Year"))
                //    PursuingYear = BitrixFieldValues.IIYear;
                //if (objRegisteredUser.PursuingYear.Trim().Equals("3rd Year"))
                //    PursuingYear = BitrixFieldValues.IIIYear;
                //else if (objRegisteredUser.PursuingYear.Trim().Equals("4th Year"))
                //    PursuingYear = BitrixFieldValues.IV;
                //else if (objRegisteredUser.PursuingYear.Trim().Equals("5th Year"))
                //    PursuingYear = BitrixFieldValues.FinalYear;
                //else if (objRegisteredUser.PursuingYear.Trim().Equals("Graduate"))
                //    PursuingYear = BitrixFieldValues.GraduatePY;
                //else if (objRegisteredUser.PursuingYear.Trim().Equals("12th Class"))
                //    PursuingYear = BitrixFieldValues.Twelveth;
                //else if (objRegisteredUser.PursuingYear.Trim().Equals("11th Class"))
                //    PursuingYear = BitrixFieldValues.Eleventhpy;
                //else if ((objRegisteredUser.PursuingYear.Trim().Equals("Others")) || (objRegisteredUser.PursuingYear.Trim().Equals("Other")))
                //    PursuingYear = BitrixFieldValues.Others;
                //else if (objRegisteredUser.PursuingYear.Trim().Equals("Post Graduation"))
                //    PursuingYear = BitrixFieldValues.PostGraduation;
                //else if (objRegisteredUser.PursuingYear.Trim().Equals("PHD Candidate"))
                //    PursuingYear = BitrixFieldValues.PHDCandidate;
                //else if (objRegisteredUser.PursuingYear.Trim().Equals("Professional"))
                //    PursuingYear = BitrixFieldValues.Professional;


                IList<LeadSqardataSync> objLeadSqardataSync = null;

                objLeadSqardataSync = new List<LeadSqardataSync>
                {
                     new LeadSqardataSync { Attribute  = "FirstName", Value = objLeadSquaredModel.displayName },
                     new LeadSqardataSync { Attribute  = "EmailAddress", Value = objLeadSquaredModel.email },
                     new LeadSqardataSync { Attribute  = "Phone", Value = objLeadSquaredModel.phone },
                     new LeadSqardataSync { Attribute  = "mx_City", Value = objLeadSquaredModel.city },
                     new LeadSqardataSync { Attribute  = "mx_State", Value = objLeadSquaredModel.phone },
                     new LeadSqardataSync { Attribute  = "mx_College", Value = objLeadSquaredModel.phone },
                     new LeadSqardataSync { Attribute  = "mx_User_Id_Ledx", Value = "Ledx" },
                     new LeadSqardataSync { Attribute  = "Source", Value = "Ledx" },
                     new LeadSqardataSync { Attribute  = "SourceMedium", Value = "website" },
                     new LeadSqardataSync { Attribute  = "SourceCampaign", Value = "Registered User" },
                     
                };


                //string abs = "{\"Attribute\":\"EmailAddress\",\"Value\":\"test25nov1@example.com\"}}";
                //LeadInfo = PostToLeadsquaredAPI(baseURL, abs, "LeadAdd");


                //objLeadSqardataSync = new List<LeadSqardataSync>
                //{
                //     new LeadSqardataSync { Attribute  = "EmailAddress", Value = "test25nov1@example.com" },
                //     new LeadSqardataSync { Attribute  = "FirstName", Value ="Test25nov1" },
                //      new LeadSqardataSync { Attribute  = "LastName", Value ="Nov251" },
                //     new LeadSqardataSync { Attribute  = "Phone", Value = "9424593222" },
                //     new LeadSqardataSync { Attribute  = "mx_City", Value ="Indore" },

                //};

                LeadInfo = PostToLeadsquaredAPI(baseURL, objLeadSqardataSync, "LeadAdd");
            }
            catch
            {
                throw;
            }
            return LeadInfo;
        }

        //Get Lead data by leadid
        public string GetLeadsquaredLeadByleadid(string LSleadid)
        {
            string LeadInforecords = string.Empty;

            string baseURL = new AppSettingsReader().GetValue("LeadSquaredCRMGetLeadById", typeof(System.String)).ToString();
            baseURL = baseURL + "accessKey=u$rd8b4d9a2a3b86a0e2537af9330d8280f&secretKey=707e6ed76e8d4e7ef9c02ee1c5e55cc9db88bd45" + "&id=" + LSleadid;
            LeadInforecords = GetToLeadsquaredAPI(baseURL);

            return LeadInforecords;

        }

        //Get Lead data by leadid
        public string GetLeadsquaredLeadByEmail(string Email)
        {
            string LeadInforecords = string.Empty;
            string baseURL = new AppSettingsReader().GetValue("LeadSquaredCRMGetLeadByEmail", typeof(System.String)).ToString();
            baseURL = baseURL + "accessKey=u$rd8b4d9a2a3b86a0e2537af9330d8280f&secretKey=707e6ed76e8d4e7ef9c02ee1c5e55cc9db88bd45" + "&emailaddress=" + Email;
            LeadInforecords = GetToLeadsquaredAPI(baseURL);

            return LeadInforecords;

        }

        // update Lead data by leadid
        public string UpdateLeadsquaredLead(RegisteredUser objRegisteredUser)
        {
            string updateResult = String.Empty;
            // string baseURL = "https://api-in21.leadsquared.com/v2/LeadManagement.svc/Lead.Update?accessKey=u$rd8b4d9a2a3b86a0e2537af9330d8280f&secretKey=707e6ed76e8d4e7ef9c02ee1c5e55cc9db88bd45&leadId=900845e0-d18e-41de-9dbe-7808f3a0a8e3";

            string baseURL = new AppSettingsReader().GetValue("LeadSquaredCRMGetLeadUpdate", typeof(System.String)).ToString();
            baseURL = baseURL + "accessKey=u$rd8b4d9a2a3b86a0e2537af9330d8280f&secretKey=707e6ed76e8d4e7ef9c02ee1c5e55cc9db88bd45" + "&leadId=ad94ac38-229c-4c8f-a808-267b3966816f";// + objRegisteredUser.BitrixId;

            try
            {

                IList<LeadSqardataSync> objUpdateLeadSqardata = null;

                objUpdateLeadSqardata = new List<LeadSqardataSync>
                    {
                            new LeadSqardataSync { Attribute  = "Phone", Value = "9424593111" },
                            new LeadSqardataSync { Attribute  = "mx_City", Value ="Indore" },
                            new LeadSqardataSync { Attribute  = "Source", Value ="Ledx" },

                     };

                updateResult = PostToLeadsquaredAPI(baseURL, objUpdateLeadSqardata, "LeadUpdate");

            }
            catch
            {
                throw;
            }
            return updateResult;
        }

        public string GetToLeadsquaredAPI(string url)
        {
            string result = string.Empty;


            string baseURL = url;
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseURL);
                    client.DefaultRequestHeaders.Clear();
                    //Define request data format
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage Res = client.GetAsync(baseURL).Result;
                    string ddd = Res.RequestMessage.ToString();

                    if (!Res.IsSuccessStatusCode)
                    {
                        if (Res.StatusCode == HttpStatusCode.InternalServerError)
                        {
                            var ErrMsg = JsonConvert.DeserializeObject<dynamic>(Res.Content.ReadAsStringAsync().Result);

                            string resulterror = "{ \"result\": [ " + ErrMsg + "]}";
                            JObject obj = JObject.Parse(resulterror);
                            string Status1 = (string)obj.SelectToken("result[0].Status").ToString();
                            string ExceptionType1 = (string)obj.SelectToken("result[0].ExceptionType").ToString();
                            string ExceptionMessage1 = (string)obj.SelectToken("result[0].ExceptionMessage").ToString();

                            result = "Error" + "|" + Status1 + "|" + ExceptionType1 + "|" + ExceptionMessage1;
                        }
                        else
                        {
                            result = "Error" + "|" + "Error" + "|" + "Error due to Bad request or Unauthorized or Forbidden" + "|" + "Error not store";

                        }

                    }
                    // if (Res.IsSuccessStatusCode)
                    else if (Res.IsSuccessStatusCode)
                    {

                        var leadresponce = client.GetStringAsync(baseURL).Result;

                        if (leadresponce.Length > 4)
                        {
                            var Res2 = "{ \"result\":[ " + leadresponce + "]}";

                            JObject obj = JObject.Parse(Res2);

                            result = "Success";
                        }
                        else
                        {
                            result = "Error" + "|" + "Error" + "|" + "Record nor found" + "|" + "Record nor found";


                        }

                    }

                }
            }
            catch (WebException e)
            {
                if (e.Response != null)
                {
                    using (var errorResponse = (HttpWebResponse)e.Response)
                    {

                        if (errorResponse.StatusCode == HttpStatusCode.InternalServerError)
                        {
                            using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                            {
                                string error = reader.ReadToEnd();

                                string resulterror = "{ \"result\": [ " + error + "]}";
                                JObject obj = JObject.Parse(resulterror);
                                string Status1 = (string)obj.SelectToken("result[0].Status").ToString();
                                string ExceptionType1 = (string)obj.SelectToken("result[0].ExceptionType").ToString();
                                string ExceptionMessage1 = (string)obj.SelectToken("result[0].ExceptionMessage").ToString();

                                result = "Error" + "|" + Status1 + "|" + ExceptionType1 + "|" + ExceptionMessage1;
                            }
                        }

                        else
                        {
                            result = "Error" + "|" + "Error" + "|" + "Error due to Bad request or Unauthorized or Forbidden" + "|" + "Error not store";

                        }
                    }

                }
            }

            return result;

        }
        // Call posr request while Add And update lead
        private string PostToLeadsquaredAPI(string url, object data, string Transtype)
        {

            string result = string.Empty;
            string jsondata = Newtonsoft.Json.JsonConvert.SerializeObject(data);

            var http = (HttpWebRequest)WebRequest.Create(new Uri(url));

            //http.Headers.Add("Authorization", "Bearer " + token);

            UTF8Encoding encoding = new UTF8Encoding();
            Byte[] bytes = encoding.GetBytes(jsondata);

            http.Method = "POST";
            //http.Accept = "application/json";
            http.ContentType = "application/json";

            http.ContentLength = bytes.Length;

            Stream newStream = http.GetRequestStream();
            newStream.Write(bytes, 0, bytes.Length);
            newStream.Close();
            try
            {
                string LeadSqarID = String.Empty;
                var httpResponse = http.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                    string resultdata = "{ \"result\": [ " + result + "]}";
                    JObject obj = JObject.Parse(resultdata);

                    string Status1 = (string)obj.SelectToken("result[0].Status").ToString();

                    if (Transtype == "LeadAdd")
                    {
                        LeadSqarID = (string)obj.SelectToken("result[0].Message.Id").ToString();
                        result = Status1 + "|" + LeadSqarID + "LeadAdd" + "|";
                    }
                    else if (Transtype == "LeadUpdate")
                    {
                        string Message = (string)obj.SelectToken("result[0]..Message.AffectedRows").ToString();
                        result = Status1 + "|" + LeadSqarID + "LeadUpdate" + "|";
                    }
                }
            }
            catch (WebException e)
            {
                if (e.Response != null)
                {
                    using (var errorResponse = (HttpWebResponse)e.Response)
                    {

                        if (errorResponse.StatusCode == HttpStatusCode.InternalServerError)
                        {
                            using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                            {
                                string error = reader.ReadToEnd();

                                string resulterror = "{ \"result\": [ " + error + "]}";
                                JObject obj = JObject.Parse(resulterror);
                                string Status1 = (string)obj.SelectToken("result[0].Status").ToString();
                                string ExceptionType1 = (string)obj.SelectToken("result[0].ExceptionType").ToString();
                                string ExceptionMessage1 = (string)obj.SelectToken("result[0].ExceptionMessage").ToString();

                                result = "Error" + "|" + Status1 + "|" + ExceptionType1 + "|" + ExceptionMessage1;
                            }
                        }

                        else
                        {
                            result = "Error" + "|" + "Error" + "|" + "Error due to Bad request or Unauthorized or Forbidden" + "|" + "Error not store";

                        }
                    }

                }
            }
            return result;

        }

    }
}
