using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    
    public class LastSevenDayAction : AbstractAction
    {

        
       public List<LastSevenDaysRecord> GetAlldata()
        {
            #region Business Logic
            List<LastSevenDaysRecord> lstRegistered_UsersData = null;
            try
            {
                    lstRegistered_UsersData = context.GetAll<LastSevenDaysRecord>().ToList();
            
            }
            catch
            {
            }
            return lstRegistered_UsersData;
            #endregion
        }

        public List<string> SPLastSevenDaysData()
        {
            #region business logic
            try
            {
                return context.GetContext().sp_LastSevenDaysRecord().ToList();
                return context.GetContext().ProcessPaidUser().ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
            #endregion
        }



    }
}
