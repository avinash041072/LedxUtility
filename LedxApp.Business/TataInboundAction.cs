using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LedxApp.Data;
namespace LedxApp.Business
{
  
    public class TataInboundAction : AbstractAction
    {
        public TataInbound GetTataInboundById(int Id)
        {
            TataInbound objTataInbound = null;
            try
            {
                objTataInbound = context.GetAll<TataInbound>().Where(x => x.Id.Equals(Id)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objTataInbound;
        }

        public bool AddTataInbound(TataInbound obj)
        {
            bool flag = false;
            try
            {
                context.Add<TataInbound>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public bool AddTataInboundLst(IList<TataInbound> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<TataInbound>>(obj);
                context.Add<TataInbound>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public bool UpdateTataInbound(TataInbound obj)
        {
            bool flag = false;
            try
            {
                context.Edit<TataInbound>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }
       

        


        //public List<TataInbound> GetAllInboundDataForAddContactinLead(int recordtaken)
        //{
        //    #region Business Logic
        //    List<TataInbound> lstTataInboundData = null;
        //    try
        //    {
        //        int Recordcount = context.GetAll<TataInbound>().Where(x => x.BitrixCommenAdd == true).Count();

        //        if (Recordcount > recordtaken)
        //        {
        //            lstTataInboundData = context.GetAll<TataInbound>().Where(x => x.BitrixCommenAdd == true).Take(recordtaken).ToList();
        //        }
        //        else if ((Recordcount <= recordtaken))
        //        {
        //            lstTataInboundData = context.GetAll<TataInbound>().Where(x => x.BitrixCommenAdd == true).ToList();
        //        }
        //    }
        //    catch
        //    {
        //    }
        //    return lstTataInboundData;
        //    #endregion
        //}


        //public int GetbitrixLeadByUserId(int userId)
        //{
        //    int bitrixleadid = 0;

        //    try
        //    {
        //        bitrixleadid = context.GetAll<TataInbound>().Where(x => x.UserId == userId).FirstOrDefault().BitrixLeadId.Value;

        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //    return bitrixleadid;
        //}


    }
}
