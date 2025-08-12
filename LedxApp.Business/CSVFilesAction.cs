using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public class CSVFilesAction : AbstractAction
    {
        public bool AddPartnersLst(IList<ProcessPartner> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<RegisteredUser>>(obj);
                context.Add<ProcessPartner>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }


        public bool AddEventQuizLst(IList<EventQuiz> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<RegisteredUser>>(obj);
                context.Add<EventQuiz>(obj);
                flag = true;
            }
            catch(Exception ex)
            {
                throw;
            }
            return flag;
        }

        public bool AddFeedbackLst(IList<Feedback> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<RegisteredUser>>(obj);
                
                context.Add<Feedback>(obj);
                flag = true;
            }
            catch(Exception ex)
            {
                throw;
            }
            return flag;
        }

    }
}
