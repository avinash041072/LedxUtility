using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LedxApp.Data;

namespace LedxApp.Business
{
    public class PaidUserAction : AbstractAction
    {
        public PaidUser GetPaidUserByUserId(int userId)
        {
            PaidUser objPaidUser = null;
            try
            {
                objPaidUser = context.GetAll<PaidUser>().Where(x => x.Id.Equals(userId)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objPaidUser;
        }

        public bool AddPaidUser(PaidUser obj)
        {
            bool flag = false;
            try
            {
                context.Add<PaidUser>(obj);
                flag = true;
            }
            catch(Exception ex)
            {
               // string abc = ex.Message;
                throw;
            }
            return flag;
        }

        public bool AddPaidUserLst(IList<PaidUser> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<PaidUser>>(obj);
                context.Add<PaidUser>(obj);
                flag = true;
            }
            catch(Exception ex)
            {
                throw;
            }
            return flag;
        }

        public bool UpdatePaidUser(PaidUser obj)
        {
            bool flag = false;
            try
            {
                context.Edit<PaidUser>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }

        public List<string> SPProcessPaidUser()
        {
            #region business logic
            try
            {
                return context.GetContext().ProcessPaidUser().ToList();
            }
            catch(Exception ex)
            {
                throw;
            }
            #endregion
        }

        public string GetAllUnderProcessingOrders()
        {
            #region business logic
            string orderids = "";
            string orderid = "";
            IList<PaidUser> PaidUserList = null;
            try
            {
                           
              PaidUserList = context.GetAll<PaidUser>().Where(x => x.OrderStatus.Equals("Under Processing")).ToList();

                foreach (var item in PaidUserList)
                {
                    orderid += "," + item.OrderId;
                }

                 orderids = orderid.TrimStart(',');
            }
            catch (Exception ex)
            {
                throw;
            }

            return orderids;
            #endregion
        }


        public PaidUser GetPaidUserByOrderId(int orderId)
        {
            PaidUser objPaidUser = null;
            try
            {
                objPaidUser = context.GetAll<PaidUser>().Where(x => x.OrderId.Equals(orderId)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objPaidUser;
        }

        public List<PaidUser> GetPaidUserCoupenByuserId(int userid)
        {
            List<PaidUser> objPaidUser = null;
            try
            {
                objPaidUser = context.GetAll<PaidUser>().Where(x => x.UserId.Equals(userid) && x.CouponCode !="" && x.CouponCode != "Not Available").ToList();
              
            }
            catch
            {
                throw;
            }
            return objPaidUser;
        }
        
    }
}
