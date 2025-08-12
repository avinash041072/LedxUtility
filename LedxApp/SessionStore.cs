using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LedxApp
{
    public class SessionStore
    {
        /// <summary>
        /// This method is used to set session values.
        /// </summary>
        /// <param name="sessionName"></param>
        /// <param name="sessionValue"></param>
        public static void SetSessionValue(string sessionName, object sessionValue)
        {
            HttpContext.Current.Session[sessionName] = sessionValue;
        }

        /// <summary>
        /// To get the session Value
        /// </summary>
        /// <param name="sessionName"></param>
        /// <returns></returns>
        public static object GetSessionValue(string sessionName)
        {
            if (HttpContext.Current == null || HttpContext.Current.Session[sessionName] == null)
            {
                return null;
            }
            else
            {
                return HttpContext.Current.Session[sessionName];
            }
        }

        /// <summary>
        /// Method used to remove session.
        /// </summary>
        /// <param name="sessionName"></param>
        public static void SessionRemove(string sessionName)
        {
            HttpContext.Current.Session.Remove(sessionName);
        }

        public class LoginUserInfo
        {
            public const string USERINFO = "USERINFO";
            public const string USERDETAILS = "USERDETAILS";
        }

        public class LedxCampaignURL
        {
            public const string CampaignURL = "http://campaign.ledx.digital/";
            
        }


        public class UserRole
        {
            public const string APPADMIN = "APPADMIN";
            public const string APPUSER = "APPUSER";
        }

        public class CompareResult
        {
            public const string INTERSECT = "INTERSECT";
            public const string DIFFlIST1 = "DIFFlIST1";
            public const string DIFFlIST2 = "DIFFlIST2";
        }

        public class CSVData
        {
            public const string REGUSER = "REGUSER";
            public const string PARTNER = "PARTNER";
            public const string FEEDBACK = "FEEDBACK";
            public const string OTHERDETAILS = "OTHERDETAILS";
            public const string FILETYPE = "FILETYPE";
            public const string EVENTQUIZ = "QUIZ";
        }
    }
}