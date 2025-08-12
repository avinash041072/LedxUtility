using Bitrix.Lib;
using LedxApp.Business;
using LedxApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ledx.WindowsService.Bitrix
{
    public class EventWSAction
    {

        public int UpdateEventInBitrix(int bitrixId, string FieldName, String FieldValue)
        {
            // Get data from bitrix

            if(FieldName.Equals("EventId"))
            {
                
            }

            return 0;
        }

        

    }
}
