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
    public class MailModoDataController : ApiController
    {
        public MailModoDataController()
        {
        }
        [HttpPost]
        [Route("api/MailModoData/SyncMailmodoData")]

        public bool PostSyncMailmodoData([FromBody] JObject data)
        {
            try
            {
                {
                    JObject objData = data;
                   
                    if (objData == null)
                    {
                        //string message = string.Format("No Data found");
                        return true; // Request.CreateResponse(HttpStatusCode.OK, "Data not found for insert");
                    }
                    else
                    {
                        string data1 = data.ToString().Replace("SyncMailmodoData", "");

                        JObject response = JObject.Parse(data1);

                        MailModoAction objMailModoAction = new MailModoAction();
                        MailModoQueue objMailModoQueue = new MailModoQueue();
                        if (response["emailId"] != null)
                        {
                            
                            objMailModoQueue.LeadEmail = response["emailId"].ToString();
                        }
                        if (response["emailIdentifier"] != null)
                        {

                            objMailModoQueue.EmailIdentifier = response["emailIdentifier"].ToString();
                        }
                        if (response["emailType"] != null)
                        {

                            objMailModoQueue.EmailType = response["emailType"].ToString();
                        }
                        if (response["campaignId"] != null)
                        {

                            objMailModoQueue.CampaignId = response["campaignId"].ToString();
                        }
                        if (response["campaignName"] != null)
                        {

                            objMailModoQueue.CampaignName = response["campaignName"].ToString().Length > 150 ? response["campaignName"].ToString().Substring(0,150) : response["campaignName"].ToString();
                        }
                        if (response["eventType"] != null)
                        {

                            objMailModoQueue.Status = response["eventType"].ToString();
                        }
                        objMailModoQueue.ModifiedDate       =   System.DateTime.Now;

                        if (response["link"] != null)
                        {
                            objMailModoQueue.Link = response["link"].ToString().Length >350 ? response["link"].ToString().Substring(0,350) : response["link"].ToString();

                        }
                        if (response["reason"] != null)
                        {
                            objMailModoQueue.Reason = response["reason"].ToString().Length > 500 ?response["reason"].ToString().Substring(0,500): response["reason"].ToString();

                        }

                        if (response["isHardBounce"] != null)
                        {
                            objMailModoQueue.IsHardBounce = Convert.ToBoolean(response["isHardBounce"]);

                        }


                        objMailModoAction.AddMailModoQueue(objMailModoQueue);

                        return true; // Request.CreateResponse(HttpStatusCode.OK);
                    }
                }
            }
            catch (Exception ex)
            {
                WebAPIUtil.WriteAPILogs("Exception SyncMailmodoData : " + ex.Message);

                return true; // Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Records not addedd successfully");
            }
        }


        [HttpPost]
        [Route("api/MailModoData/SyncAmpData")]
        public bool PostSyncAmpData([FromBody] JObject data)
        {
            try
            {

                {

                    IList<AMPQueue> lsttMailModoQueue = new List<AMPQueue>();
                    dynamic jsonData = data;


                    if (data == null)
                    {

                        return true;
                    }
                    else
                    {
                        MailModoAction objMailModoAction = new MailModoAction();
                       
                        AMPQueue objAMPQueue = new AMPQueue();
                        string data1 = data.ToString().Replace("SyncMailmodoData", "");
                        JObject response = JObject.Parse(data1);

                        if (response["field1"] != null)
                        {
                            
                            objAMPQueue.Field1 = response["field1"].ToString().Length >50 ? response["field1"].ToString().Substring(0,50): response["field1"].ToString();
                        }
                        if (response["field2"] != null)
                        {

                            objAMPQueue.Field2 = response["field2"].ToString().Length > 50 ? response["field2"].ToString().Substring(0, 50) : response["field2"].ToString();
                        }
                        if (response["field3"] != null)
                        {

                            objAMPQueue.Field3 = response["field3"].ToString().Length > 50 ? response["field3"].ToString().Substring(0, 50) : response["field3"].ToString();
                        }
                        if (response["field4"] != null)
                        {

                            objAMPQueue.Field4 = response["field4"].ToString().Length > 50 ? response["field4"].ToString().Substring(0, 50) : response["field4"].ToString();
                        }
                        if (response["field5"] != null)
                        {

                            objAMPQueue.Field5 = response["field5"].ToString().Length > 50 ? response["field5"].ToString().Substring(0, 50) : response["field5"].ToString();
                        }


                        if (response["campaignId"] != null)
                        {

                            objAMPQueue.CampaignId = response["campaignId"].ToString().Length > 100 ? response["campaignId"].ToString().Substring(0, 100) : response["campaignId"].ToString();
                        }

                        if (response["campaignName"] != null)
                        {

                            objAMPQueue.CampaignName = response["campaignName"].ToString().Length > 150 ? response["campaignName"].ToString().Substring(0, 150) : response["campaignName"].ToString();
                        }

                        if (response["recipientData"]["LeadId"] != null)
                        {

                            objAMPQueue.LeadId = Convert.ToInt32(response["recipientData"]["LeadId"]);
                        }
                        if (response["recipientData"]["email"] != null)
                        {

                            objAMPQueue.Email = response["recipientData"]["email"].ToString().Length > 100 ? response["recipientData"]["email"].ToString().Substring(0, 100) : response["recipientData"]["email"].ToString();
                        }
                        if (response["recipientData"]["First Name"] != null)
                        {

                            objAMPQueue.FirstName = response["recipientData"]["First Name"].ToString().Length > 50 ? response["recipientData"]["First Name"].ToString().Substring(0, 50) : response["recipientData"]["First Name"].ToString();
                        }
                        if (response["recipientData"]["Last Name"] != null)
                        {

                            objAMPQueue.LastName = response["recipientData"]["Last Name"].ToString().Length > 50 ? response["recipientData"]["Last Name"].ToString().Substring(0, 50) : response["recipientData"]["Last Name"].ToString();
                        }

                        if (response["recipientData"]["Contact"] != null)
                        {

                            objAMPQueue.MobileNo = response["recipientData"]["Contact"].ToString().Length > 20 ? response["recipientData"]["Contact"].ToString().Substring(0, 20) : response["recipientData"]["Contact"].ToString();
                        }

                        // save data in AMPQueue table

                        objMailModoAction.AddAMPQueue(objAMPQueue);
                    }

                    // write json object in text file

                
                    return true;

                }
            }

            catch (Exception ex)
            {
                WebAPIUtil.WriteAPILogs("Exception SyncAmpData : " + ex.Message);
                return true ;
            }

        }

    }

}
