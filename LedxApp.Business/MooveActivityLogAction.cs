using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LedxApp.Data;

namespace LedxApp.Business
{
    public class MooveActivityLogAction : AbstractAction
    { 
    public MooveActivityLog GetMooveActivityLogByUserId(int userId)
    {
        MooveActivityLog objMooveActivityLog = null;
        try
        {
            objMooveActivityLog = context.GetAll<MooveActivityLog>().Where(x => x.Id.Equals(userId)).FirstOrDefault();

        }
        catch
        {
            throw;
        }
        return objMooveActivityLog;
    }

    public bool AddMooveActivityLog(MooveActivityLog obj)
    {
        bool flag = false;
        try
        {
            context.Add<MooveActivityLog>(obj);
            flag = true;
        }
        catch (Exception ex)
        {
            // string abc = ex.Message;
            throw;
        }
        return flag;
    }

    public bool AddMooveActivityLogLst(IList<MooveActivityLog> obj)
    {
        bool flag = false;
        try
        {
            //context.Add<IList<MooveActivityLog>>(obj);
            context.Add<MooveActivityLog>(obj);
            flag = true;
        }
        catch (Exception ex)
        {
            throw;
        }
        return flag;
    }

    public bool UpdateMooveActivityLog(MooveActivityLog obj)
    {
        bool flag = false;
        try
        {
            context.Edit<MooveActivityLog>(obj);
            flag = true;
        }
        catch
        {
            throw;
        }
        return flag;
    }

   
}
}