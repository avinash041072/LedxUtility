using Ledx.WindowsService.Bitrix;
using LedxApp.Business;
using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Ledx.WindowsService
{
    partial class LedxWinService : ServiceBase
    {
        public LedxWinService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            WriteLogs("Service Started at " + DateTime.Now);
            try
            {
                winServiceTimer.Enabled = true;

                string calldttime = "27-05-2022  4:33:00 PM";

                //DateTime date = Convert.ToDateTime(calldttime, System.Globalization.CultureInfo.GetCultureInfo("ur-PK").DateTimeFormat);
                DateTime date = Convert.ToDateTime(calldttime, System.Globalization.CultureInfo.GetCultureInfo("fr-FR").DateTimeFormat);

                WriteLogs("Service:" + date) ;   // Convert.ToDateTime(calldttime)) ;  
            }
            catch (Exception ex)
            {
                WriteLogs("Service Err2:" + ex.Message);

                // WriteErrorLogs("Failure in Starting Timer: " + ex.Message);
            }
        }

        protected override void OnStop()
        {
            winServiceTimer.Dispose();
            WriteLogs("Service Stopped at " + DateTime.Now);
        }

        private void WriteLogs(string Message)
        {
            StreamWriter sw = null;

            try
            {
                // string dirPath = ConfigurationManager.AppSettings["LogFilePath"].ToString();
                string dirPath = AppDomain.CurrentDomain.BaseDirectory + "Logs";
                string fileName = dirPath + "\\Service.log";

                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);
                else if (!File.Exists(fileName))
                    File.Create(fileName);

                sw = new StreamWriter(fileName, true);
                sw.WriteLine(DateTime.Now.ToString() + ": " + Message);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                if (sw != null)
                {
                    sw.Close();
                    sw.Dispose();
                    sw = null;
                }
            }
        }

        private void WriteErrorLogs(string Message)
        {
            StreamWriter sw = null;

            try
            {
                string dirPath = AppDomain.CurrentDomain.BaseDirectory + "Logs";

                string fileName = dirPath + "\\ServiceError.log";

                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);
                else if (!File.Exists(fileName))
                    File.Create(fileName);

                sw = new StreamWriter(fileName, true);

                sw.WriteLine(DateTime.Now.ToString() + ": " + Message);
            }
            catch
            {

            }
            finally
            {
                if (sw != null)
                {
                    sw.Close();
                    sw.Dispose();
                    sw = null;
                }
            }
        }

        private void winServiceTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            winServiceTimer.Enabled = false;

            //TataWSAction objTataAction = new TataWSAction();
            //objTataAction.AddOutboundData();

            WriteLogs("Service Test at " + DateTime.Now);

            WinServiceAction objServiceAction = new WinServiceAction();
            // ************Read events from database
            try
            {
                // WriteLogs("winServiceTimer_Elapsed - Start Timer");

                IList<WinServiceConfig> winServiceConfiglist = objServiceAction.GetAllWinServiceConfig().ToList();
                foreach (WinServiceConfig objWinServiceConfig in winServiceConfiglist)
                {
                    //*********** Call corresponding method if time >= execution time
                    DateTime exeTime = DateTime.Now;
                    if (exeTime > objWinServiceConfig.ExecutionTime )
                    {
                        ExecuteMethods(objWinServiceConfig.MethodName, (DateTime)objWinServiceConfig.ExecutionTime, (int)objWinServiceConfig.ExecutionInterval, objWinServiceConfig);
                        objWinServiceConfig.ExecutionTime = exeTime.AddMinutes(Convert.ToDouble(objWinServiceConfig.ExecutionInterval));
                        objServiceAction.UpdateAllWinServiceConfig(objWinServiceConfig);
                    }
                }

                objServiceAction = null;
                winServiceTimer.Enabled = true;

                // WriteLogs("winServiceTimer_Elapsed - End Timer");
            }
            catch (Exception ex)
            {
                winServiceTimer.Enabled = true;
                WriteErrorLogs("winServiceTimer_Elapsed - Failure in Timer Execution: " + ex.Message);
            }
        }

        private void ExecuteMethods(string methodName, DateTime ExecutionTime, int ExecutionInterval, WinServiceConfig objWinServiceConfig)
        {
            WinServiceAction objServiceAction = new WinServiceAction();

            switch (methodName)
            {
                case "SyncUsers":
                    try
                    {
                        //WriteLogs("Call SyncUsers");

                        string url = "https://ledx.law/wp-admin/cronSyncLive.php";

                        WebRequest request = HttpWebRequest.Create(url);
                        WebResponse response = request.GetResponse();
                        StreamReader reader = new StreamReader(response.GetResponseStream());
                        string responseStr = reader.ReadToEnd();

                        //WriteLogs("SyncUsers: " + responseStr);
                    }
                    catch (Exception ex)
                    {
                        WriteLogs("SyncUsers : " + ex.Message);
                    }
                    break;
                case "SyncMooveActivity":
                    try
                    {
                        //WriteLogs("Call SyncMooveActivity");

                        string url = "https://ledx.law/wp-admin/cronMoovActivity.php";

                        WebRequest request = HttpWebRequest.Create(url);
                        WebResponse response = request.GetResponse();
                        StreamReader reader = new StreamReader(response.GetResponseStream());
                        string responseStr = reader.ReadToEnd();

                        //WriteLogs("SyncMooveActivity: " + responseStr);
                    }
                    catch (Exception ex)
                    {
                        WriteLogs("SyncMooveActivity : " + ex.Message);
                    }
                    break;
                //case "BitrixAddLead":
                //    try
                //    {
                //       // WriteLogs("BitrixAddLead");

                //        LeadsWSAction objLeadsAction = new LeadsWSAction();

                //        string msg = objLeadsAction.AddLead();

                //       // WriteLogs("Call1 " + msg);
                //    }
                //    catch (Exception ex)
                //    {
                //        WriteLogs("BitrixAddLead : " + ex.Message);
                //    }
                //    break;
                case "SyncEvent":
                    try
                    {
                        LeadsWSAction objLeadsAction = new LeadsWSAction();
                         //string msg = objLeadsAction.AddEvenstinLeadData();
                    }
                    catch (Exception ex)
                    {
                        WriteLogs("" + ex.Message);
                    }
                    break;
                //case "SyncOutboundLead":
                //    try
                //    {
                //        WriteLogs("SyncOutboundLead");
                //        TataWSAction objTataAction = new TataWSAction();
                        
                //        DateTime cdate = DateTime.Now.AddDays(-1);
                //        var d2 = new DateTime(cdate.Year, cdate.Month, cdate.Day);
                //        DateTime edate = DateTime.Now;
                //        var d4 = new DateTime(edate.Year, edate.Month, edate.Day);

                //        string startdate = d2.ToString("yyyy-MM-dd HH:mm:ss");  //(00,00,00)
                //        string enddate = d4.ToString("yyyy-MM-dd HH:mm:ss");  //(00,00,00)

                //        objTataAction.SaveOutBonddataInTable(startdate, enddate);


                //        WriteLogs("SyncOutboundLead1");
                //    }
                //    catch (Exception ex)
                //    {
                //        WriteLogs("SyncOutboundLead: " + ex.Message);
                //    }
                //    break;
                //case "SyncInboundLead":
                //    try
                //    {
                //        TataWSAction objTataAction = new TataWSAction();

                //        DateTime cdate = DateTime.Now.AddDays(-1);
                //        var d2 = new DateTime(cdate.Year, cdate.Month, cdate.Day);
                //        DateTime edate = DateTime.Now;
                //        var d4 = new DateTime(edate.Year, edate.Month, edate.Day);

                //        string startdate = d2.ToString("yyyy-MM-dd HH:mm:ss");  //(00,00,00)
                //        string enddate = d4.ToString("yyyy-MM-dd HH:mm:ss");  //(00,00,00)

                //        objTataAction.SaveInBonddataInTable(startdate, enddate);

                //    }
                //    catch (Exception ex)
                //    {
                //        WriteLogs("SyncInboundLead: " + ex.Message);
                //    }
                //    break;
                //case "SyncOutboundLead":
                //    try
                //    {
                //        TataWSAction objTataAction = new TataWSAction();
                //        objTataAction.AddOutboundData();

                //        //string msg = objTataAction.SyncOutBoundCommentInLead();
                //    }
                //    catch (Exception ex)
                //    {
                //        WriteLogs("" + ex.Message);
                //    }
                //    break;
                //case "SyncInboundLead":
                //    try
                //    {
                //        TataWSAction objTataAction = new TataWSAction();
                //        objTataAction.AddInboundData();

                //        //string msg = objTataAction.SynciBboundCommentInLead();

                //    }
                //    catch (Exception ex)
                //    {
                //        WriteLogs("" + ex.Message);
                //    }
                //    break;
                //case "DailyReport":
                //    try
                //    {
                //        //objServiceAction.AuditMail();
                //    }
                //    catch (Exception ex)
                //    {
                //        WriteLogs("" + ex.Message);
                //    }
                //    break;
                default:
                    break;
            }
        }

    }
}
