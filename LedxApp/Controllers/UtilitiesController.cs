using LedxApp.Business;
using LedxApp.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class UtilitiesController : Controller
    {
        // GET: Utilities
        public ActionResult CompareData()
        {
            //if (!(SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) != null && SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO).ToString().Equals(SessionStore.UserRole.APPADMIN)))
            if (SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) == null)
            {
                return RedirectToAction("UserLogin", "Home");
            }
            else
            {
                SessionStore.SetSessionValue(SessionStore.CompareResult.INTERSECT, null);
                SessionStore.SetSessionValue(SessionStore.CompareResult.DIFFlIST1, null);
                SessionStore.SetSessionValue(SessionStore.CompareResult.DIFFlIST2, null);
            }
            return View();
        }

        [HttpPost] 
        public ActionResult CompareData(HttpPostedFileBase postedSourceFile, HttpPostedFileBase postedDestinationFile)
        {
            if (SessionStore.GetSessionValue(SessionStore.LoginUserInfo.USERINFO) == null)
            {
                return RedirectToAction("UserLogin", "Home");
            }

            //List<DisplayData> customers = new List<DisplayData>();

            string filePath1 = string.Empty;
            string filePath2 = string.Empty;

            if (postedSourceFile != null && postedDestinationFile != null)
            {
                string extension1 = Path.GetExtension(postedSourceFile.FileName);
                string extension2 = Path.GetExtension(postedDestinationFile.FileName);

                if (extension1.Contains("csv") && extension2.Contains("csv"))
                {
                    string path = Server.MapPath("~/CompareData/");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    filePath1 = path + Path.GetFileName(postedSourceFile.FileName.Substring(0, postedSourceFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));

                    postedSourceFile.SaveAs(filePath1 + "_1" + extension1);

                    //Read the contents of CSV file.
                    //string csvData = System.IO.File.ReadAllText(filePath + extension);

                    List<string> Data1 = System.IO.File.ReadAllLines(filePath1 + "_1" + extension1)
                                                   //.Skip(1)
                                                   .Select(v => CompareValues.FromCsv(v))
                                                   .ToList();



                    filePath2 = path + Path.GetFileName(postedDestinationFile.FileName.Substring(0, postedDestinationFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));

                    postedDestinationFile.SaveAs(filePath2 + "_2" + extension2);

                    //Read the contents of CSV file.
                    //string csvData = System.IO.File.ReadAllText(filePath + extension);

                    List<string> Data2 = System.IO.File.ReadAllLines(filePath2 + "_2" + extension2)
                                                   //.Skip(1)
                                                   .Select(v => CompareValues.FromCsv(v))
                                                   .ToList();


                    List<string> CommonList = Data1.Intersect(Data2).ToList();
                    List<string> DifferenceList1 = Data1.Except(Data2).ToList();
                    List<string> DifferenceList2 = Data2.Except(Data1).ToList();

                    SessionStore.SetSessionValue(SessionStore.CompareResult.INTERSECT, CommonList);
                    SessionStore.SetSessionValue(SessionStore.CompareResult.DIFFlIST1, DifferenceList1);
                    SessionStore.SetSessionValue(SessionStore.CompareResult.DIFFlIST2, DifferenceList2);
                }
                else
                {
                    ViewBag.Message = "Please compare only CSV files.";
                }
            }
            else
            {
                ViewBag.Message = "Please select both files to compare.";
                //ViewData["Message"] = "Please select both files to compare.";
            }

             

            return View();

        }
        
        [HttpPost]
        public ActionResult CompareData1(HttpPostedFileBase postedSourceFile, HttpPostedFileBase postedDestinationFile)
        {
            //List<DisplayData> customers = new List<DisplayData>();

            string filePath1 = string.Empty;
            string filePath2 = string.Empty;

            if (postedSourceFile != null)
            {
                string path = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filePath1 = path + Path.GetFileName(postedSourceFile.FileName.Substring(0, postedSourceFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                string extension1 = Path.GetExtension(postedSourceFile.FileName);
                postedSourceFile.SaveAs(filePath1 + "_1" + extension1);

                //Read the contents of CSV file.

                List<string> Data1 = new List<string>();
                List<string> Data2 = new List<string>();

                UtilitiesAction objUtilitiesAction = new UtilitiesAction();

                Data1 = objUtilitiesAction.FiiListFromCsv(filePath1 + "_1" + extension1);


                filePath2 = path + Path.GetFileName(postedDestinationFile.FileName.Substring(0, postedDestinationFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                string extension2 = Path.GetExtension(postedDestinationFile.FileName);
                postedDestinationFile.SaveAs(filePath2 + "_2" + extension2);


                Data2 = objUtilitiesAction.FiiListFromCsv(filePath2 + "_2" + extension2);

                List<string> CommonList = Data1.Intersect(Data2).ToList();
                List<string> DifferenceList1 = Data1.Except(Data2).ToList();
                List<string> DifferenceList2 = Data2.Except(Data1).ToList();

                SessionStore.SetSessionValue(SessionStore.CompareResult.INTERSECT, CommonList);
                SessionStore.SetSessionValue(SessionStore.CompareResult.DIFFlIST1, DifferenceList1);
                SessionStore.SetSessionValue(SessionStore.CompareResult.DIFFlIST2, DifferenceList2);

                //var DifferenceList1 = listone.Except(listtwo).ToList(); //DifferenceList1
                //var DifferenceList2 = listtwo.Except(listone).ToList(); //DifferenceList2
                //var CommonList = listone.Intersect(listtwo).ToList(); //CommonList

                //var resultList = DifferenceList1.Concat(DifferenceList2).ToList(); //resultList contains list 1 and list 2 diffrent diffrent

                //SaveAndDownloadCsv(DifferenceList1, "DifferenceInFirstlistRecords", "UtmDifferenceInFirstlistRecords.csv");

            }

            return View();

        }

        [HttpPost]
        public ActionResult ExportCommonRecordsToCsv()
        {
            List<string> listCommonRecords = new List<string>();
            listCommonRecords = (List<string>)SessionStore.GetSessionValue(SessionStore.CompareResult.INTERSECT);

            SaveAndDownloadCsv(listCommonRecords, "CommonRecords", "UtmCommonRecords.csv");

            ViewBag.Message = "Common Records Exported successfully";

            return View("CompareData");
        }

        [HttpPost]
        public ActionResult ExportDifferenceInFirstlistToCsv()
        {
            List<string> listDifferenceInFirstlist = new List<string>();
            listDifferenceInFirstlist = (List<string>)SessionStore.GetSessionValue(SessionStore.CompareResult.DIFFlIST1);

          
            SaveAndDownloadCsv(listDifferenceInFirstlist, "DifferenceInFirstlistRecords", "UtmDifferenceInFirstlistRecords.csv");

            ViewBag.Message = "Difference In First listExported successfully";

            return View("CompareData");
        }
        [HttpPost]
        public ActionResult ExportDifferenceInSecondlistToCsv()
        {
            List<string> listDifferenceInSecondlist = new List<string>();
            listDifferenceInSecondlist = (List<string>)SessionStore.GetSessionValue(SessionStore.CompareResult.DIFFlIST2);

            SaveAndDownloadCsv(listDifferenceInSecondlist, "DifferenceInSecondlistRecords", "UtmDifferenceInSecondlistRecords.csv");
            ViewBag.Message = "Difference In Second list Exported successfully";

            return View("CompareData");
        }


        private void SaveAndDownloadCsv<T>(List<T> reportData,string savefilename,string downloadfilename)
        {
            System.Web.HttpResponse response = System.Web.HttpContext.Current.Response;
            try
            {
                string path = Server.MapPath("~/Uploads/"+ savefilename);
                path = path + DateTime.Now.ToString("MMddyyyyHHmmss") + ".csv";

                System.IO.File.WriteAllLines(path, reportData.Select(x => string.Join(",", x)));

                //string csv = String.Join(",", reportData.Select(x => x.ToString()).ToArray());

                WebClient req = new WebClient();
                response.Clear();
                response.ClearContent();
                response.ClearHeaders();
                response.Buffer = true;
                response.AddHeader("Content-Disposition", "attachment; filename=" + downloadfilename  + ";");
                response.AddHeader("Content-Type", "application/octet-stream");
                byte[] data = req.DownloadData(path);
                response.BinaryWrite(data);
                response.Flush();
                response.End();

            }
            catch (Exception ex)
            {
                response.Flush();
                response.End();
            }

        }

    }
}