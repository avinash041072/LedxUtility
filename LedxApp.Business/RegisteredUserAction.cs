using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public class RegisteredUserAction : AbstractAction
    {
        public RegisteredUser GetRegisteredUserByUserId(int userId)
        {
            RegisteredUser objRegisteredUser = null;
            try
            {
                objRegisteredUser = context.GetAll<RegisteredUser>().Where(x => x.Id.Equals(userId)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objRegisteredUser;
        }

        public bool AddRegisteredUser(RegisteredUser obj)
        {
            bool flag = false;
            try
            {
                context.Add<RegisteredUser>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public bool AddRegisteredUserLst(IList<RegisteredUser> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<RegisteredUser>>(obj);
                context.Add<RegisteredUser>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public bool UpdateRegisteredUser(RegisteredUser obj)
        {
            bool flag = false;
            try
            {
                context.Edit<RegisteredUser>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public List<string> SPProcessRegisteredUser()
        {
            #region business logic
            try
            {
                return context.GetContext().ProcessRegisteredUsers().ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
            #endregion
        }

        public string  GetMaxId()
        {
            #region business logic
            string maxid = string.Empty;
            string maxid1 = string.Empty;
            try
            {
                RegisteredUser objRegisteredUser = context.GetContext().RegisteredUsers.OrderByDescending(x=>x.UserId).FirstOrDefault();

                PaidUser objPaidUserOffers = context.GetContext().PaidUsers.Where(y=> y.ProductType == "Offers").OrderByDescending(x => x.OrderId).FirstOrDefault();
                PaidUser objPaidUserCompetitons = context.GetContext().PaidUsers.Where(y => y.ProductType == "Competitions").OrderByDescending(x => x.OrderId).FirstOrDefault();
                PaidUser objPaidUserClassrooms = context.GetContext().PaidUsers.Where(y => y.ProductType == "Classrooms").OrderByDescending(x => x.OrderId).FirstOrDefault();
                PaidUser objPaidUserCourses = context.GetContext().PaidUsers.Where(y => y.ProductType == "Courses").OrderByDescending(x => x.OrderId).FirstOrDefault();

                EventUser objEventUserLanding = context.GetContext().EventUsers.Where(y => y.ProductType == "Landing").OrderByDescending(x => x.EventTrakerId).FirstOrDefault();
                EventUser objEventUserOffers = context.GetContext().EventUsers.Where(y => y.ProductType == "Offers").OrderByDescending(x => x.EventTrakerId).FirstOrDefault();
                EventUser objEventUserCompetitions = context.GetContext().EventUsers.Where(y => y.ProductType == "Competitons").OrderByDescending(x => x.EventTrakerId).FirstOrDefault();
                EventUser objEventUserClassroom = context.GetContext().EventUsers.Where(y => y.ProductType == "Classrooms").OrderByDescending(x => x.EventTrakerId).FirstOrDefault();
                EventUser objEventUserCourses = context.GetContext().EventUsers.Where(y => y.ProductType == "Courses").OrderByDescending(x => x.EventTrakerId).FirstOrDefault();
                EventUser objEventUserCommunity = context.GetContext().EventUsers.Where(y => y.ProductType == "Community").OrderByDescending(x => x.EventTrakerId).FirstOrDefault();
                
                UserCertificate objUserCertificate = context.GetContext().UserCertificates.OrderByDescending(x => x.CertificateId).FirstOrDefault();
                MooveActivityLog objMooveActivityLog = context.GetContext().MooveActivityLogs.OrderByDescending(x => x.UserId).FirstOrDefault();

                UserCart objUserCart = context.GetContext().UserCarts.OrderByDescending(x => x.CartId).FirstOrDefault();

                string RegisteredUserMaxid = "0";
                if (objRegisteredUser != null)
                {
                    RegisteredUserMaxid = objRegisteredUser.UserId.ToString();
                }

                string UserCartMaxId = "0";
                if (objUserCart != null)
                {
                    UserCartMaxId = objUserCart.CartId.ToString();
                }

                string PaidUserMaxidOffers = "0";
                if (objPaidUserOffers != null)
                {
                    PaidUserMaxidOffers = objPaidUserOffers.OrderId.ToString();
                }
                string PaidUserMaxidCompetitons = "0";
                if (objPaidUserCompetitons != null)
                {
                    PaidUserMaxidCompetitons = objPaidUserCompetitons.OrderId.ToString();
                }
                string PaidUserMaxidClassrooms = "0";
                if (objPaidUserClassrooms != null)
                {
                    PaidUserMaxidClassrooms = objPaidUserClassrooms.OrderId.ToString();
                }
                string PaidUserMaxidCourses = "0";
                if (objPaidUserCourses != null)
                {
                    PaidUserMaxidCourses = objPaidUserCourses.OrderId.ToString();
                }

                string EventUserMaxidOffers = "0";
                if (objEventUserOffers != null)
                {
                    EventUserMaxidOffers = objEventUserOffers.EventTrakerId.ToString();
                }

                string EventUserMaxidLanding = "0";
                if (objEventUserLanding != null)
                {
                    EventUserMaxidLanding = objEventUserLanding.EventTrakerId.ToString();
                }
                string EventUserMaxidCompetitons = "0";
                if (objEventUserCompetitions != null)
                {
                    EventUserMaxidCompetitons = objEventUserCompetitions.EventTrakerId.ToString();
                }
                string EventUserMaxidClassrooms = "0";
                if (objEventUserClassroom != null)
                {
                    EventUserMaxidClassrooms = objEventUserClassroom.EventTrakerId.ToString();
                }
                string EventUserMaxidCourses = "0";
                if (objEventUserCourses != null)
                {
                    EventUserMaxidCourses = objEventUserCourses.EventTrakerId.ToString();
                }
                string EventUserMaxidCommunity = "0";
                if (objEventUserCommunity != null)
                {
                    EventUserMaxidCommunity = objEventUserCommunity.EventTrakerId.ToString();
                }

                string UserCertificateMaxid = "0";
                if (objUserCertificate != null)
                {
                    UserCertificateMaxid = objUserCertificate.CertificateId.ToString();
                }
                               
                string MooveActivityLogMaxid = "0";
                if (objMooveActivityLog != null)
                {
                    MooveActivityLogMaxid = objMooveActivityLog.UserId.ToString();
                }
                maxid = "{" + '"'+ "MaxIDs" + '"' + ":" + "[{"+'"' + "RegisteredUser" + '"' + ":" + '"' + RegisteredUserMaxid + '"';
                
                maxid += "," + '"' + "PaidUserOffers" + '"' + ":" + '"' + PaidUserMaxidOffers + '"';
                maxid += "," + '"' + "PaidUserCompetitons" + '"' + ":" + '"' + PaidUserMaxidCompetitons + '"';
                maxid += "," + '"' + "PaidUserClassrooms" + '"' + ":" + '"' + PaidUserMaxidClassrooms + '"';
                maxid += "," + '"' + "PaidUserCourses" + '"' + ":" + '"' + PaidUserMaxidCourses + '"';

                maxid += "," + '"' + "EventUserLanding" + '"' + ":" + '"' + EventUserMaxidLanding + '"';
                maxid += "," + '"' + "EventUserOffers" + '"' + ":" + '"' + EventUserMaxidOffers + '"';
                maxid += "," + '"' + "EventUserCompetitons" + '"' + ":" + '"' + EventUserMaxidCompetitons + '"';
                maxid += "," + '"' + "EventUserClassrooms" + '"' + ":" + '"' + EventUserMaxidClassrooms + '"';
                maxid += "," + '"' + "EventUserCourses" + '"' + ":" + '"' + EventUserMaxidCourses + '"';
                maxid += "," + '"' + "EventUserCommunity" + '"' + ":" + '"' + EventUserMaxidCommunity + '"';

                maxid += "," + '"' + "UserCertificate" + '"' + ":" + '"' + UserCertificateMaxid + '"';
                maxid += "," + '"' + "MooveActivityLog" + '"' + ":" + '"' + MooveActivityLogMaxid + '"';
                maxid += "," + '"' + "UserCart" + '"' + ":" + '"' + UserCartMaxId + '"' + "}]}";

                maxid1 = string.Format("\"{0}\"", maxid);


                //maxid +=  objRegisteredUser.UserId.ToString();
                //maxid += ","  + objPaidUser.UserId.ToString();
                //maxid += ","  + objMooveActivityLog.UserId.ToString();




            }
            catch (Exception ex)
            {
                throw;
            }

            return maxid1;
            #endregion
        }

        public List<RegisteredUser> GetAllRegistered_UsersDataForUpdateinContact(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x => x.BitrixUpdate == true).Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.BitrixUpdate == true).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.BitrixUpdate == true).ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }
        
        public List<RegisteredUser> GetAllRegistered_UsersDataForAddinContact(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x => x.BitrixAdd == true).Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.BitrixAdd == true).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.BitrixAdd == true).ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }

        public List<RegisteredUser> GetAllRegisteredUsersDataForAddinLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x => x.BitrixLeadAdd == true && x.IsTestUser==false).Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.BitrixLeadAdd == true && x.IsTestUser == false).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.BitrixLeadAdd == true && x.IsTestUser == false).ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }
        
        public List<RegisteredUser> GetAllRegisteredUsersDataForUpdateinLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x => x.BitrixLeadUpdate == true && x.IsTestUser == false).Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.BitrixLeadUpdate == true && x.IsTestUser == false).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.BitrixLeadUpdate == true && x.IsTestUser == false).ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }

        public int GetbitrixLeadByUserId(int userId)
        {
            int bitrixleadid = 0;
          
            try
            {
                bitrixleadid = context.GetAll<RegisteredUser>().Where(x => x.UserId==userId).FirstOrDefault().BitrixLeadId.Value ;

            }
            catch
            {
                throw;
            }
            return bitrixleadid;
        }

        public List<RegisteredUser> GetAllAlreadyExitsBitrixDataForUpdateinLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "Record Already exits in  bitrix lead" && x.BitrixLeadId > 0).Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "Record Already exits in  bitrix lead" && x.BitrixLeadId > 0).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "Record Already exits in  bitrix lead" && x.BitrixLeadId > 0).ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }

        public List<RegisteredUser> GetAllupdatecollageDataForUpdateinLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "pursuing year updatein by 1 Sep").Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "pursuing year updatein by 1 Sep").Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "pursuing year updatein by 1 Sep").ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }
        
        public List<RegisteredUser> GetAllupdateCoupenDataForUpdateinLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x =>  x.IsCoupenUpdate == true).Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x =>  x.IsCoupenUpdate == true).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x =>  x.IsCoupenUpdate == true).ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }
        
        public List<RegisteredUser> GetAllupdateFacebookDatainLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x =>  x.IsFacebookAdupdate == true && x.BitrixLeadId > 0 ).Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x =>  x.IsFacebookAdupdate == true && x.BitrixLeadId > 0).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x =>  x.IsFacebookAdupdate == true && x.BitrixLeadId > 0 ).ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }

        public List<RegisteredUser> GetAllDuplicateEmailinLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "More then one records  exits in  bitrix lead" ).Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "More then one records  exits in  bitrix lead" ).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "More then one records  exits in  bitrix lead" ).ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }

        public List<RegisteredUser> GetAllupdateUtmDatainLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x => x.Status_Check== "Update utm in bitrix server" && x.BitrixLeadId > 0).Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "Update utm in bitrix server" && x.BitrixLeadId > 0).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "Update utm in bitrix server" && x.BitrixLeadId > 0).ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }

        public List<RegisteredUser> GetAllupdateLiveEventTitlainLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "Add Current Live Workshop title").Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "Add Current Live Workshop title").Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "Add Current Live Workshop title").ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }

        public List<sp_GetRegisteredUsersList_Result> GetRegisteredUsersList(int page, int pageSize, string search)
        {
            #region business logic
            try
            {
                return context.GetContext().sp_GetRegisteredUsersList(page, pageSize, search, "", "").ToList();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        throw new System.Data.Entity.Validation.DbEntityValidationException(string.Format("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage));
                    }
                }
                throw;
            }
            catch (Exception exception)
            {

                while (exception.InnerException != null)
                {
                    exception = exception.InnerException;

                }
                throw;
            }
            #endregion
        }

        #region logic summary report

        public List<rep_count> GetAllSummaryReport()
        {
           
            List<rep_count> lstrep_count = null;
            try
            {

                //lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.Status_Check == "Add Current Live Workshop title").Take(recordtaken).ToList();

                lstrep_count = context.GetAll<rep_count>().ToList();

            }
            catch
            {
                throw;
            }
            return lstrep_count;
        }

        #endregion


        public List<string> SPProcessSummaryReport()
        {
            #region business logic
            try
            {
                return context.GetContext().SummaryReportCnt().ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
            #endregion
        }

        public List<sp_GetRegUsersDetailReport_Result> _GetRegUsersDetailReportList(int page, int pageSize, string search)
        {
            #region business logic
            try
            {
                return context.GetContext().sp_GetRegUsersDetailReport(page, pageSize, search, "", "").ToList();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        throw new System.Data.Entity.Validation.DbEntityValidationException(string.Format("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage));
                    }
                }
                throw;
            }
            catch (Exception exception)
            {

                while (exception.InnerException != null)
                {
                    exception = exception.InnerException;

                }
                throw;
            }
            #endregion
        }





        public List<GamingAndGamblingBundleTG> GetAllupdategamingBundleinLead(int recordtaken)
        {
            #region Business Logic
            List<GamingAndGamblingBundleTG> lstGamingAndGamblingBundleTGData = null;
            try
            {
                int Recordcount = context.GetAll<GamingAndGamblingBundleTG>().Where(x => x.StatusCurrent == "Update bundle in bitrix server 17 oct" && x.BitrixLeadid > 0).Count();

                if (Recordcount > recordtaken)
                {
                    lstGamingAndGamblingBundleTGData = context.GetAll<GamingAndGamblingBundleTG>().Where(x => x.StatusCurrent == "Update bundle in bitrix server 17 oct" && x.BitrixLeadid > 0).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstGamingAndGamblingBundleTGData = context.GetAll<GamingAndGamblingBundleTG>().Where(x => x.StatusCurrent == "Update bundle in bitrix server 17 oct" && x.BitrixLeadid > 0).ToList();
                }
            }
            catch
            {
            }
            return lstGamingAndGamblingBundleTGData;
            #endregion
        }



        public GamingAndGamblingBundleTG GetGamingAndGamblingBundleTGId(int Id)
        {
            GamingAndGamblingBundleTG objRegisteredUser = null;
            try
            {
                objRegisteredUser = context.GetAll<GamingAndGamblingBundleTG>().Where(x => x.ID.Equals(Id)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objRegisteredUser;
        }


        public bool UpdateGamingAndGamblingBundle(GamingAndGamblingBundleTG obj)
        {
            bool flag = false;
            try
            {
                context.Edit<GamingAndGamblingBundleTG>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }


        public List<GamingAndGamblingBundleTG> GetAllGamingAndGamblingForAddinLead(int recordtaken)
        {
            #region Business Logic
            List<GamingAndGamblingBundleTG> lstRegistered_UsersData = null;
            try
            {
                int Recordcount = context.GetAll<GamingAndGamblingBundleTG>().Where(x =>  x.StatusCurrent == "Need to Add record in lead").Count();

                if (Recordcount > recordtaken)
                {
                    lstRegistered_UsersData = context.GetAll<GamingAndGamblingBundleTG>().Where(x =>  x.StatusCurrent == "Need to Add record in lead").Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstRegistered_UsersData = context.GetAll<GamingAndGamblingBundleTG>().Where(x =>  x.StatusCurrent == "Need to Add record in lead").ToList();
                }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }



        #region LeadSquared data process

        public List<RegisteredUser> GetAllRegisteredUsersDataForAddinLeadSquaredLead(int recordtaken)
        {
            #region Business Logic
            List<RegisteredUser> lstRegistered_UsersData = null;
            try
            {
                //int Recordcount = context.GetAll<RegisteredUser>().Where(x =>  x.Id== 79377).Count();

                //if (Recordcount > recordtaken)
                //{
                //    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x => x.BitrixLeadAdd == false && x.IsTestUser == false && x.Id == 45291).Take(recordtaken).ToList();
                //}
                //else if ((Recordcount <= recordtaken))
                //{
                    lstRegistered_UsersData = context.GetAll<RegisteredUser>().Where(x =>  x.Id == 46752).ToList();
               // }
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }


        #endregion


    }
}
