using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LedxApp.Data;

namespace LedxApp.Business
{
  
    public class UserCertificateAction : AbstractAction
    {

        public UserCertificate GetUserCertificateByUserId(int userId)
        {
            UserCertificate objUserCertificate = null;
            try
            {
                objUserCertificate = context.GetAll<UserCertificate>().Where(x => x.Id.Equals(userId)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objUserCertificate;
        }

        public bool AddUserCertificate(UserCertificate obj)
        {
            bool flag = false;
            try
            {
                context.Add<UserCertificate>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                // string abc = ex.Message;
                throw;
            }
            return flag;
        }

        public bool AddUserCertificateLst(IList<UserCertificate> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<UserCertificate>>(obj);
                context.Add<UserCertificate>(obj);
                flag = true;
            }
            catch (Exception ex)
            {
                throw;
            }
            return flag;
        }

        public bool UpdateUserCertificate(UserCertificate obj)
        {
            bool flag = false;
            try
            {
                context.Edit<UserCertificate>(obj);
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
