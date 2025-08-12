using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace LedxApp.Controllers
{
    public class TestController : Controller
    {
       

        public async Task<ActionResult> TestAPI()
        {
            string Baseurl = "https://b24-zuaew5.bitrix24.in/rest/1/nkhvomf93s87mdaz/crm.lead.list.json?CRM_LOGIN=shanet06@gmail.com&CRM_PASSWORD=Sha@12345";

            List<BitrixLead> BitrixLeadInfo = new List<BitrixLead>();

            using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri(Baseurl);
                    client.DefaultRequestHeaders.Clear();
                    //Define request data format
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage Res = await client.GetAsync(Baseurl);

                    if (Res.IsSuccessStatusCode)
                    {
                        var BitrixLeadResponse = Res.Content.ReadAsStringAsync().Result;
                        //BitrixLead objBitrixLead = null;

                        //foreach (var obj in BitrixLeadResponse)
                        //{
                        //    objBitrixLead = new BitrixLead();

                        //    objBitrixLead = JsonConvert.DeserializeObject<BitrixLead>(BitrixLeadResponse);
                        //}


                        BitrixLeadInfo = JsonConvert.DeserializeObject<List<BitrixLead>>(BitrixLeadResponse);

                    }
                    //returning the employee list to view
                    //return View(BitrixLeadInfo);

                }

            

            return View();
        }


        // GET: test  
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Index(string Prefix)
        {
            //Note : you can bind same list from database  
            List<City> ObjList = new List<City>()
            {

                new City {Id=1,Name="Latur" },
                new City {Id=2,Name="Mumbai" },
                new City {Id=3,Name="Pune" },
                new City {Id=4,Name="Delhi" },
                new City {Id=5,Name="Dehradun" },
                new City {Id=6,Name="Noida" },
                new City {Id=7,Name="New Delhi" }

        };
            //Searching records from list using LINQ query  
            var Name = (from N in ObjList
                        where N.Name.StartsWith(Prefix)
                        select new { N.Name });
            return Json(Name, JsonRequestBehavior.AllowGet);
        }

        public void ReadInboundFile()
        {

        }
    }

    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; }

    }

    public class BitrixLead
    {

        public int ID { get; set; }
        public string TITLE { get; set; }
        public string HONORIFIC { get; set; }
        public string NAME { get; set; }
        public string SECOND_NAME { get; set; }

        public string LAST_NAME { get; set; }
        public string COMPANY_TITLE { get; set; }
        public int COMPANY_ID { get; set; }
        public int CONTACT_ID { get; set; }
        public string IS_RETURN_CUSTOMER { get; set; }


        public string BIRTHDATE { get; set; }
        public string SOURCE_ID { get; set; }
        public string SOURCE_DESCRIPTION { get; set; }
        public string STATUS_ID { get; set; }
        public string STATUS_DESCRIPTION { get; set; }

        public string POST { get; set; }
        public string COMMENTS { get; set; }
        public string CURRENCY_ID { get; set; }
        public string OPPORTUNITY { get; set; }  //"0.00",
        public string IS_MANUAL_OPPORTUNITY { get; set; }  // y / n 

        public string HAS_PHONE { get; set; } // y / n 
        public string HAS_EMAIL { get; set; }  // y / n 
        public string HAS_IMOL { get; set; }  // y / n 
        public int ASSIGNED_BY_ID { get; set; }
        public int CREATED_BY_ID { get; set; }  //"0.00",

        public int MODIFY_BY_ID { get; set; }
        public DateTime DATE_CREATE { get; set; }
        public DateTime DATE_MODIFY { get; set; }
        public DateTime DATE_CLOSED { get; set; }
        public string STATUS_SEMANTIC_ID { get; set; }

        public string OPENED { get; set; }
        public int ORIGINATOR_ID { get; set; }
        public int ORIGIN_ID { get; set; }
        public int MOVED_BY_ID { get; set; }
        public DateTime MOVED_TIME { get; set; }


        public string ADDRESS { get; set; }
        public string ADDRESS_2 { get; set; }
        public string ADDRESS_CITY { get; set; }
        public string ADDRESS_POSTAL_CODE { get; set; }
        public string ADDRESS_REGION { get; set; }

        public string ADDRESS_PROVINCE { get; set; }
        public string ADDRESS_COUNTRY { get; set; }
        public string ADDRESS_COUNTRY_CODE { get; set; }
        public string ADDRESS_LOC_ADDR_ID { get; set; }
        public string UTM_SOURCE { get; set; }

        public string UTM_MEDIUM { get; set; }
        public string UTM_CAMPAIGN { get; set; }
        public string UTM_CONTENT { get; set; }
        public string UTM_TERM { get; set; }

    }

    public class time
    {

        public DateTime start { get; set; }
        public DateTime finish { get; set; }
        public DateTime duration { get; set; }
        public DateTime processing { get; set; }
        public DateTime date_start { get; set; }
        public DateTime date_finish { get; set; }
        public int operating { get; set; } //0 


    }


   
}