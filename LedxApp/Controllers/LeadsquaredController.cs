using Bitrix.Lib;
using LedxApp.Business;
using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class LeadsquaredController : Controller
    {
        // GET: Leadsquared
        public ActionResult Index()
        {
            LeadsquaredLeadMethod objleadsquaredLead = new LeadsquaredLeadMethod();
            // objleadsquaredLead.GetLeadsquaredLeadByleadid("900845e0-d18e-41de-9dbe-7808f3a0a8e3858585");
            //objleadsquaredLead.GetLeadsquaredLeadByEmail("prakdsdfsdash.msinha@gmail.com");

            AddLeadSquaredLead();


           

            return View();
        }

        public string AddLeadSquaredLead()
        {
            string message = string.Empty;
            //ErrorLogAction objErrorLogAction = new ErrorLogAction();
            try
            {
                List<RegisteredUser> lstRegisteredUser = null;

                RegisteredUserAction objRegisteredUserAction = new RegisteredUserAction();
                lstRegisteredUser = objRegisteredUserAction.GetAllRegisteredUsersDataForAddinLeadSquaredLead(1);

                if (lstRegisteredUser.Count == 0 || lstRegisteredUser == null)
                {
                    //objErrorLogAction.SetErrorLog("AddLead", "Error: ", "NO record Found");

                    return "Count 0";
                }
                else
                {
                    foreach (RegisteredUser item in lstRegisteredUser.ToList())
                    {

                        if (item.UserEmail == null || string.IsNullOrEmpty(item.UserEmail))
                        {
                            //// update the record in Registered_Users table

                            RegisteredUser objRegisteredUserNew = new RegisteredUser();
                            objRegisteredUserNew = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                            objRegisteredUserNew.BitrixLeadAdd = false;
                            objRegisteredUserNew.Status_Check = "Email is null or 0 ";
                            objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUserNew);

                            message = "Success";
                        }

                        else
                        {


                           LeadsquaredLeadMethod objLeadsquaredLeadMethod = new LeadsquaredLeadMethod();

                           // RegisteredUser objRegisteredUser1 = new RegisteredUser();

                            string insertedLeadInfo = objLeadsquaredLeadMethod.AddLeadSqardataLead(item);
                            //string insertedLeadInfo = objLeadsquaredLeadMethod.UpdateLeadsquaredLead(objRegisteredUser1);
                            

                                var results = insertedLeadInfo.Split('|');


                                string AddStatus = results[0].ToString();
                                //string leadid = results[1].ToString();

                            if (AddStatus== "Success")
                                {
                                    string leadid = results[1].ToString();
                                    ///(/ update the record in Registered_Users table
                                    message = "Success";
                                    RegisteredUser objRegisteredUser = new RegisteredUser();
                                    objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //objRegisteredUser.BitrixLeadId = insertedBitrixLead;
                                    objRegisteredUser.BitrixLeadAdd = false;
                                    objRegisteredUser.Status_Check = "Add lead in LeadSquared server";
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);
                                }
                                else if (AddStatus == "Error")
                                 {
                                    message = "Error";
                               
                                string ExceptionType1 = results[2].ToString();
                                string ExceptionMessage1 = results[3].ToString();


                                RegisteredUser objRegisteredUser = new RegisteredUser();
                                    objRegisteredUser = objRegisteredUserAction.GetRegisteredUserByUserId(item.Id);
                                    //objRegisteredUser.BitrixLeadId = insertedBitrixLead;
                                    objRegisteredUser.BitrixLeadAdd = false;
                                    objRegisteredUser.Status_Check = ExceptionType1 +" " + ExceptionMessage1;
                                    objRegisteredUserAction.UpdateRegisteredUser(objRegisteredUser);

                                }
                           // }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                // objErrorLogAction.SetErrorLog("AddLead", "Error: ", ex.Message);

               
                throw;
            }

            return message;

        }



    }
}