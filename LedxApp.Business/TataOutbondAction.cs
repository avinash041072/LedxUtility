using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LedxApp.Data;

namespace LedxApp.Business
{
    public class  TataOutbondAction : AbstractAction
    {
        public TataOutbound GetTataOutboundById(int Id)
        {
            TataOutbound objTataOutbound = null;
            try
            {
                objTataOutbound = context.GetAll<TataOutbound>().Where(x => x.Id.Equals(Id)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objTataOutbound;
        }

        public bool AddTataOutbound(TataOutbound obj)
        {
            bool flag = false;
            try
            {
                context.Add<TataOutbound>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public bool AddTataOutboundLst(IList<TataOutbound> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<TataOutbound>>(obj);
                context.Add<TataOutbound>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public bool UpdateTataOutbound(TataOutbound obj)
        {
            bool flag = false;
            try
            {
                context.Edit<TataOutbound>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }


        public List<sp_GetTataOutboundTranslListByUserid_Result> GetTataOutboundListByUserid(int page, int pageSize, string search,int userid)
        {
            #region business logic
            try
            {
                return context.GetContext().sp_GetTataOutboundTranslListByUserid(page, pageSize, search, "", "", userid).ToList();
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
