using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Bitrix.Lib
{
    public static class AccessToken
    {
        public static string GetAccessToken()
        {
            string returnToken = "Error";
            try
            {
                //test  
               // string url = "http://lxapi.ledx.digital/getAccessToken.php";

               //live
              string url = "http://bitrixapi.ledx.digital/getAccessToken.php";

                WebRequest request = HttpWebRequest.Create(url);
                WebResponse response = request.GetResponse();
                StreamReader reader = new StreamReader(response.GetResponseStream());
                returnToken = reader.ReadToEnd(); // it takes the response from your url. now you can use as your need  
            }
            catch
            {

            }
            return returnToken;
        }
    }
}
