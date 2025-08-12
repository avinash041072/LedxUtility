using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LedxApp.Data;

namespace LedxApp.Business
{
    public class EventUserAction : AbstractAction
    { 
   
    public EventUser GetEventUserByUserId(int userId)
    {
        EventUser objEventUser = null;
        try
        {
            objEventUser = context.GetAll<EventUser>().Where(x => x.Id.Equals(userId)).FirstOrDefault();

        }
        catch
        {
            throw;
        }
        return objEventUser;
    }

    public bool AddEventUser(EventUser obj)
    {
        bool flag = false;
        try
        {
            context.Add<EventUser>(obj);
            flag = true;
        }
        catch (Exception ex)
        {
            // string abc = ex.Message;
            throw;
        }
        return flag;
    }

    public bool AddEventUserLst(IList<EventUser> obj)
    {
        bool flag = false;
        try
        {
            //context.Add<IList<EventUser>>(obj);
            context.Add<EventUser>(obj);
            flag = true;
        }
        catch (Exception ex)
        {
            throw;
        }
        return flag;
    }

    public bool UpdateEventUser(EventUser obj)
    {
        bool flag = false;
        try
        {
            context.Edit<EventUser>(obj);
            flag = true;
        }
        catch
        {
            throw;
        }
        return flag;
    }

        public List<EventUser> GetAllEventDataForUpdateEventInBitrixServer(int recordtaken)
        {
            #region Business Logic
            List<EventUser> lstEventUser_UsersData = null;
            try
            {
                               
                int Recordcount = context.GetAll<EventUser>().Where(x => x.BitrixId==null) .Count();

                if (Recordcount > recordtaken)
                {
                     lstEventUser_UsersData = context.GetAll<EventUser>().Where(x => x.BitrixId == null ).Take(recordtaken).ToList();
                                   }
                else if ((Recordcount <= recordtaken))
                {
                    lstEventUser_UsersData = context.GetAll<EventUser>().Where(x => x.BitrixId == null ).ToList();
                }
            }
            catch
            {
            }
            return lstEventUser_UsersData;
            #endregion
        }

        
        public EventUser GetEventById(int Id)
        {
            EventUser objEventUser = null;
            try
            {
                objEventUser = context.GetAll<EventUser>().Where(x => x.Id.Equals(Id)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objEventUser;
        }

    }
}
