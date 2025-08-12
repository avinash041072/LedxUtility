using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public class EventAction : AbstractAction
    {
        public List<sp_GetEventFeedback_Result> GetEventFeedbackist(int page, int pageSize, string search)
        {
            #region business logic
            try
            {
                return context.GetContext().sp_GetEventFeedback(page, pageSize, search, "", "").ToList();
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

      public List<sp_GetEventQuizList_Result> GetEventQuizList(int page, int pageSize, string search,string searchQuizNo, string range)
        {
            #region business logic
            try
            {
                //return context.GetContext().sp_GetUTMList(page, pageSize, search, "", "").ToList();
                return context.GetContext().sp_GetEventQuizList(page, pageSize, search, "", "", searchQuizNo, range).ToList();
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

        public List<sp_GetFeedBackSummary_Result> GetEventSummaryList(int page, int pageSize, string search)
        {
            #region business logic
            try
            {
                //return context.GetContext().sp_GetUTMList(page, pageSize, search, "", "").ToList();
                return context.GetContext().sp_GetFeedBackSummary(page, pageSize, search, "", "").ToList();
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
