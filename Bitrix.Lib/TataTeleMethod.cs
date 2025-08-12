using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;


namespace Bitrix.Lib
{
    public  class TataTeleMethod
    {


        public String GetTokan()
        {
            string Token = string.Empty;
             string baseURL = "https://api-smartflo.tatateleservices.com/v1/auth/login";
            try
            {
                var data = new
                {
                    email = "ankit.parmar@ledx.law",
                    password = "Prakash#1234",

                };

                Token = PostToTatateleAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return Token;
        }

        private string PostToTatateleAPI(string url, object data)
        {
            string TokenTataTele = string.Empty;
            try
            {
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);

                var http = (HttpWebRequest)WebRequest.Create(new Uri(url));
                http.Accept = "application/json; charset=utf-8";
                http.ContentType = "application/json; charset=utf-8";
                http.Method = "POST";

                UTF8Encoding encoding = new UTF8Encoding();
                Byte[] bytes = encoding.GetBytes(json);

                Stream newStream = http.GetRequestStream();
                newStream.Write(bytes, 0, bytes.Length);
                newStream.Close();

                var response = http.GetResponse();

                WebHeaderCollection header = response.Headers;

                Stream dataStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                string strResponse = reader.ReadToEnd();

                JObject obj = JObject.Parse(strResponse);
                TokenTataTele = (string)obj["access_token"];

            }
            catch (Exception ex)
            {
                string errormessage = ex.Message;
                throw;
            }

            return TokenTataTele;
        }

        public int GetTInOutBoundCount(string fromdate, string todate, string tokenString ,string direction)
        {

            int Totalcount = 0;

            try
            {

                string baseURL = "https://api-smartflo.tatateleservices.com/v1/call/records?";
                baseURL +="from_date="+fromdate+"&to_date="+todate+"&direction="+direction;


                //string baseURL = "https://api-smartflo.tatateleservices.com/v1/call/records?";
                //baseURL +="from_date="+fromdate+"&to_date="+todate+"&direction="+direction+"&service=ClickToCall,";




                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseURL);
                    client.DefaultRequestHeaders.Clear();
                    //Define request data format
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                    HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                    if (Res.IsSuccessStatusCode)
                    {

                        var Res2 = client.GetStringAsync(baseURL).Result;
                        JObject obj = JObject.Parse(Res2);
                        Totalcount = (Int32)obj["count"];

                    }
                }

            }
            catch(Exception ex)
            {


            }
            return Totalcount;
        }

        public List<Result> GetTInOutBoundList(string fromdate, string todate, int page ,string tokenString, string direction)
        {

            int Totalcount = 0;
            List<Result> lstRootTataTeleModel = new List<Result>();

            IList<TataOutbound> lstTataOutbound = new List<TataOutbound>(); 
            //string tokenString = GetTokan();
           // string tokenString = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJpc3MiOiJodHRwczpcL1wvY2xvdWRwaG9uZS50YXRhdGVsZXNlcnZpY2VzLmNvbVwvYXBpXC92MVwvYXV0aFwvbG9naW4iLCJpYXQiOjE2NjIxMTcwNDUsImV4cCI6MTY2MjEyMDY0NSwibmJmIjoxNjYyMTE3MDQ1LCJqdGkiOiJ2bE5vRTgzbENiNjdOR1kwIiwic3ViIjoyOTM1MzB9.E2vbgMtqEfn9ilX93I2_2JSajHeATtek2eAbJKpbWTQ";

            string baseURL = "https://api-smartflo.tatateleservices.com/v1/call/records?";
            baseURL += "from_date=" + fromdate + "&to_date=" + todate + "&direction="+ direction +"&page=" +page + "&limit=100";
            //baseURL += "from_date=2022-09fromdate01&to_date2022-09-02"; 

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Clear();
                //Define request data format
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                if (Res.IsSuccessStatusCode)
                {

                    var Res2 = client.GetStringAsync(baseURL).Result;
                    JObject obj = JObject.Parse(Res2);
                    Totalcount = (Int32)obj["count"];

                    dynamic jsonData = obj;
                    JArray OutboundUsersDetailsJson = jsonData.results;
                    //TataOutbound objTataOutbound = null;


                    foreach (var item in OutboundUsersDetailsJson)
                    {
                        lstRootTataTeleModel.Add(item.ToObject<Result>());
                    }

                }

            }
            return lstRootTataTeleModel;
        }

              
    }
}
