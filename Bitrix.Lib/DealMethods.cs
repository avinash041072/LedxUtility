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
    public class DealMethods
    {
        public string GetDealByPhone(string Phone)
        {

            string baseURL = new AppSettingsReader().GetValue("CRMListDeal", typeof(System.String)).ToString();

            baseURL += "?filter[PHONE]=" + Phone;

            int bitrixTotalDeal = 0;
            string records = string.Empty;
            //List<BitrixLead> lstBitrixLead = new List<BitrixLead>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Clear();
                //Define request data format
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                if (Res.IsSuccessStatusCode)
                {
                    var Res2 = client.GetStringAsync(baseURL).Result;

                    JObject obj = JObject.Parse(Res2);
                    //bitrixid = (int)obj.SelectToken("result[0].ID");

                    bitrixTotalDeal = (Int32)obj["total"];

                    if (bitrixTotalDeal == 0)
                    {
                        records = bitrixTotalDeal + "|" + "0" + "|" + "Phone no. not found";
                    }
                    else if (bitrixTotalDeal == 1)
                    {
                        int bitrixDealid = (int)obj.SelectToken("result[0].ID");
                        records = bitrixTotalDeal + "|" + bitrixDealid + "|" + "Phone found";
                    }
                    else if (bitrixTotalDeal > 1)
                    {

                        records = bitrixTotalDeal + "|" + "0" + "|" + "Muiltiple phone no found";
                    }

                }

            }

            return records;
        }

        public string UpdateDealcomment(TataOutbound objTataOutbound, int Dealid)
        {
            int bitridleadId = 0;

            BitrixcommentModel objBitrixcommentModel = new BitrixcommentModel();
            string baseURL = new AppSettingsReader().GetValue("CRMLeadComment", typeof(System.String)).ToString();

            try
            {
                objBitrixcommentModel.comment = ("Outbound: " + objTataOutbound.Recording == null ? "" : objTataOutbound.Recording) + " " +
                                                (objTataOutbound.CallDateTime == null ? null : objTataOutbound.CallDateTime).ToString() + " " +
                                                (objTataOutbound.AgentName == null ? "" : objTataOutbound.AgentName) ;

                var data = new
                {

                    fields = new
                    {
                        ENTITY_ID = Dealid,
                        ENTITY_TYPE = "deal",
                        COMMENT = objBitrixcommentModel.comment,      //lead comment  
                    }
                    ,
                    //@params = new
                    //{
                    //    REGISTER_SONET_EVENT = "Y"
                    //}
                };

                bitridleadId = PostToAPI(baseURL, data);
            }
            catch
            {
                throw;
            }
            return "Success";
        }

        private int PostToAPI(string url, object data)
        {
            int bitrixleadId = 0;
            try
            {
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);

                var http = (HttpWebRequest)WebRequest.Create(new Uri(url));
                http.Accept = "application/json; charset=utf-8";
                http.ContentType = "application/json; charset=utf-8";
                http.Method = "POST";
                // http.Headers.Add("Authorization", "Bearer " + token);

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
                bitrixleadId = (Int32)obj["result"];
                //result = "Success";
            }
            catch (Exception ex)
            {
                string errormessage = ex.Message;
                throw;
            }

            return bitrixleadId;
        }

        public string GetDealByuserid(int userid)
        {

            string baseURL = new AppSettingsReader().GetValue("CRMListDeal", typeof(System.String)).ToString();

            baseURL += "?filter[UF_CRM_1652422349]=" + userid;

            int bitrixTotalDeal = 0;
            string records = string.Empty;
            //List<BitrixLead> lstBitrixLead = new List<BitrixLead>();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseURL);
                client.DefaultRequestHeaders.Clear();
                //Define request data format
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage Res = client.GetAsync(baseURL).Result;

                if (Res.IsSuccessStatusCode)
                {
                    var Res2 = client.GetStringAsync(baseURL).Result;

                    JObject obj = JObject.Parse(Res2);
                    //bitrixid = (int)obj.SelectToken("result[0].ID");

                    bitrixTotalDeal = (Int32)obj["total"];

                    if (bitrixTotalDeal == 0)
                    {
                        records = bitrixTotalDeal + "|" + "0" + "|" + "userid not found";
                    }
                    else if (bitrixTotalDeal == 1)
                    {
                        int bitrixDealid = (int)obj.SelectToken("result[0].ID");
                        records = bitrixTotalDeal + "|" + bitrixDealid + "|" + "userid found";
                    }
                    else if (bitrixTotalDeal > 1)
                    {

                        records = bitrixTotalDeal + "|" + "0" + "|" + "Muiltiple userid found";
                    }

                }

            }

            return records;
        }
    }
}
