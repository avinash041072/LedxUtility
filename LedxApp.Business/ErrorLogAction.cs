using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LedxApp.Data;

namespace LedxApp.Business
{
  
   public class ErrorLogAction : AbstractAction
    {
       public bool AddErrorLog(ErrorLog obj)
        {
            bool flag = false;
            try
            {
                context.Add<ErrorLog>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                string errormessage = ex.Message;
                throw;
            }
            return flag;
        }


        public bool SetErrorLog(string ApiMethodName,string ExceptionLogDetail,string JsonRequest)
        {
            bool flag = false;
            try
            {
                ErrorLog objErrorLog = null;
                objErrorLog = new ErrorLog();
                objErrorLog.ApiMethodName = ApiMethodName;
                objErrorLog.ExceptionLogDetail = ExceptionLogDetail;
                objErrorLog.JsonRequest = JsonRequest;
                objErrorLog.CreatedDate = DateTime.Now;

                 AddErrorLog(objErrorLog);

                flag = true;
            }
            catch (Exception ex)
            {
                string errormessage = ex.Message;
                throw;
            }
            return flag;
        }



    }
}
