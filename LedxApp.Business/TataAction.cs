using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LedxApp.Data;
namespace LedxApp.Business
{
  
    public class TataAction : AbstractAction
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

        public List<TataInbound> GetAllInboundDataForAddContactinLead(int recordtaken)
        {
            #region Business Logic
            List<TataInbound> lstTataInboundData = null;
            try
            {
                int Recordcount = context.GetAll<TataInbound>().Where(x => x.BitrixLeadId == null && x.LeadStatus == null ).Count();

                if (Recordcount > recordtaken)
                {
                    lstTataInboundData = context.GetAll<TataInbound>().Where(x => x.BitrixLeadId == null && x.LeadStatus == null ).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstTataInboundData = context.GetAll<TataInbound>().Where(x => x.BitrixLeadId == null && x.LeadStatus == null ).ToList();
                }
            }
            catch
            {
            }
            return lstTataInboundData;
            #endregion
        }


        #region tata OutbondDeals

        public bool AddTataOutboundLst(IList<TataOutbound> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<TataInbound>>(obj);
                context.Add<TataOutbound>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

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

        public List<TataOutbound> GetOutboundDataForDeal()
        {
            #region Business Logic
            List<TataOutbound> lstTataOutbound = null;
            try
            {
                lstTataOutbound = context.GetAll<TataOutbound>().Where(x => x.BitrixDealId == null && x.DealStatus == null).ToList();
            }
            catch
            {
            }
            return lstTataOutbound;
            #endregion
        }

        public List<TataOutbound> GetAllOutBoundDataForAddContactinLead(int recordtaken)
        {
            #region Business Logic
            List<TataOutbound> lstTataInboundData = null;
            try
            {
                int Recordcount = context.GetAll<TataOutbound>().Where(x => x.BitrixDealId == null && x.DealStatus == null ).Count();

                if (Recordcount > recordtaken)
                {
                    lstTataInboundData = context.GetAll<TataOutbound>().Where(x => x.BitrixDealId == null && x.DealStatus == null ).Take(recordtaken).ToList();
                }
                else if ((Recordcount <= recordtaken))
                {
                    lstTataInboundData = context.GetAll<TataOutbound>().Where(x => x.BitrixDealId == null && x.DealStatus == null ).ToList();
                }
            }
            catch
            {
            }
            return lstTataInboundData;
            #endregion
        }




        #endregion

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
