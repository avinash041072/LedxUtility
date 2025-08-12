using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;

namespace LedxApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            
                /*

                //string filePath = Server.MapPath("~/TataInboundFiles/Inbound.csv");
                string filePath = Server.MapPath("~/TataOutboundFiles");
                string path = Server.MapPath("~/TataFiles/");

                if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }


                DirectoryInfo di = new DirectoryInfo(filePath);

                FileInfo[] files =  di.GetFiles("*.csv");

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
                        objTataOutbond.CallDateTime = Convert.ToDateTime(objTataOutboundModel.CallDateTime) ;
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

                    TataAction objTataInboundAction = new TataAction();

                    objTataInboundAction.AddTataOutboundLst(lstTataOutbond);



                    System.IO.File.Move(filePath + "\\" + files[0], path + files[0]);

                }

                */

                //filePath1 = path + Path.GetFileName(postedSourceFile.FileName.Substring(0, postedSourceFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));

                //    postedSourceFile.SaveAs(filePath1 + "_1" + extension1);

                //    //Read the contents of CSV file.
                //    //string csvData = System.IO.File.ReadAllText(filePath + extension);

                //    List<string> Data1 = System.IO.File.ReadAllLines(filePath1 + "_1" + extension1)
                //                                   //.Skip(1)
                //                                   .Select(v => CompareValues.FromCsv(v))
                //                                   .ToList();

                /*


                //string url = "http://bitrixapi.ledx.digital/test.php";
                // string url = "http://bitrixapi.ledx.digital/install.php";
                //string url = "https://b24-4denxr.bitrix24.in/rest/crm.lead.list.json?auth=06786a62005b1ef3005b178500000001282307eddddca5922c463ef57bf41396f31332&full=true";

                string url = "https://api.genderize.io?name=bhavna&country_id=IN";

                WebRequest request = HttpWebRequest.Create(url);
                WebResponse response = request.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream());
                string urlText = reader.ReadToEnd(); // it takes the response from your url. now you can use as your need  
                Response.Write(urlText.ToString());

                JavaScriptSerializer jss = new JavaScriptSerializer();

                GenderModel user = jss.Deserialize<GenderModel>(urlText);
                */

                return View();
        }

        public ActionResult UserLogin()
        {
            SessionStore.SessionRemove(SessionStore.LoginUserInfo.USERINFO);

            return View();
        }

        [HttpPost]
        public ActionResult UserLogin(string txtusername, string txtPassword)
        {
            try
            {
                if (txtusername == "" || txtPassword == "")
            {
                ViewBag.Message = "Please enter mandatory fields.";
            }
            else
            {
                CommonAction objCommonAction = new CommonAction();

                UtilUser objUtilUser = objCommonAction.GetUser(txtusername, txtPassword);
               
                    if (objUtilUser == null)
                    {
                        ViewBag.Message = "Username or Password is not correct";
                    }
                    else
                    {
                        SessionStore.SetSessionValue(SessionStore.LoginUserInfo.USERDETAILS, objUtilUser);

                        if (objUtilUser.UserRole.Equals(SessionStore.UserRole.APPADMIN))
                        {
                            SessionStore.SetSessionValue(SessionStore.LoginUserInfo.USERINFO, SessionStore.UserRole.APPADMIN);
                            //return RedirectToAction("CompareData", "Utilities");
                        }
                        else
                        {
                            SessionStore.SetSessionValue(SessionStore.LoginUserInfo.USERINFO, SessionStore.UserRole.APPUSER);
                        }
                        //return RedirectToAction("Navigate", "Others");
                        return RedirectToAction("UTMList", "UTM");
                        //return RedirectToAction("CompareData", "Utilities");
                    }
                }
                }
            catch(Exception ex)
            {
                UtilMethods.WriteLogs("Error: " + ex.Message);

            }
            return View();

           
            }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}