using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public class  EventMasterAction : AbstractAction
    {

        public List<EventMaster> GetAllEvents()
        {
            #region Business Logic
            List<EventMaster> lstEventMaster = null;
            try
            {
                lstEventMaster = context.GetAll<EventMaster>().Where(x => x.Id != 0).ToList();
            }
            catch
            {
            }
            return lstEventMaster;
            #endregion
        }


        public string GetEventNameById(int Id)
        {
            string EventTitle = string.Empty;
            EventMaster objEventMaster = null;
            try
            {
                objEventMaster = context.GetAll<EventMaster>().Where(x => x.Id.Equals(Id)).FirstOrDefault();
                if (objEventMaster != null)
                {
                    EventTitle = objEventMaster.EventTitle.ToString();
                }
            }
            catch
            {
                throw;
            }
            return EventTitle;
        }


    }
}
