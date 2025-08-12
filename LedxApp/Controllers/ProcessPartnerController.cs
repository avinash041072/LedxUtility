using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class ProcessPartnerController : Controller
    {
        // GET: ProcessPartner
        public ActionResult AddPartner()
        {
            SessionStore.SetSessionValue(SessionStore.CSVData.REGUSER, null);
            SessionStore.SetSessionValue(SessionStore.CSVData.PARTNER, null);
            SessionStore.SetSessionValue(SessionStore.CSVData.FEEDBACK, null);
            //OTHERDETAILS

            return View();
        }

        [HttpPost]
        public ActionResult AddPartner(CSVRegModel objCSVRegModel, string selectfiletype, HttpPostedFileBase postedSourceFile)
        {
            string filePath = string.Empty;

            if (postedSourceFile != null)
            {
                string path = Server.MapPath("~/CSVAdd/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filePath = path + Path.GetFileName(postedSourceFile.FileName.Substring(0, postedSourceFile.FileName.Length - 4) + DateTime.Now.ToString("MMddyyyyHHmm"));
                string extension = Path.GetExtension(postedSourceFile.FileName);
                postedSourceFile.SaveAs(filePath + extension);

                //Read the contents of CSV file.
                //string csvData = System.IO.File.ReadAllText(filePath + extension);

                //List<CSVRegModel> Data = System.IO.File.ReadAllLines(filePath + extension)
                //                               .Skip(1)
                //                               .Select(v => RegUserCSV.FromFacebookCSV(v))
                //                               .ToList();

                List<CSVRegModel> PartnerData = System.IO.File.ReadAllLines(filePath + extension)
                                               .Skip(1)
                                               .Select(v => RegUserCSV.FromPartnerCsv(v))
                                               .ToList();

                SessionStore.SetSessionValue(SessionStore.CSVData.PARTNER, PartnerData);
                SessionStore.SetSessionValue(SessionStore.CSVData.FILETYPE, selectfiletype + "," + objCSVRegModel.remark + "," + objCSVRegModel.notes);

                return RedirectToAction("Preview", "RegisteredUsers");

            }

            return View();
        }

        public ActionResult Preview()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Preview(string Submit)
        {
            IList<ProcessPartner> lstPartnersToProcess = new List<ProcessPartner>();
            ProcessPartner objProcessPartner = null;
            CSVFilesAction objCSVFilesAction = new CSVFilesAction();

            string[] spdata = ((string)SessionStore.GetSessionValue(SessionStore.CSVData.FILETYPE)).Split(',');

            string Selectfiletype = spdata[0];
            string Remark = spdata[1];
            string Notes = spdata[2];

            if (Selectfiletype.Equals("rdoRegUsers"))
            {
                foreach (CSVRegModel objCSVRegModel in (List<CSVRegModel>)SessionStore.GetSessionValue(SessionStore.CSVData.PARTNER))
                {
                    objProcessPartner = new ProcessPartner();

                    objProcessPartner.College = objCSVRegModel.college;
                    objProcessPartner.Committe = objCSVRegModel.committee;
                    objProcessPartner.Email = objCSVRegModel.email;
                    objProcessPartner.ContactPerson = objCSVRegModel.userName;
                    objProcessPartner.Designation = objCSVRegModel.designation;
                    objProcessPartner.Phone = objCSVRegModel.phone;
                    objProcessPartner.EventLink = objCSVRegModel.eventLink;
                    objProcessPartner.Remark = Remark;
                    objProcessPartner.Notes = Notes;

                    lstPartnersToProcess.Add(objProcessPartner);
                }
            }
            objCSVFilesAction.AddPartnersLst(lstPartnersToProcess);

            return View();
        }


        public ActionResult PartnerList()
        {
           

            return View();
        }
    }
}