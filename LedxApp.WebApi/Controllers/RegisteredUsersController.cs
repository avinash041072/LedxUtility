using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace LedxApp.WebApi.Controllers
{
    public class RegisteredUsersController : ApiController
    {
        [HttpGet]
        public bool SyncRegisteredUsers(string data)
        {

            return true;
        }

        [HttpGet]
        public bool SyncPaidUsers(int data)
        {

            return true;
        }
    }
}
