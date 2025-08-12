using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LedxApp.Business
{
    public class FeedbackAction : AbstractAction
    {
        public bool AddFeedback(Feedback obj)
        {
            bool flag = false;
            try
            {
                context.Add<Feedback>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                // string abc = ex.Message;
                throw;
            }
            return flag;
        }
    }
}
