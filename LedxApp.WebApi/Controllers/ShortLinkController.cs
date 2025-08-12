using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Services.Description;
using LedxApp.Business;
using LedxApp.Data;
using LedxApp.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LedxApp.WebApi.Controllers
{
    public class ShortLinkController : ApiController
    {
        // GET: ShortLink
        [HttpGet]
        public IHttpActionResult Entry(string entryData)
        {
            string url = String.Empty;

            try
            {
                UTMAction uTMAction = new UTMAction();
                UTMMaster objUTMMaster = new UTMMaster();

                objUTMMaster = uTMAction.GetUTMMasterByUtmid(entryData);

                if (objUTMMaster != null)
                {
                    url = objUTMMaster.UTMLink.ToString();
                }
                else
                {
                    WebAPIUtil.WriteAPILogs("ShortLink: " + entryData + " Url is blank or wrong");
                    url = "http://campaign.ledx.digital/error.html";
                }
            }
            catch(Exception ex)
            {
                WebAPIUtil.WriteAPILogs("Short Link Exception: " + ex.Message);
                url = "http://campaign.ledx.digital/error.html";
            }

            return Redirect(url);

        }
    }
}