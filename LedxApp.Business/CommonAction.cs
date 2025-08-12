using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using LedxApp.Data;

namespace LedxApp.Business
{
    public class CommonAction : AbstractAction
    {
        public UtilUser GetUser(string userName, string password)
        {
            UtilUser objUtilUser = null;
            try
            {
                objUtilUser = context.GetAll<UtilUser>().Where(x => x.UserName.Equals(userName) && x.Password.Equals(password)).FirstOrDefault();

            }
            catch
            {
                throw;
            }
            return objUtilUser;
        }

        public bool AddUserCartLst(IList<UserCart> obj)
        {
            bool flag = false;
            try
            {
                //context.Add<IList<RegisteredUser>>(obj);
                context.Add<UserCart>(obj);
                flag = true;
            }
            catch
            {
                throw;
            }
            return flag;
        }



        internal static readonly char[] chars =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();

        public  string GetUniqueKey(int size)
        {
            byte[] data = new byte[4 * size];
            using (var crypto = RandomNumberGenerator.Create())
            {
                crypto.GetBytes(data);
            }
            StringBuilder result = new StringBuilder(size);
            for (int i = 0; i < size; i++)
            {
                var rnd = BitConverter.ToUInt32(data, i * 4);
                var idx = rnd % chars.Length;

                result.Append(chars[idx]);
            }

            return result.ToString();
        }

        public  string GetUniqueKeyOriginal_BIASED(int size)
        {
            char[] chars =
                "1234567890abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();

            //char[] chars =
            //    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
            byte[] data = new byte[size];
            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetBytes(data);
            }
            StringBuilder result = new StringBuilder(size);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            return result.ToString();
        }




    }
}
