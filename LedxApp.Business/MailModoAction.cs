using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public  class MailModoAction : AbstractAction
    {

        public MailModoQueue GetMailModoQueueDataById(int Id)
        {
            MailModoQueue objMailModoQueue = null;
            try
            {
                objMailModoQueue = context.GetAll<MailModoQueue>().Where(x => x.Id.Equals(Id)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objMailModoQueue;
        }

        public bool AddMailModoQueue(MailModoQueue obj)
        {
            bool flag = false;
            try
            {
                context.Add<MailModoQueue>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                // string abc = ex.Message;
                throw;
            }
            return flag;
        }

        public bool DeleteMailModoQueue(MailModoQueue obj)
        {
            bool flag = false;
            try
            {
                context.Delete<MailModoQueue>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                // string abc = ex.Message;
                throw;
            }
            return flag;
        }

        public bool AddMailModoQueueLst(IList<MailModoQueue> obj)
        {
            bool flag = false;
            try
            {
              
                context.Add<MailModoQueue>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                throw;
            }
            return flag;
        }

        public bool UpdateMailModoQueueData(MailModoQueue obj)
        {
            bool flag = false;
            try
            {
                context.Edit<MailModoQueue>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public List<MailModoQueue> GetAlllstMailModoQueueDataForCheckInMaster()
        {
            #region Business Logic
            List<MailModoQueue> lstMailModoQueue = null;
            try
            {

                lstMailModoQueue = context.GetAll<MailModoQueue>().Where(x => x.IsExitinMaster == false).ToList();

            }
            catch
            {
            }
            return lstMailModoQueue;
            #endregion
        }

         public List<MailModoQueue> GetMailModoRespponceForCampaignEmail()
        {
            #region Business Logic
            List<MailModoQueue> lstMailModoQueue = null;
            try
            {

                lstMailModoQueue = context.GetAll<MailModoQueue>().Where(x => x.IsExitCampaignEmail == false).ToList();

            }
            catch
            {
            }
            return lstMailModoQueue;
            #endregion
        }
        //*************

        public bool AddMailmodoTransactionalLst(IList<MailmodoTransactional> obj)
        {
            bool flag = false;
            try
            {

                context.Add<MailmodoTransactional>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                throw;
            }
            return flag;
        }

        public bool AddMailModoCampaignMaster(MailModoCampaignMaster obj)
        {
            bool flag = false;
            try
            {

                context.Add<MailModoCampaignMaster>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                throw;
            }
            return flag;
        }

        public string GeCampaignByIdInMaster(string CampaignId)
        {
            string CrrrentCampaignId = string.Empty;
            MailModoCampaignMaster objMailModoCampaignMaster = null;
            try
            {
                objMailModoCampaignMaster = context.GetAll<MailModoCampaignMaster>().Where(x => x.CampaignId == CampaignId.Trim()).FirstOrDefault();

                if (objMailModoCampaignMaster != null)
                {
                    CrrrentCampaignId = objMailModoCampaignMaster.CampaignId.ToString();
                }
            }
            catch
            {
                throw;
            }
            return CrrrentCampaignId;
        }

        public string GeCampaignByIdAndEmailInMailmodoCampaignEmail(string CampaignId,string email)
        {
            string isCampaignId = string.Empty;
            MailmodoCampaignEmail objMailmodoCampaignEmail = null;
            try
            {
                objMailmodoCampaignEmail = context.GetAll<MailmodoCampaignEmail>().Where(x => x.CampaignId == CampaignId.Trim() && x.LeadEmail == email.Trim()).FirstOrDefault();

                if (objMailmodoCampaignEmail != null)
                {
                    isCampaignId = objMailmodoCampaignEmail.CampaignId.ToString();
                }
            }
            catch
            {
                throw;
            }
            return isCampaignId;
        }

        public bool AddMailmodoCampaignEmailLst(IList<MailmodoCampaignEmail> obj)
        {
            bool flag = false;
            try
            {

                context.Add<MailmodoCampaignEmail>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                throw;
            }
            return flag;
        }

        public MailmodoCampaignEmail GetMailmodoCampaignEmailByCampaignIdandEmail(string CampaignId, string email)
        {
            MailmodoCampaignEmail objMailmodoCampaignEmail = null;
            try
            {
                objMailmodoCampaignEmail = context.GetAll<MailmodoCampaignEmail>().Where(x => x.CampaignId == CampaignId && x.LeadEmail == email.Trim()).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objMailmodoCampaignEmail;
        }

        public MailmodoCampaignEmail GetMailmodoCampaignEmailByCampaignId(string CampaignId)
        {
            MailmodoCampaignEmail objMailmodoCampaignEmail = null;
            try
            {
                objMailmodoCampaignEmail = context.GetAll<MailmodoCampaignEmail>().Where(x => x.CampaignId== CampaignId).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objMailmodoCampaignEmail;
        }

        public bool UpdateMailmodoCampaignEmailData(MailmodoCampaignEmail obj)
        {
            bool flag = false;
            try
            {
                context.Edit<MailmodoCampaignEmail>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public bool AddMailmodoNotProcessedLst(IList<MailmodoNotProcessed> obj)
        {
            bool flag = false;
            try
            {

                context.Add<MailmodoNotProcessed>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                throw;
            }
            return flag;
        }

        public string MailModoCampaignStatus(string CampaignId)
        {
            string statusName = string.Empty;
            
            MailModoCampaignMaster objMailModoCampaignMaster = null;
            try
            {
                objMailModoCampaignMaster = context.GetAll<MailModoCampaignMaster>().Where(x => x.CampaignId == CampaignId.Trim()).FirstOrDefault();

                if (objMailModoCampaignMaster != null)
                {
                    statusName = objMailModoCampaignMaster.Status.ToString();
                }
            }
            catch
            {
                throw;
            }
            return statusName;

            
        }

        public bool UpdateMailmodoMasterData(MailModoCampaignMaster obj)
        {
            bool flag = false;
            try
            {
                context.Edit<MailModoCampaignMaster>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public MailModoCampaignMaster GetMailModoCampaignMasterByCampaignId(string CampaignId)
        {
            MailModoCampaignMaster objMailModoCampaignMaster = null;
            try
            {
                objMailModoCampaignMaster = context.GetAll<MailModoCampaignMaster>().Where(x => x.CampaignId== CampaignId.Trim()).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objMailModoCampaignMaster;
        }

        public bool MailModoCampaignIdExitsOrNot(string CampaignId)
        {
            bool isexitsCampaignId = false;

            MailModoCampaignMaster objMailModoCampaignMaster = null;
            try
            {
                objMailModoCampaignMaster = context.GetAll<MailModoCampaignMaster>().Where(x => x.CampaignId == CampaignId.Trim()).FirstOrDefault();

                if (objMailModoCampaignMaster != null)
                {
                    isexitsCampaignId = true;
                }
            }
            catch
            {
                throw;
            }
            return isexitsCampaignId;


        }


        // Add ampqueue data
        public bool AddAMPQueue(AMPQueue obj)
        {
            bool flag = false;
            try
            {
                context.Add<AMPQueue>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                // string abc = ex.Message;
                throw;
            }
            return flag;
        }



        public List<sp_GetMailModoCampaignMasterList_Result> GetMailModoCampaignMasterList(int page, int pageSize, string search, string status)
        {
            #region business logic
            try
            {
                return context.GetContext().sp_GetMailModoCampaignMasterList(page, pageSize, search, "", "", status).ToList();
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

        public List<MailModoCampaignMaster> GetAlllMailModoCampaignMaster()
        {
            #region Business Logic
            List<MailModoCampaignMaster> lstMailModoCampaignMaster = null;
            try
            {

                lstMailModoCampaignMaster = context.GetAll<MailModoCampaignMaster>().ToList();

            }
            catch
            {
            }
            return lstMailModoCampaignMaster;
            #endregion
        }

        public MailModoCampaignMaster GetMailModoCampaignMasterById(int Id)
        {
            MailModoCampaignMaster objMailModoCampaignMaster = null;
            try
            {
                objMailModoCampaignMaster = context.GetAll<MailModoCampaignMaster>().Where(x => x.Id.Equals(Id)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objMailModoCampaignMaster;
        }


        public IList<string> GetMailModoEmailcategories(string prefix)
        {
            #region business logic

            IList<string> listMailModoEmailcategory = null;

            try
            {

                listMailModoEmailcategory = context.GetContext().MailmodoCampaignEmails.Where(x => x.Category.Contains(prefix)).Select(y => y.Category).Distinct().ToList();
                
            }
            catch
            {
                throw;
            }

            return listMailModoEmailcategory;
            #endregion
        }

        public List<MailmodoTransactional> GetAlllstlstMailmodoTransactionalByUserId(int userid)
        {
            #region Business Logic
            List<MailmodoTransactional> lstMailmodoTransactional = null;
            try
            {

                lstMailmodoTransactional = context.GetAll<MailmodoTransactional>().Where(x => x.UserId == userid).ToList();

            }
            catch
            {
            }
            return lstMailmodoTransactional;
            #endregion
        }


        public List<sp_GetMailmodoTransactionalList_Result> GetMailmodoTransactionalList(int page, int pageSize, string search, int userid)
        {
            #region business logic
            try
            {
                return context.GetContext().sp_GetMailmodoTransactionalList(page, pageSize, search, "", "", userid).ToList();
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
    }
}
