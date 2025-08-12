using LedxApp.Business;
using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LedxApp.Model;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Bitrix.Lib;

namespace Ledx.WindowsService.Bitrix
{
    public class TataWSAction
    {
        public void AddInboundData()
        {
            string path = new AppSettingsReader().GetValue("TataSavedFiles", typeof(System.String)).ToString();
            string filePath = new AppSettingsReader().GetValue("TataInboundPath", typeof(System.String)).ToString();
            //string filePath = Server.MapPath("~/TataInboundFiles/Inbound.csv");
            //string filePath = Server.MapPath("~/TataInboundFiles");
            //string path = Server.MapPath("~/TataFiles/");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            DirectoryInfo di = new DirectoryInfo(filePath);

            FileInfo[] files = di.GetFiles("*.csv");

            if (System.IO.File.Exists(filePath + "\\" + files[0]))
            {

                //string csvData = System.IO.File.ReadAllText(filePath);
                
                List<TataInboundModel> FileData = System.IO.File.ReadAllLines(filePath + "\\" + files[0])
                                               .Skip(1)
                                               .Select(v => TataInboundCSV.FromInboundCSV(v))
                                               .ToList();

                IList<TataInbound> lstTataInbound = new List<TataInbound>();
                TataInbound objTataInbound = null;
                
                foreach (TataInboundModel objTataInboundModel in FileData)
                {
                    objTataInbound = new TataInbound();

                    objTataInbound.Status = objTataInboundModel.Status;
                    objTataInbound.CallDateTime = Convert.ToDateTime(objTataInboundModel.CallDateTime) ;
                    objTataInbound.ClientNo = objTataInboundModel.ClientNo;
                    objTataInbound.MyNo = objTataInboundModel.MyNo;
                    objTataInbound.AutoAttended = objTataInboundModel.AutoAttended;
                    objTataInbound.Department = objTataInboundModel.Department;
                    objTataInbound.AnsweredByAgent = objTataInboundModel.AnsweredByAgent;
                    objTataInbound.NoAnsweredByAgent = objTataInboundModel.NoAnsweredByAgent;
                    objTataInbound.CallDuration = objTataInboundModel.CallDuration;
                    objTataInbound.InboundDuration = objTataInboundModel.InboundDuration;
                    objTataInbound.OutboundDuration = objTataInboundModel.OutboundDuration;
                    objTataInbound.HangupCause = objTataInboundModel.HangupCause;
                    objTataInbound.Notes = objTataInboundModel.Notes;
                    objTataInbound.Recording = objTataInboundModel.Recording;
                    objTataInbound.Circle = objTataInboundModel.Circle;
                    objTataInbound.Operator = objTataInboundModel.Operator;
                    objTataInbound.ReasonKey = objTataInboundModel.ReasonKey;

                    lstTataInbound.Add(objTataInbound);
                }

                LedxApp.Business.TataAction objTataInboundAction = new LedxApp.Business.TataAction();

                objTataInboundAction.AddTataInboundLst(lstTataInbound);


                System.IO.File.Move(filePath + "\\" + files[0], path + files[0]);

            }
        }

