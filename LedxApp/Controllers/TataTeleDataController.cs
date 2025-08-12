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
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class TataTeleDataController : Controller
    {
        // GET: TataTeleData
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]

        public ActionResult Index(string token)
        {
            DateTime cdate = DateTime.Now.AddDays(-1);
            var d2 = new DateTime(cdate.Year, cdate.Month, cdate.Day);
            DateTime edate = DateTime.Now;
             var d4 = new DateTime(edate.Year, edate.Month, edate.Day);

            string startdate = d2.ToString("yyyy-MM-dd HH:mm:ss");  //(00,00,00)
            string enddate   = d4.ToString("yyyy-MM-dd HH:mm:ss");  //(00,00,00)


            // bool resultSavedata = SaveOutbonddata(startdate, enddate);

            bool resultSavedata = Saveinbonddata("2022-09-01 00:00:00", "2022-09-12 00:00:00");
            // bool resultSavedata = SaveOutbonddata("2022-09-01 00:00:00", "2022-09-12 00:00:00");

          
            return View();

        }


        public bool SaveOutbonddata(string fromdate, string todate)
        {
            bool result = false;
            try
            {

                TataTeleMethod objTataTeleMethod = new TataTeleMethod();

                //string tokanstring = objTataTeleMethod.GetTokan();

                string tokanstring = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJpc3MiOiJodHRwczpcL1wvY2xvdWRwaG9uZS50YXRhdGVsZXNlcnZpY2VzLmNvbVwvYXBpXC92MVwvYXV0aFwvbG9naW4iLCJpYXQiOjE2NjMwNjAwODYsImV4cCI6MTY2MzA2MzY4NiwibmJmIjoxNjYzMDYwMDg2LCJqdGkiOiJGOTJORU5YSTUyNnZBbVgwIiwic3ViIjozMDk0MjB9.Bgsau_K3aXdusXR5c__42lks7hy4ESYpu7jz2GRpuWc";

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

        public bool Saveinbonddata(string fromdate, string todate)
        {
            bool result = false;
            try
            {

                TataTeleMethod objTataTeleMethod = new TataTeleMethod();

                //  string tokanstring = objTataTeleMethod.GetTokan();

                string tokanstring = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJpc3MiOiJodHRwczpcL1wvY2xvdWRwaG9uZS50YXRhdGVsZXNlcnZpY2VzLmNvbVwvYXBpXC92MVwvYXV0aFwvbG9naW4iLCJpYXQiOjE2NjMwNjAwODYsImV4cCI6MTY2MzA2MzY4NiwibmJmIjoxNjYzMDYwMDg2LCJqdGkiOiJGOTJORU5YSTUyNnZBbVgwIiwic3ViIjozMDk0MjB9.Bgsau_K3aXdusXR5c__42lks7hy4ESYpu7jz2GRpuWc";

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

    }
}