        public void AddOutboundData()
        {
            string path = new AppSettingsReader().GetValue("TataSavedFiles", typeof(System.String)).ToString();
            string filePath = new AppSettingsReader().GetValue("TataOutboundPath", typeof(System.String)).ToString();
            //string filePath = Server.MapPath("~/TataInboundFiles/Inbound.csv");
            //string filePath = Server.MapPath("~/TataInboundFiles");
            //string path = Server.MapPath("~/TataFiles/");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            DirectoryInfo di = new DirectoryInfo(filePath);

            FileInfo[] files = di.GetFiles("*.csv");

            if (System.IO.File.Exists(filePath + "\\" + files[0]))
            {

                //string csvData = System.IO.File.ReadAllText(filePath);

                List<TataOutboundModel> FileData = System.IO.File.ReadAllLines(filePath + "\\" + files[0])
                                               .Skip(1)
                                               .Select(v => TataOutboundCSV.FromOutboundCSV(v))
                                               .ToList();

                IList<TataOutbound> lstTataOutbond = new List<TataOutbound>();
                TataOutbound objTataOutbond = null;

                foreach (TataOutboundModel objTataOutboundModel in FileData)
                {
                    objTataOutbond = new TataOutbound();

                    objTataOutbond.Status = objTataOutboundModel.Status;
                    objTataOutbond.CallDateTime = Convert.ToDateTime(objTataOutboundModel.CallDateTime);
                    objTataOutbond.ClientNo = objTataOutboundModel.ClientNo;
                    objTataOutbond.MyNo = objTataOutboundModel.MyNo;
                    objTataOutbond.CallDuration = objTataOutboundModel.CallDuration;
                    objTataOutbond.InboundDuration = objTataOutboundModel.InboundDuration;
                    objTataOutbond.OutboundDuration = objTataOutboundModel.OutboundDuration;
                    objTataOutbond.HangupCause = objTataOutboundModel.HangupCause;
                    objTataOutbond.Notes = objTataOutboundModel.Notes;
                    objTataOutbond.Recording = objTataOutboundModel.Recording;
                    objTataOutbond.Circle = objTataOutboundModel.Circle;
                    objTataOutbond.Operator = objTataOutboundModel.Operator;
                    objTataOutbond.ReasonKey = objTataOutboundModel.ReasonKey;
                    objTataOutbond.AgentName = objTataOutboundModel.AgentName;
                    objTataOutbond.AgentOnCallTime = objTataOutboundModel.AgentOnCallTime;

                    lstTataOutbond.Add(objTataOutbond);
                }

                LedxApp.Business.TataAction objTataInboundAction = new LedxApp.Business.TataAction();

                objTataInboundAction.AddTataOutboundLst(lstTataOutbond);

                System.IO.File.Move(filePath + "\\" + files[0], path + files[0]);

            }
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

                        if (item.ClientNo == null || string.IsNullOrEmpty(item.ClientNo))
                        {
                            //// update the record in Registered_Users table

                            TataOutbound objTataOutboundNew = new TataOutbound();
                            objTataOutboundNew = objTataAction.GetTataOutboundById(item.Id);
                            //objTataInboundNew.BitrixCommenAdd = false;
                            objTataOutboundNew.DealStatus = "Client phone No is null or 0 ";
                            objTataAction.UpdateTataOutbound(objTataOutboundNew);

                            message = "Success";
                        }

                        else
                        {

                            DealMethods objDealMethods = new DealMethods();
                            string bitrixrecords = objDealMethods.GetDealByPhone(item.ClientNo);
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
                            string bitrixrecords = objLeadMethods.GetLeadByPhone(item.ClientNo);
                            var results = bitrixrecords.Split('|');

                            int totalcount = int.Parse(results[0]);
                            int bitrixServerleadid = int.Parse(results[1]);
                            string leadStatus = results[2];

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
                                        //objTataInbound.BitrixCommenAdd = false;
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

        public string SyncOutBoundCommentInLead()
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

                TataAction objTataOutboundAction = new TataAction();
                lstTataOutbound = objTataOutboundAction.GetAllOutBoundDataForAddContactinLead(20);

                if (lstTataOutbound.Count == 0 || lstTataOutbound == null)
                {
                    //objErrorLogAction.SetErrorLog("AddLead", "Error: ", "NO record Found");

                    return "Count 0";
                }
                else
                {

                    foreach (TataOutbound item in lstTataOutbound.ToList())
                    {

                        if (item.ClientNo == null || string.IsNullOrEmpty(item.ClientNo))
                        {
                            //// update the record in Registered_Users table

                            TataOutbound objTataOutboundNew = new TataOutbound();
                            objTataOutboundNew = objTataOutboundAction.GetTataOutboundById(item.Id);
                            //objTataOutboundNew.BitrixCommenAdd = false;
                            objTataOutboundNew.LeadStatus = "Client phone No is null or 0 ";
                            objTataOutboundAction.UpdateTataOutbound(objTataOutboundNew);

                            message = "Success";
                        }

                        else
                        {

                            LeadMethods objLeadMethods = new LeadMethods();
                            string bitrixrecords = objLeadMethods.GetLeadByPhone(item.ClientNo);
                            var results = bitrixrecords.Split('|');

                            int totalcount = int.Parse(results[0]);
                            int bitrixServerleadid = int.Parse(results[1]);
                            string leadStatus = results[2];

                            // 
                            if ((totalcount == 0) || (totalcount > 1) || (bitrixServerleadid == 0))
                            {

                                TataOutbound objTataOutbound = new TataOutbound();
                                objTataOutbound = objTataOutboundAction.GetTataOutboundById(item.Id);
                                // objTataOutbound.BitrixCommenAdd = false;
                                objTataOutbound.LeadStatus = leadStatus;
                                objTataOutboundAction.UpdateTataOutbound(objTataOutbound);

                                message = "Success";

                            }
                            else
                            {
                                if (totalcount == 1 && bitrixServerleadid > 0)
                                {
                                    // update comment in lead server
                                    if (objLeadMethods.UpdateLeaOutBoundcomment(item, bitrixServerleadid) == "Success")

                                    {
                                        //// update the record in Registered_Users table
                                        TataOutbound objTataOutbound = new TataOutbound();
                                        objTataOutbound = objTataOutboundAction.GetTataOutboundById(item.Id);
                                        //objTataOutbound.BitrixCommenAdd = false;
                                        objTataOutbound.BitrixLeadId = bitrixServerleadid;
                                        objTataOutbound.LeadStatus = "Add Comment in bitrix server"; ;
                                        objTataOutboundAction.UpdateTataOutbound(objTataOutbound);


                                        message = "Success";

                                    }
                                    else
                                    {
                                        message = "Error";

                                        //// update the record in TataOutbound table

                                        TataOutbound objTataOutbound = new TataOutbound();
                                        objTataOutbound = objTataOutboundAction.GetTataOutboundById(item.Id);
                                        //objTataOutbound.BitrixCommenAdd = false;
                                        objTataOutbound.LeadStatus = "Error while update comment in bitrix lead";
                                        objTataOutboundAction.UpdateTataOutbound(objTataOutbound);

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
        
        public bool SaveInBonddataInTable(string fromdate, string todate)
        {
            bool result = false;
            try
            {

                TataTeleMethod objTataTeleMethod = new TataTeleMethod();

                string tokanstring = objTataTeleMethod.GetTokan();
                
                IList<TataInbound> lstTataInbound = null;
                List<Result> lstRootTataTeleModel = new List<Result>();
                string direction = "inbound";
                int totalrecords = objTataTeleMethod.GetTInOutBoundCount(fromdate, todate, tokanstring, direction);

                int looprun = (totalrecords / 100) + 1;

                for (int page = 1; page <= looprun; page = page + 1)
                {

                    TataInbound objTataInbound = null;


                    lstRootTataTeleModel = objTataTeleMethod.GetTInOutBoundList(fromdate, todate, page, tokanstring, direction);


                    if (lstRootTataTeleModel.Count > 0 && lstRootTataTeleModel != null)
                    {
                        lstTataInbound = new List<TataInbound>();
                        foreach (Result item in lstRootTataTeleModel.ToList())
                        {

                            objTataInbound = new TataInbound();

                            List<MissedAgent> istMissedAgent = new List<MissedAgent>();
                            istMissedAgent = item.missed_agents;
                            string noAnsByAgent = string.Empty;

                            if (istMissedAgent.Count > 0 && istMissedAgent != null)
                            {

                                foreach (MissedAgent misitem in istMissedAgent)
                                {
                                    noAnsByAgent += misitem.name + "(" + misitem.number + ") ";

                                }
                                objTataInbound.NoAnsweredByAgent = "Call missed by " + noAnsByAgent;
                            }

                            objTataInbound.Status = item.status;


                            //string aaa = item.date.ToString() + " " + item.time.ToString() + ".000";

                            objTataInbound.CallDateTime = Convert.ToDateTime(item.date.ToString() + " " + item.time.ToString() + ".000");

                            objTataInbound.ClientNo = item.client_number;
                            objTataInbound.MyNo = item.agent_number;



                            objTataInbound.Department = item.department_name;


                            if (!string.IsNullOrEmpty(item.department_name))
                            {

                                objTataInbound.AnsweredByAgent = item.department_name + " By " + item.agent_name + "( " + item.agent_number + ")";
                            }

                            if (!string.IsNullOrEmpty(item.service))
                            {

                                string s2 = "Auto Attendant";
                                bool b = item.service.Contains(s2);
                                if (b == true)
                                {
                                    objTataInbound.AutoAttended = "AA";
                                }
                            }

                            //  objTataInbound.CallDuration =      need to check

                            objTataInbound.InboundDuration = item.call_duration;
                            objTataInbound.OutboundDuration = item.answered_seconds;


                            objTataInbound.HangupCause = item.hangup_cause;
                            objTataInbound.Notes = item.notes;
                            objTataInbound.Recording = item.recording_url;
                            objTataInbound.Circle = item.circle.circle;
                            objTataInbound.Operator = item.circle.Coperator;
                            objTataInbound.ReasonKey = item.reason;



                            lstTataInbound.Add(objTataInbound);
                        }
                        //    //  Save into database

                        TataInboundAction objTataInboundAction = new TataInboundAction();
                        objTataInboundAction.AddTataInboundLst(lstTataInbound);


                    }



                }
            }
            catch (Exception ex)
            {
                return result;

            }
            return result;
        }
               
        public bool SaveOutBonddataInTable(string fromdate, string todate)
        {
            bool result = false;
            try
            {

                TataTeleMethod objTataTeleMethod = new TataTeleMethod();

                string tokanstring = objTataTeleMethod.GetTokan();
                IList<TataOutbound> lstTataOutbound = null;
                List<Result> lstRootTataTeleModel = new List<Result>();
                string direction = "outbound";
                int totalrecords = objTataTeleMethod.GetTInOutBoundCount(fromdate, todate, tokanstring, direction);

                int looprun = (totalrecords / 100) + 1;

                for (int page = 1; page <= looprun; page = page + 1)
                {

                    TataOutbound objTataOutbound = null;


                    lstRootTataTeleModel = objTataTeleMethod.GetTInOutBoundList(fromdate, todate, page, tokanstring, direction);


                    if (lstRootTataTeleModel.Count > 0 && lstRootTataTeleModel != null)
                    {
                        lstTataOutbound = new List<TataOutbound>();
                        foreach (Result item in lstRootTataTeleModel.ToList())
                        {

                            objTataOutbound = new TataOutbound();


                            objTataOutbound.Status = item.status;
                            objTataOutbound.CallDateTime = Convert.ToDateTime(item.date.ToString() + " " + item.time.ToString() + ".000");

                            objTataOutbound.ClientNo = item.client_number;
                            objTataOutbound.MyNo = item.agent_number;
                            //objTataOutbound.CallDuration = 

                            objTataOutbound.InboundDuration = item.call_duration;
                            objTataOutbound.OutboundDuration = item.answered_seconds;

                            objTataOutbound.HangupCause = item.hangup_cause;
                            objTataOutbound.Notes = item.notes;
                            objTataOutbound.Recording = item.recording_url;
                            objTataOutbound.Circle = item.circle.circle;
                            objTataOutbound.Operator = item.circle.Coperator;
                            objTataOutbound.ReasonKey = item.reason;
                            objTataOutbound.AgentName = item.agent_name;

                            objTataOutbound.AgentOnCallTime = item.call_duration;

                            lstTataOutbound.Add(objTataOutbound);
                        }
                        //    //  Save into database

                        TataOutbondAction objTataOutbondAction = new TataOutbondAction();
                        objTataOutbondAction.AddTataOutboundLst(lstTataOutbound);


                    }



                }
            }
            catch
            {
                return result;

            }
            return result;
        }


    }
}
